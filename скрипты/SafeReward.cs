using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SafeReward : MonoBehaviour
{
    [Header("Ссылки")]
    public GameManager gameManager;
    public Animator safeAnimator;        // Animator на объекте SafeLid
    public GameObject keyObject;         // Объект Key (изначально выключен)
    public GameObject[] hideOnComplete;  // Щиты, таймер, тексты

    [Header("Настройки анимации")]
    public string openTrigger = "Open";
    [Tooltip("Длительность анимации открытия крышки в секундах (35 кадров при 60 fps ≈ 0.58 с)")]
    public float openAnimationDuration = 0.6f;

    [Header("Звук")]
    public AudioClip keyClickSound;
    [Range(0f, 1f)] public float keySoundBaseVolume = 1f;
    public AudioClip safeOpenSound;

    [Header("Переход")]
    public bool useClockTransition = true;

    private bool _completed;
    private bool _keyClicked;
    private Button _keyButton;

    private void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
            gameManager.OnLocationComplete += OnWin;

        if (keyObject != null)
        {
            keyObject.SetActive(false);

            var img = keyObject.GetComponent<Image>();
            if (img == null) img = keyObject.AddComponent<Image>();
            img.raycastTarget = true;

            _keyButton = keyObject.GetComponent<Button>();
            if (_keyButton == null) _keyButton = keyObject.AddComponent<Button>();
            _keyButton.targetGraphic = img;
            _keyButton.interactable = false; // клик разрешим, когда крышка откроется
            _keyButton.onClick.AddListener(OnKeyClick);
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnLocationComplete -= OnWin;

        if (_keyButton != null)
            _keyButton.onClick.RemoveListener(OnKeyClick);
    }

    private void OnWin()
    {
        if (_completed) return;
        _completed = true;
        StartCoroutine(WinSequence());
    }

    private IEnumerator WinSequence()
    {
        // 1. Сразу скрываем щиты, таймер и тексты
        if (hideOnComplete != null)
        {
            foreach (var obj in hideOnComplete)
            {
                if (obj != null) obj.SetActive(false);
            }
        }

        // 2. Сразу показываем ключ внутри сейфа (под крышкой)
        if (keyObject != null)
        {
            keyObject.SetActive(true);
            keyObject.transform.localScale = Vector3.zero;
            StartCoroutine(PopIn(keyObject.transform, 0.25f));
        }

        // 3. Запускаем анимацию открытия крышки
        if (safeAnimator != null)
        {
            var lidImg = safeAnimator.GetComponent<Image>();
            if (lidImg != null) lidImg.raycastTarget = false;

            safeAnimator.SetTrigger(openTrigger);
        }

        // Звук открытия сейфа (если назначен)
        PlaySfx(safeOpenSound, keySoundBaseVolume);

        // 4. Ждём длительность анимации крышки (без проверки имени состояния)
        if (openAnimationDuration > 0f)
            yield return new WaitForSeconds(openAnimationDuration);

        // 5. Разрешаем клик по ключу
        if (_keyButton != null)
            _keyButton.interactable = true;
    }

    private IEnumerator PopIn(Transform t, float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(time / duration);
            float s = 1f + 0.7f * Mathf.Pow(k - 1f, 3f) + 0.7f * Mathf.Pow(k - 1f, 2f);
            t.localScale = Vector3.one * s;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    private void OnKeyClick()
    {
        if (_keyClicked) return;
        _keyClicked = true;

        if (_keyButton != null)
            _keyButton.interactable = false;

        PlaySfx(keyClickSound, keySoundBaseVolume);

        string currentScene = SceneManager.GetActiveScene().name;
        string numberStr = Regex.Replace(currentScene, "[^0-9]", "");
        int levelNum = 3;
        if (!string.IsNullOrEmpty(numberStr))
            int.TryParse(numberStr, out levelNum);

        string saveKey = (levelNum == 1) ? "GameCompleted" : "Game" + levelNum + "Completed";
        string keyKey = (levelNum == 1) ? "HasKey" : "HasKey" + levelNum;

        PlayerPrefs.DeleteKey(keyKey);
        PlayerPrefs.SetInt(saveKey, 1);
        GameSession.returningFromSettings = true;
        PlayerPrefs.Save();

        string targetScene = "долок" + levelNum;

        if (useClockTransition && TransitionManager.Instance != null)
            TransitionManager.Instance.StartTransition(targetScene);
        else if (!useClockTransition && TaxiTransitionManager.Instance != null)
            TaxiTransitionManager.Instance.StartTransition(targetScene);
        else if (TransitionManager.Instance != null)
            TransitionManager.Instance.StartTransition(targetScene);
        else if (TaxiTransitionManager.Instance != null)
            TaxiTransitionManager.Instance.StartTransition(targetScene);
        else
            SceneManager.LoadScene(targetScene);
    }

    private void PlaySfx(AudioClip clip, float baseVolume = 1f)
    {
        if (clip == null) return;

        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        float finalVolume = baseVolume * sfxVolume;
        if (finalVolume <= 0.001f) return;

        GameObject tempAudio = new GameObject("TempAudio_SafeReward");
        DontDestroyOnLoad(tempAudio);

        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.clip = clip;
        tempSource.volume = finalVolume;
        tempSource.spatialBlend = 0f;
        tempSource.playOnAwake = false;
        tempSource.Play();

        Destroy(tempAudio, clip.length + 0.1f);
    }
}