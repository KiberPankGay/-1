using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class LevelDoor : MonoBehaviour
{
    [Header("UI и Портал")]
    public TextMeshProUGUI hintText;
    public Transform portalTransform;

    [Header("Звуки портала (для долок5)")]
    public AudioClip portalAppearSound;
    public AudioClip portalSuckSound;
    public AudioSource sfxSource;

    [Header("Настройки портала (для долок5)")]
    public float portalDuration = 10f;
    public float rotationSpeed = 200f;
    public float suckDistance = 1.5f;
    public float suckDuration = 1.5f;

    private bool isPlayerInsideTrigger = false;
    private bool isPortalActive = false;
    private bool isSucking = false;
    private float portalTimer = 0f;

    void Awake()
    {
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.ignoreListenerPause = true;
        }

        ApplySfxVolume();
    }

    void Start()
    {
        if (hintText != null) hintText.gameObject.SetActive(false);
        if (portalTransform != null) portalTransform.gameObject.SetActive(false);
    }

    public void ApplySfxVolume()
    {
        if (sfxSource == null) return;
        float sfxVol = Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f);
        sfxSource.volume = sfxVol;
    }

    private bool IsInteractPressed()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            return true;

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.E))
            return true;
#endif
        return false;
    }

    void Update()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "долок5")
        {
            UpdateDolok5();
            return;
        }

        if (!isPlayerInsideTrigger) return;

        // === ВХОД В ИГРУ (долокN → играN) ===
        if (currentScene.StartsWith("долок"))
        {
            string numberStr = System.Text.RegularExpressions.Regex.Replace(currentScene, "[^0-9]", "");
            int levelNum = 1;
            if (!string.IsNullOrEmpty(numberStr)) int.TryParse(numberStr, out levelNum);

            string saveKey = (levelNum == 1) ? "GameCompleted" : "Game" + levelNum + "Completed";

            if (PlayerPrefs.GetInt(saveKey, 0) == 1)
            {
                SetHint("Игра пройдена!");
            }
            else
            {
                SetHint("Нажмите E чтобы войти");
                if (IsInteractPressed())
                {
                    SavePlayerPosition();
                    SaveGameReturnPoint(levelNum);   // ← отдельные ключи для ВСЕХ уровней

                    if (levelNum == 7) SaveGame7ReturnPoint();
                    else if (levelNum == 8)
                    {
                        SaveGame8ReturnPoint();
                        ResetGame8Progress8();
                    }

                    PlayerPrefs.DeleteKey("SavedGameRound");
                    PlayerPrefs.Save();

                    StartTransitionWithClock("игра" + levelNum);
                }
            }
        }
        // === ВЫХОД ИЗ ИГРЫ (играN → долокN) ===
        else if (currentScene.StartsWith("игра"))
        {
            string numberStr = System.Text.RegularExpressions.Regex.Replace(currentScene, "[^0-9]", "");
            int levelNum = 1;
            if (!string.IsNullOrEmpty(numberStr)) int.TryParse(numberStr, out levelNum);

            string keyKey = (levelNum == 1) ? "HasKey" : "HasKey" + levelNum;
            string saveKey = (levelNum == 1) ? "GameCompleted" : "Game" + levelNum + "Completed";

            bool hasKey = PlayerPrefs.GetInt(keyKey, 0) == 1;

            if (levelNum == 7)
            {
                hasKey = PlayerPrefs.GetInt(Level7Quest.KeySavePref, 0) == 1 ||
                         PlayerPrefs.GetInt("HasKey7", 0) == 1;
            }

            if (hasKey)
            {
                SetHint("Нажмите E чтобы выйти");
                if (IsInteractPressed())
                {
                    if (levelNum == 7)
                    {
                        PlayerPrefs.DeleteKey(Level7Quest.KeySavePref);
                        PlayerPrefs.DeleteKey("HasKey7");
                        PlayerPrefs.SetInt("Game7Completed", 1);
                        RestoreGame7ReturnPoint();
                        GameSession.returningFromSettings = true;
                        PlayerPrefs.SetString("PreviousScene", "долок7");
                        PlayerPrefs.Save();
                    }
                    else if (levelNum == 8)
                    {
                        PlayerPrefs.DeleteKey("HasKey8");
                        PlayerPrefs.DeleteKey("HasKey");
                        PlayerPrefs.SetInt("Game8KeyPicked", 1);
                        PlayerPrefs.SetInt("Game8Completed", 1);
                        PlayerPrefs.SetInt("Game8StateSaved", 0);
                        RestoreGame8ReturnPoint();
                        GameSession.returningFromSettings = true;
                        PlayerPrefs.SetString("PreviousScene", "долок8");
                        PlayerPrefs.Save();
                    }
                    else
                    {
                        PlayerPrefs.DeleteKey(keyKey);
                        PlayerPrefs.SetInt(saveKey, 1);

                        // ★ ГЛАВНЫЙ ФИКС ★ — явно восстанавливаем позицию
                        RestoreGameReturnPoint(levelNum);

                        GameSession.returningFromSettings = true;
                        PlayerPrefs.SetString("PreviousScene", "долок" + levelNum);
                        PlayerPrefs.Save();
                    }

                    StartTransitionWithClock("долок" + levelNum);
                }
            }
            else
            {
                SetHint("Нужен ключ!");
            }
        }
    }

    // ============ УНИВЕРСАЛЬНЫЕ ТОЧКИ ВОЗВРАТА (для всех уровней) ============

    private void SaveGameReturnPoint(int levelNum)
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;

        Vector3 pos = player.transform.position;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) { pos.x = rb.position.x; pos.y = rb.position.y; }

        PlayerPrefs.SetFloat($"Game{levelNum}ReturnX", pos.x);
        PlayerPrefs.SetFloat($"Game{levelNum}ReturnY", pos.y);
        PlayerPrefs.SetFloat($"Game{levelNum}ReturnZ", pos.z);
        PlayerPrefs.SetString($"Game{levelNum}ReturnScene", $"долок{levelNum}");
        PlayerPrefs.Save();

        Debug.Log($"[LevelDoor] SaveReturn игра{levelNum}: ({pos.x:F2}, {pos.y:F2})");
    }

    private void RestoreGameReturnPoint(int levelNum)
    {
        string kx = $"Game{levelNum}ReturnX";
        string ky = $"Game{levelNum}ReturnY";
        string kz = $"Game{levelNum}ReturnZ";

        if (PlayerPrefs.HasKey(kx) && PlayerPrefs.HasKey(ky))
        {
            PlayerPrefs.SetFloat("PlayerX", PlayerPrefs.GetFloat(kx));
            PlayerPrefs.SetFloat("PlayerY", PlayerPrefs.GetFloat(ky));
            PlayerPrefs.SetFloat("PlayerZ", PlayerPrefs.GetFloat(kz, 0f));
            Debug.Log($"[LevelDoor] RestoreReturn игра{levelNum}: " +
                      $"({PlayerPrefs.GetFloat("PlayerX"):F2}, {PlayerPrefs.GetFloat("PlayerY"):F2})");
        }
        else
        {
            Debug.LogWarning($"[LevelDoor] {kx}/{ky} не найдены для игра{levelNum}");
        }
    }

    // ============ ТОЧКА ВОЗВРАТА ДЛЯ ИГРА7 ============
    private void SaveGame7ReturnPoint()
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;
        Vector3 pos = player.transform.position;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) { pos.x = rb.position.x; pos.y = rb.position.y; }
        PlayerPrefs.SetFloat("Game7ReturnX", pos.x);
        PlayerPrefs.SetFloat("Game7ReturnY", pos.y);
        PlayerPrefs.SetFloat("Game7ReturnZ", pos.z);
        PlayerPrefs.SetString("Game7ReturnScene", "долок7");
        PlayerPrefs.Save();
    }

    private void RestoreGame7ReturnPoint()
    {
        if (PlayerPrefs.HasKey("Game7ReturnX") && PlayerPrefs.HasKey("Game7ReturnY"))
        {
            PlayerPrefs.SetFloat("PlayerX", PlayerPrefs.GetFloat("Game7ReturnX"));
            PlayerPrefs.SetFloat("PlayerY", PlayerPrefs.GetFloat("Game7ReturnY"));
            PlayerPrefs.SetFloat("PlayerZ", PlayerPrefs.GetFloat("Game7ReturnZ", 0f));
        }
    }

    // ============ ТОЧКА ВОЗВРАТА ДЛЯ ИГРА8 ============
    private void SaveGame8ReturnPoint()
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;
        Vector3 pos = player.transform.position;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) { pos.x = rb.position.x; pos.y = rb.position.y; }
        PlayerPrefs.SetFloat("Game8ReturnX", pos.x);
        PlayerPrefs.SetFloat("Game8ReturnY", pos.y);
        PlayerPrefs.SetFloat("Game8ReturnZ", pos.z);
        PlayerPrefs.SetString("Game8ReturnScene", "долок8");
        PlayerPrefs.Save();
    }

    private void RestoreGame8ReturnPoint()
    {
        if (PlayerPrefs.HasKey("Game8ReturnX") && PlayerPrefs.HasKey("Game8ReturnY"))
        {
            PlayerPrefs.SetFloat("PlayerX", PlayerPrefs.GetFloat("Game8ReturnX"));
            PlayerPrefs.SetFloat("PlayerY", PlayerPrefs.GetFloat("Game8ReturnY"));
            PlayerPrefs.SetFloat("PlayerZ", PlayerPrefs.GetFloat("Game8ReturnZ", 0f));
        }
    }

    private void ResetGame8Progress8()
    {
        PlayerPrefs.SetInt("Game8StateSaved", 0);
        PlayerPrefs.SetFloat("Game8TimeLeft", 60f);
        PlayerPrefs.SetInt("Game8PuzzleSolved", 0);
        PlayerPrefs.SetInt("Game8KeyPicked", 0);
        PlayerPrefs.DeleteKey("HasKey8");
        for (int i = 0; i < 20; i++) PlayerPrefs.DeleteKey("Game8Mirror_" + i);
        PlayerPrefs.Save();
    }

    // ============ ПОРТАЛ ДЛЯ ДОЛОК5 ============
    private void UpdateDolok5()
    {
        if (isSucking) return;

        if (PlayerPrefs.GetInt("Game5Completed", 0) == 1)
        {
            if (isPortalActive) ClosePortal();
            if (isPlayerInsideTrigger)
            {
                SetHint("Игра пройдена!");
                if (hintText != null) hintText.gameObject.SetActive(true);
            }
            return;
        }

        if (isPortalActive && portalTransform != null)
        {
            portalTransform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
            portalTimer -= Time.deltaTime;

            PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
            if (player != null)
            {
                float dist = Vector2.Distance(player.transform.position, portalTransform.position);
                if (dist <= suckDistance)
                {
                    StartCoroutine(SuckIntoPortalRoutine(player));
                    return;
                }
            }

            if (portalTimer <= 0f) ClosePortal();
            return;
        }

        if (isPlayerInsideTrigger && !isPortalActive)
        {
            SetHint("Нажмите E чтобы изучить табличку");
            if (hintText != null) hintText.gameObject.SetActive(true);
            if (IsInteractPressed()) ActivatePortal();
        }
    }

    private void ActivatePortal()
    {
        if (portalTransform == null)
        {
            Debug.LogWarning("Portal Transform не назначен в инспекторе!");
            return;
        }

        SavePlayerPosition();
        SaveGameReturnPoint(5);
        PlayerPrefs.DeleteKey("SavedGameRound");
        PlayerPrefs.Save();

        isPortalActive = true;
        portalTimer = portalDuration;
        portalTransform.gameObject.SetActive(true);
        PlaySfx(portalAppearSound);

        SetHint("Портал открыт! Успейте войти!");
        if (hintText != null) hintText.gameObject.SetActive(true);
    }

    private void ClosePortal()
    {
        isPortalActive = false;
        if (portalTransform != null) portalTransform.gameObject.SetActive(false);
        if (!isPlayerInsideTrigger && hintText != null)
            hintText.gameObject.SetActive(false);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        ApplySfxVolume();
        sfxSource.PlayOneShot(clip);
    }

    private IEnumerator SuckIntoPortalRoutine(PlayerMovement player)
    {
        isSucking = true;
        isPortalActive = false;
        PlaySfx(portalSuckSound);

        SetHint("Вас засасывает...");
        if (hintText != null) hintText.gameObject.SetActive(true);

        if (player != null)
        {
            player.enabled = false;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;
        }

        Camera cam = Camera.main;
        Vector3 startCamPos = cam != null ? cam.transform.position : Vector3.zero;
        float startCamSize = cam != null ? cam.orthographicSize : 5f;

        Vector3 startPlayerPos = player != null ? player.transform.position : Vector3.zero;
        Vector3 startPlayerScale = player != null ? player.transform.localScale : Vector3.one;
        Vector3 portalPos = portalTransform.position;

        Vector3 targetCamPos = new Vector3(portalPos.x, portalPos.y, startCamPos.z);
        float targetCamSize = startCamSize * 0.35f;

        float elapsed = 0f;
        while (elapsed < suckDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / suckDuration);

            if (player != null)
            {
                player.transform.position = Vector3.Lerp(startPlayerPos, portalPos, t);
                player.transform.localScale = Vector3.Lerp(startPlayerScale, Vector3.zero, t);
            }
            if (cam != null)
            {
                cam.transform.position = Vector3.Lerp(startCamPos, targetCamPos, t);
                cam.orthographicSize = Mathf.Lerp(startCamSize, targetCamSize, t);
            }
            if (portalTransform != null)
                portalTransform.Rotate(0f, 0f, (rotationSpeed * 3f) * Time.deltaTime);

            yield return null;
        }

        StartTransitionWithClock("игра5");
    }

    // ============ ОБЩИЕ ============
    private void StartTransitionWithClock(string sceneName)
    {
        if (TransitionManager.Instance != null)
            TransitionManager.Instance.StartTransition(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }

    private void SetHint(string text)
    {
        if (hintText != null) hintText.text = text;
    }

    private void SavePlayerPosition()
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;

        Vector3 pos = player.transform.position;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) { pos.x = rb.position.x; pos.y = rb.position.y; }

        PlayerPrefs.SetFloat("PlayerX", pos.x);
        PlayerPrefs.SetFloat("PlayerY", pos.y);
        PlayerPrefs.SetFloat("PlayerZ", pos.z);
        PlayerPrefs.SetString("PreviousScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInsideTrigger = true;
            if (hintText != null) hintText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInsideTrigger = false;
            string currentScene = SceneManager.GetActiveScene().name;
            if (currentScene == "долок5")
            {
                if (!isPortalActive && !isSucking && hintText != null)
                    hintText.gameObject.SetActive(false);
            }
            else
            {
                if (hintText != null) hintText.gameObject.SetActive(false);
            }
        }
    }
}