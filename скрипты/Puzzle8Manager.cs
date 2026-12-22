using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Puzzle8Manager : MonoBehaviour
{
    [Header("Таймер 8 (1 минута)")]
    public float timeLimit8 = 60f;
    private float timeLeft8;
    public TMP_Text timerText8;

    [Header("Скрипт подсказок 8")]
    public HintText8 hintScript8;

    [Header("Кнопка рестарта 8")]
    public GameObject restartButton8;
    public RestartButton8 restartScript8;

    [Header("Музыка в игре 8")]
    public AudioClip gameMusic8;
    public AudioSource musicSource8;
    public bool useLocalMusic8 = true;
    public bool stopGlobalMusic8 = true;

    [Header("Победа, ключ и переход 8")]
    public Altar8 altar8;
    public GameObject keyObj8;
    public KeyTrigger8 keyTrigger8;
    public float pickupRange8 = 5f;
    public AudioClip pickupSound8;
    public string nextSceneName8 = "долок8";
    public float sceneDelay8 = 0.8f;

    public bool solved8 = false;
    public bool failed8 = false;

    private Canvas canvas8;
    private AudioSource sfxSource8;
    private Transform player8;
    private bool keyTaken8 = false;
    private bool timerPaused8 = false;
    private bool returnStarted8 = false;

    private void Start()
    {
        Time.timeScale = 1f;
        Physics2D.queriesStartInColliders = false;

        timeLimit8 = 60f;
        timeLeft8 = timeLimit8;
        timerPaused8 = false;
        solved8 = false;
        failed8 = false;
        keyTaken8 = false;
        returnStarted8 = false;

        canvas8 = Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
        if (canvas8 != null)
            canvas8.gameObject.SetActive(true);

        if (altar8 == null)
            altar8 = Object.FindFirstObjectByType<Altar8>();

        if (altar8 != null && altar8.onSolved8 != null)
            altar8.onSolved8.AddListener(OnSolved8);

        if (hintScript8 == null)
            hintScript8 = Object.FindFirstObjectByType<HintText8>(FindObjectsInactive.Include);

        if (keyObj8 == null)
            keyObj8 = FindInactiveByName8("ключ_0");

        if (keyObj8 != null)
        {
            keyObj8.SetActive(false);

            if (keyTrigger8 == null)
                keyTrigger8 = keyObj8.GetComponent<KeyTrigger8>();

            if (keyTrigger8 != null && keyTrigger8.hintScript8 == null)
                keyTrigger8.hintScript8 = hintScript8;
        }

        GameObject p8 = GameObject.Find("игрок");
        if (p8 == null)
        {
            try { p8 = GameObject.FindGameObjectWithTag("Player"); }
            catch { p8 = null; }
        }
        if (p8 != null) player8 = p8.transform;

        SetupTimer8();
        SetupRestartButton8();
        SetupSfx8();
        SetupMusic8();

        LoadState8();
    }

    public void SetPaused8(bool paused8)
    {
        timerPaused8 = paused8;
    }

    private bool IsTimerPaused8()
    {
        if (timerPaused8) return true;
        if (Time.timeScale <= 0f) return true;
        if (PauseMenu.IsGamePaused) return true;
        return false;
    }

    public void SaveState8()
    {
        if (this == null) return;

        PlayerPrefs.SetFloat("Game8TimeLeft", timeLeft8);
        PlayerPrefs.SetInt("Game8PuzzleSolved", solved8 ? 1 : 0);

        int keyPicked8 = (keyTaken8 ||
                          PlayerPrefs.GetInt("HasKey8", 0) == 1 ||
                          PlayerPrefs.GetInt("Game8KeyPicked", 0) == 1) ? 1 : 0;

        PlayerPrefs.SetInt("Game8KeyPicked", keyPicked8);

        if (keyPicked8 == 1 && PlayerPrefs.GetInt("Game8Completed", 0) == 0)
            PlayerPrefs.SetInt("HasKey8", 1);

        SaveMirrors8();
        PlayerPrefs.SetInt("Game8StateSaved", 1);
        PlayerPrefs.Save();
    }

    private void SaveMirrors8()
    {
        Mirror8[] mirrors8 = FindObjectsByType<Mirror8>(FindObjectsSortMode.None);
        if (mirrors8 == null) return;

        System.Array.Sort(mirrors8, (a8, b8) =>
            string.CompareOrdinal(a8 != null ? a8.name : "", b8 != null ? b8.name : ""));

        for (int i = 0; i < mirrors8.Length; i++)
        {
            if (mirrors8[i] == null) continue;
            PlayerPrefs.SetInt("Game8Mirror_" + i, (int)mirrors8[i].outputDir8);
        }
    }

    private void LoadMirrors8()
    {
        Mirror8[] mirrors8 = FindObjectsByType<Mirror8>(FindObjectsSortMode.None);
        if (mirrors8 == null) return;

        System.Array.Sort(mirrors8, (a8, b8) =>
            string.CompareOrdinal(a8 != null ? a8.name : "", b8 != null ? b8.name : ""));

        for (int i = 0; i < mirrors8.Length; i++)
        {
            if (mirrors8[i] == null) continue;
            string key8 = "Game8Mirror_" + i;
            if (PlayerPrefs.HasKey(key8))
                mirrors8[i].outputDir8 = (Dir8)PlayerPrefs.GetInt(key8, (int)mirrors8[i].outputDir8);
        }
    }

    private void LoadState8()
    {
        if (PlayerPrefs.GetInt("Game8StateSaved", 0) != 1) return;

        timeLeft8 = Mathf.Clamp(PlayerPrefs.GetFloat("Game8TimeLeft", timeLimit8), 0f, timeLimit8);

        bool puzzleSolved8 = PlayerPrefs.GetInt("Game8PuzzleSolved", 0) == 1;
        bool keyPicked8 = PlayerPrefs.GetInt("Game8KeyPicked", 0) == 1 ||
                          PlayerPrefs.GetInt("HasKey8", 0) == 1;

        if (keyPicked8)
        {
            solved8 = true;
            keyTaken8 = true;

            if (keyObj8 != null) keyObj8.SetActive(false);
            if (restartButton8 != null) restartButton8.SetActive(false);
            if (hintScript8 != null)
            {
                hintScript8.Hide8();
                hintScript8.ShowTakeKey8();
            }
        }
        else if (puzzleSolved8)
        {
            solved8 = true;
            keyTaken8 = false;

            if (keyObj8 != null)
            {
                keyObj8.SetActive(true);
                if (keyTrigger8 != null) keyTrigger8.hintScript8 = hintScript8;
            }

            if (hintScript8 != null) hintScript8.ShowTakeKey8();
        }

        LoadMirrors8();
    }

    public void ClearSavedState8()
    {
        PlayerPrefs.SetInt("Game8StateSaved", 0);
        PlayerPrefs.SetFloat("Game8TimeLeft", timeLimit8);
        PlayerPrefs.SetInt("Game8PuzzleSolved", 0);
        PlayerPrefs.SetInt("Game8KeyPicked", 0);
        PlayerPrefs.DeleteKey("HasKey8");

        Mirror8[] mirrors8 = FindObjectsByType<Mirror8>(FindObjectsSortMode.None);
        if (mirrors8 != null)
        {
            for (int i = 0; i < mirrors8.Length; i++)
                PlayerPrefs.DeleteKey("Game8Mirror_" + i);
        }

        PlayerPrefs.Save();
    }

    private void SetupSfx8()
    {
        sfxSource8 = GetComponent<AudioSource>();
        if (sfxSource8 == null)
            sfxSource8 = gameObject.AddComponent<AudioSource>();

        if (sfxSource8 == null) return;

        sfxSource8.playOnAwake = false;
        sfxSource8.spatialBlend = 0f;
        sfxSource8.loop = false;
        sfxSource8.ignoreListenerPause = true;
    }

    private void SetupMusic8()
    {
        if (!useLocalMusic8) return;

        try
        {
            if (stopGlobalMusic8 && MusicManager.instance != null)
                MusicManager.instance.StopMusic();
        }
        catch (MissingReferenceException) { }

        if (musicSource8 == null)
        {
            GameObject musicObj8 = new GameObject("Музыка8");
            musicObj8.transform.SetParent(transform, false);
            musicSource8 = musicObj8.AddComponent<AudioSource>();
        }

        if (musicSource8 == null) return;

        musicSource8.loop = true;
        musicSource8.playOnAwake = false;
        musicSource8.spatialBlend = 0f;
        musicSource8.ignoreListenerPause = true;

        float gameVol8 = Mathf.Clamp01(PlayerPrefs.GetFloat("GameMusicVolume", 50f) / 100f);
        musicSource8.volume = gameVol8;

        if (gameMusic8 != null)
        {
            musicSource8.clip = gameMusic8;
            musicSource8.time = 0f;
            musicSource8.Play();
        }
    }

    private void SetupTimer8()
    {
        if (timerText8 == null)
        {
            Transform t8 = FindTransform8("таймер");
            if (t8 != null) timerText8 = t8.GetComponent<TMP_Text>();
        }

        if (timerText8 == null) return;

        if (canvas8 != null && timerText8.transform.parent != canvas8.transform)
            timerText8.transform.SetParent(canvas8.transform, false);

        timerText8.gameObject.SetActive(true);
    }

    private void SetupRestartButton8()
    {
        if (restartButton8 == null)
        {
            Transform b8 = FindTransform8("Button");
            if (b8 == null) b8 = FindTransform8("рестарт8");
            if (b8 != null) restartButton8 = b8.gameObject;
        }

        if (restartButton8 == null) return;

        if (canvas8 != null && restartButton8.transform.parent != canvas8.transform)
            restartButton8.transform.SetParent(canvas8.transform, false);

        RectTransform rt8 = restartButton8.GetComponent<RectTransform>();
        if (rt8 != null)
        {
            rt8.anchorMin = new Vector2(0.5f, 0.5f);
            rt8.anchorMax = new Vector2(0.5f, 0.5f);
            rt8.pivot = new Vector2(0.5f, 0.5f);
            rt8.anchoredPosition = new Vector2(0f, -80f);
            rt8.localScale = Vector3.one;
        }

        if (restartScript8 == null)
            restartScript8 = restartButton8.GetComponent<RestartButton8>();

        if (restartScript8 == null)
            restartScript8 = restartButton8.AddComponent<RestartButton8>();

        restartButton8.SetActive(false);
    }

    private Transform FindTransform8(string name8)
    {
        if (string.IsNullOrEmpty(name8)) return null;

        string lower8 = name8.ToLower();
        Transform[] all8 = Resources.FindObjectsOfTypeAll<Transform>();

        if (all8 == null) return null;

        foreach (Transform t8 in all8)
        {
            if (t8 == null) continue;
            if (!t8.gameObject.scene.IsValid()) continue;

            string tn8 = t8.name;
            if (!string.IsNullOrEmpty(tn8) && tn8.ToLower() == lower8)
                return t8;
        }
        return null;
    }

    private GameObject FindInactiveByName8(string name8)
    {
        Transform t8 = FindTransform8(name8);
        return t8 != null ? t8.gameObject : null;
    }

    private void Update()
    {
        if (musicSource8 != null)
        {
            float gameVol8 = Mathf.Clamp01(PlayerPrefs.GetFloat("GameMusicVolume", 50f) / 100f);
            musicSource8.volume = gameVol8;

            if (useLocalMusic8 && gameMusic8 != null && !musicSource8.isPlaying && !PauseMenu.IsGamePaused)
                musicSource8.Play();
        }

        if (!solved8 && !failed8 && !IsTimerPaused8())
        {
            timeLeft8 -= Time.deltaTime;

            if (timeLeft8 <= 0f)
            {
                timeLeft8 = 0f;
                failed8 = true;

                if (hintScript8 != null)
                    hintScript8.ShowTimeout8();

                if (restartButton8 != null)
                {
                    restartButton8.SetActive(true);
                    restartButton8.transform.SetAsLastSibling();
                }

                Time.timeScale = 0f;
            }
        }

        if (timerText8 != null)
        {
            int sec8 = Mathf.CeilToInt(timeLeft8);
            timerText8.text = string.Format("{0:00}:{1:00}", sec8 / 60, sec8 % 60);
        }

        if (keyTaken8 && !returnStarted8 && !failed8 && Input.GetKeyDown(KeyCode.E))
        {
            returnStarted8 = true;
            StartCoroutine(TakeKeyAndLoad8());
        }

        if (solved8 && !keyTaken8 && keyObj8 != null)
        {
            bool inTrigger8 = keyTrigger8 != null && keyTrigger8.PlayerInside8;
            bool inRange8 = false;

            if (player8 != null)
            {
                float d8 = Vector2.Distance(player8.position, keyObj8.transform.position);
                inRange8 = d8 <= pickupRange8;
            }

            if ((inTrigger8 || inRange8) && Input.GetKeyDown(KeyCode.E))
            {
                keyTaken8 = true;
                returnStarted8 = true;
                StartCoroutine(TakeKeyAndLoad8());
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ClearSavedState8();
            Time.timeScale = 1f;
            Scene scene8 = SceneManager.GetActiveScene();
            if (scene8.buildIndex >= 0)
                SceneManager.LoadScene(scene8.buildIndex);
        }
    }

    private void RestoreGame8ReturnPoint8()
    {
        if (PlayerPrefs.HasKey("Game8ReturnX") && PlayerPrefs.HasKey("Game8ReturnY"))
        {
            PlayerPrefs.SetFloat("PlayerX", PlayerPrefs.GetFloat("Game8ReturnX"));
            PlayerPrefs.SetFloat("PlayerY", PlayerPrefs.GetFloat("Game8ReturnY"));
            PlayerPrefs.SetFloat("PlayerZ", PlayerPrefs.GetFloat("Game8ReturnZ", 0f));
        }
    }

    private IEnumerator TakeKeyAndLoad8()
    {
        keyTaken8 = true;

        PlayerPrefs.SetInt("HasKey8", 1);
        PlayerPrefs.SetInt("Game8KeyPicked", 1);
        PlayerPrefs.SetInt("Game8PuzzleSolved", 1);
        SaveState8();

        if (sfxSource8 != null && pickupSound8 != null)
        {
            float sfxVol8 = Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f);
            sfxSource8.volume = 1f;
            sfxSource8.PlayOneShot(pickupSound8, sfxVol8);
        }

        if (hintScript8 != null)
            hintScript8.Hide8();

        if (keyObj8 != null)
            keyObj8.SetActive(false);

        yield return new WaitForSecondsRealtime(sceneDelay8);

        Time.timeScale = 1f;

        PlayerPrefs.SetInt("Game8Completed", 1);
        PlayerPrefs.SetInt("Game8StateSaved", 0);
        PlayerPrefs.DeleteKey("HasKey8");
        RestoreGame8ReturnPoint8();

        PlayerPrefs.SetString("PreviousScene", "долок8");
        GameSession.returningFromSettings = true;
        PlayerPrefs.Save();

        if (!string.IsNullOrEmpty(nextSceneName8))
        {
            if (TransitionManager.Instance != null)
                TransitionManager.Instance.StartTransition(nextSceneName8);
            else
                SceneManager.LoadScene(nextSceneName8);
        }
    }

    public void OnSolved8()
    {
        if (solved8) return;

        failed8 = false;
        solved8 = true;

        PlayerPrefs.SetInt("Game8PuzzleSolved", 1);
        SaveState8();

        if (restartButton8 != null)
            restartButton8.SetActive(false);

        if (keyObj8 != null)
        {
            keyObj8.SetActive(true);
            keyObj8.transform.localScale *= 1.25f;

            if (keyTrigger8 != null)
                keyTrigger8.hintScript8 = hintScript8;
        }
    }

    private void OnDestroy()
    {
        if (musicSource8 != null && musicSource8.clip == gameMusic8)
            musicSource8.Stop();
    }
}