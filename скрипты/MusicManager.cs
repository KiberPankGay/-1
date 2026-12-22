using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    private AudioSource audioSource;

    [Header("Музыка по сценам")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;
    public AudioClip game1Music;
    public AudioClip game2Music;
    public AudioClip game3Music;
    public AudioClip game4Music;
    public AudioClip game5Music;
    public AudioClip game6Music;
    public AudioClip game7Music;
    public AudioClip game8Music;
    public AudioClip game9Music; // музыка для сцены "игра9"
    public AudioClip journalMusic;

    [Header("Локальная музыка для игра2")]
    public bool useLocalAudioForGame2 = true;

    [Header("Локальная музыка для игра8")]
    public bool useLocalAudioForGame8 = true;

    private string currentSceneName = "";

    public AudioSource Source => audioSource;

    // Сцены, где играет музыка меню (и используется громкость "Музыка Меню").
    private static bool IsMenuScene(string sceneName)
    {
        return sceneName == "меню"
            || sceneName == "настройки"
            || sceneName == "продолжить";
    }

    void Awake()
    {
        if (this == null) return;

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (audioSource != null)
        {
            try
            {
                audioSource.loop = true;
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
            }
            catch (MissingReferenceException) { }
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (this == null || instance != this || audioSource == null) return;

        try
        {
            Time.timeScale = 1f;
            currentSceneName = scene != null ? scene.name : "";
            if (string.IsNullOrEmpty(currentSceneName)) return;

            float gameVol = Mathf.Clamp01(PlayerPrefs.GetFloat("GameMusicVolume", 50f) / 100f);
            float menuVol = Mathf.Clamp01(PlayerPrefs.GetFloat("MenuMusicVolume", 50f) / 100f);

            if (IsMenuScene(currentSceneName))
                SetMusic(menuMusic, menuVol);
            else if (currentSceneName.StartsWith("долок"))
                SetMusic(gameplayMusic, gameVol);
            else if (currentSceneName == "игра1")
                SetMusic(game1Music != null ? game1Music : gameplayMusic, gameVol);
            else if (currentSceneName == "игра2")
            {
                if (useLocalAudioForGame2) StopMusic();
                else SetMusic(game2Music != null ? game2Music : gameplayMusic, gameVol);
            }
            else if (currentSceneName == "игра3")
                SetMusic(game3Music != null ? game3Music : gameplayMusic, gameVol);
            else if (currentSceneName == "игра4")
                SetMusic(game4Music != null ? game4Music : gameplayMusic, gameVol);
            else if (currentSceneName == "игра5")
                SetMusic(game5Music != null ? game5Music : gameplayMusic, gameVol);
            else if (currentSceneName == "игра6")
                SetMusic(game6Music != null ? game6Music : gameplayMusic, gameVol);
            else if (currentSceneName == "игра7")
                SetMusic(game7Music != null ? game7Music : gameplayMusic, gameVol);
            else if (currentSceneName == "игра8")
            {
                if (useLocalAudioForGame8) StopMusic();
                else SetMusic(game8Music != null ? game8Music : gameplayMusic, gameVol);
            }
            else if (currentSceneName == "игра9")
                SetMusic(game9Music != null ? game9Music : gameplayMusic, gameVol);
            else if (currentSceneName.StartsWith("игра"))
                SetMusic(gameplayMusic, gameVol);
            else if (currentSceneName == "журнал")
                SetMusic(journalMusic, gameVol);
            else
                StopMusic();
        }
        catch (MissingReferenceException) { }
    }

    public void ApplyCurrentVolume()
    {
        if (this == null || audioSource == null) return;

        try
        {
            string scene = SceneManager.GetActiveScene().name;
            bool isMenu = IsMenuScene(scene);

            float vol = isMenu
                ? PlayerPrefs.GetFloat("MenuMusicVolume", 50f) / 100f
                : PlayerPrefs.GetFloat("GameMusicVolume", 50f) / 100f;

            audioSource.volume = Mathf.Clamp01(vol);
        }
        catch (MissingReferenceException) { }
    }

    private void SetMusic(AudioClip clip, float volume)
    {
        if (this == null || audioSource == null) return;

        try
        {
            if (clip == null)
            {
                StopMusic();
                return;
            }

            audioSource.volume = Mathf.Clamp01(volume);

            if (audioSource.clip != clip)
            {
                audioSource.clip = clip;
                audioSource.time = 0f;
                audioSource.Play();
            }
            else if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        catch (MissingReferenceException) { }
    }

    public void PlayCustom(AudioClip clip, float startTime = 0f, bool loop = true)
    {
        if (this == null || audioSource == null || clip == null) return;

        try
        {
            audioSource.Stop();
            audioSource.clip = clip;
            audioSource.loop = loop;
            audioSource.time = Mathf.Clamp(startTime, 0f, Mathf.Max(0f, clip.length - 0.01f));
            audioSource.volume = Mathf.Clamp01(PlayerPrefs.GetFloat("GameMusicVolume", 50f) / 100f);
            audioSource.Play();
        }
        catch (MissingReferenceException) { }
    }

    public void PauseMusic()
    {
        if (this == null || audioSource == null) return;
        try { if (audioSource.isPlaying) audioSource.Pause(); }
        catch (MissingReferenceException) { }
    }

    public void ResumeMusic()
    {
        if (this == null || audioSource == null) return;
        try { if (!audioSource.isPlaying && audioSource.clip != null) audioSource.UnPause(); }
        catch (MissingReferenceException) { }
    }

    public void SetMusicTime(float seconds)
    {
        if (this == null || audioSource == null || audioSource.clip == null) return;
        try { audioSource.time = Mathf.Clamp(seconds, 0f, audioSource.clip.length); }
        catch (MissingReferenceException) { }
    }

    public void SetPitch(float pitch)
    {
        if (this == null || audioSource == null) return;
        try { audioSource.pitch = pitch; }
        catch (MissingReferenceException) { }
    }

    public void StopMusic()
    {
        if (this == null || audioSource == null) return;
        try { audioSource.Stop(); }
        catch (MissingReferenceException) { }
    }
}