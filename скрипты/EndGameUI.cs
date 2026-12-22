using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndGameUI : MonoBehaviour
{
    [Header("Элементы UI")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI buttonText;
    public Button actionButton;
    public GameObject keyImage;

    [Header("Настройки")]
    public string nextSceneName = "долок2";
    [Tooltip("Звук при нажатии на ключ / кнопку выхода (файл ключо... из папки музыка)")]
    public AudioClip pickupSound;

    private bool isWin = false;
    private bool isTransitionStarted = false;
    private Button keyButton;

    private void Awake()
    {
        PrepareKeyButton();
    }

    private void PrepareKeyButton()
    {
        if (this == null || gameObject == null || keyImage == null) return;

        Image img = keyImage.GetComponent<Image>();
        if (img == null) img = keyImage.AddComponent<Image>();
        if (img == null) return;

        img.raycastTarget = true;

        Graphic[] graphics = keyImage.GetComponentsInChildren<Graphic>(true);
        if (graphics != null)
        {
            foreach (var childGraphic in graphics)
            {
                if (childGraphic != null && childGraphic.gameObject != keyImage)
                    childGraphic.raycastTarget = false;
            }
        }

        keyButton = keyImage.GetComponent<Button>();
        if (keyButton == null) keyButton = keyImage.AddComponent<Button>();
        if (keyButton == null) return;

        keyButton.targetGraphic = img;
        keyButton.onClick.RemoveListener(OnKeyClicked);
        keyButton.onClick.AddListener(OnKeyClicked);
    }

    public void SetupEndScreen(bool winStatus)
    {
        if (this == null || gameObject == null) return;

        isWin = winStatus;
        isTransitionStarted = false;
        gameObject.SetActive(true);

        PrepareKeyButton();

        if (isWin)
        {
            if (resultText != null) resultText.text = "Вы получили ключ!";
            if (buttonText != null) buttonText.text = "Выйти";

            if (keyImage != null)
            {
                keyImage.SetActive(true);
                if (keyButton != null) keyButton.interactable = true;
            }
        }
        else
        {
            if (resultText != null) resultText.text = "Поражение...";
            if (buttonText != null) buttonText.text = "Попробовать снова";
            if (keyImage != null) keyImage.SetActive(false);
        }
    }

    public void OnKeyClicked()
    {
        if (this == null || !isWin) return;
        OnButtonClicked();
    }

    public void OnButtonClicked()
    {
        if (this == null || isTransitionStarted) return;

        if (isWin)
        {
            isTransitionStarted = true;

            if (keyButton != null && keyButton.gameObject != null)
                keyButton.interactable = false;

            if (actionButton != null && actionButton.gameObject != null)
                actionButton.interactable = false;

            PlayKeySound();

            string currentScene = SceneManager.GetActiveScene().name;
            string numberStr = System.Text.RegularExpressions.Regex.Replace(currentScene, "[^0-9]", "");
            int levelNum = 1;
            if (!string.IsNullOrEmpty(numberStr))
                int.TryParse(numberStr, out levelNum);

            string saveKey = (levelNum == 1) ? "GameCompleted" : "Game" + levelNum + "Completed";
            PlayerPrefs.SetInt(saveKey, 1);

            // ★ ГЛАВНЫЙ ФИКС — восстановление позиции при возврате в долок-сцену ★
            GameSession.returningFromSettings = true;
            PlayerPrefs.SetString("PreviousScene", nextSceneName);
            PlayerPrefs.Save();

            Debug.Log($"[EndGameUI] Выход из игра{levelNum} → '{nextSceneName}'. " +
                      $"returningFromSettings=true, PlayerX={PlayerPrefs.GetFloat("PlayerX"):F2}, " +
                      $"PlayerY={PlayerPrefs.GetFloat("PlayerY"):F2}");

            if (TransitionManager.Instance != null)
                TransitionManager.Instance.StartTransition(nextSceneName);
            else
                SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void PlayKeySound()
    {
        if (this == null || pickupSound == null) return;

        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        if (sfxVolume <= 0.001f) return;

        GameObject tempAudio = new GameObject("TempAudio_KeyPickup");
        DontDestroyOnLoad(tempAudio);

        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.clip = pickupSound;
        tempSource.volume = sfxVolume;
        tempSource.spatialBlend = 0f;
        tempSource.playOnAwake = false;
        tempSource.Play();

        Destroy(tempAudio, pickupSound.length + 0.1f);
    }

    private void OnDestroy()
    {
        if (keyButton != null)
            keyButton.onClick.RemoveListener(OnKeyClicked);
    }
}