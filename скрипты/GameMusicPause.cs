using UnityEngine;

public class GameMusicPause : MonoBehaviour
{
    [Header("Музыка")]
    public AudioClip musicClip;
    public bool playOnStart = true;
    public bool loop = true;

    [Header("Пауза вместе с игрой")]
    [Tooltip("Если Time.timeScale == 0, музыка ставится на паузу")]
    public bool pauseWithTimeScale = true;

    private AudioSource audioSource;
    private bool pausedByTimeScale;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = loop;
        audioSource.spatialBlend = 0f;

        if (musicClip != null)
            audioSource.clip = musicClip;

        ApplyVolume();

        if (playOnStart && audioSource.clip != null && !audioSource.isPlaying)
            audioSource.Play();
    }

    void Update()
    {
        if (!pauseWithTimeScale || audioSource == null || audioSource.clip == null) return;

        if (Time.timeScale == 0f && audioSource.isPlaying)
        {
            audioSource.Pause();
            pausedByTimeScale = true;
        }
        else if (Time.timeScale > 0f && pausedByTimeScale && !audioSource.isPlaying)
        {
            audioSource.UnPause();
            pausedByTimeScale = false;
        }
    }

    public void ApplyVolume()
    {
        if (audioSource == null) return;
        float savedVolume = PlayerPrefs.GetFloat("GameMusicVolume", 50f);
        audioSource.volume = savedVolume / 100f;
    }

    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Pause();
    }

    public void ResumeMusic()
    {
        if (audioSource != null && !audioSource.isPlaying && audioSource.clip != null)
            audioSource.UnPause();
    }

    public void StopMusic()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
}