using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private RectTransform hourHand;
    [SerializeField] private RectTransform minuteHand;

    [Header("Fade")]
    [SerializeField] private float fadeInDuration = 0.6f;
    [SerializeField] private float fadeOutDuration = 1.2f;

    [Header("Clock")]
    [SerializeField] private float spinDuration = 1.5f;
    [SerializeField] private float handSpeed = 720f;

    [Header("Audio")]
    [SerializeField] private AudioClip tickClip;
    [SerializeField] private float tickInterval = 0.08f;
    [SerializeField] private float tickBaseVolume = 0.6f;

    [Header("Game")]
    [SerializeField] private bool pauseTimeScale = true;

    private AudioSource tickSource;
    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        tickSource = GetComponent<AudioSource>();
        if (tickSource == null) tickSource = gameObject.AddComponent<AudioSource>();
        tickSource.playOnAwake = false;
        tickSource.loop = false;

        if (panelGroup != null)
        {
            panelGroup.alpha = 0f;
            panelGroup.blocksRaycasts = false;
        }
    }

    public void StartTransition(string nextSceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(TransitionRoutine(nextSceneName));
    }

    private IEnumerator TransitionRoutine(string nextSceneName)
    {
        isTransitioning = true;
        if (panelGroup != null) panelGroup.blocksRaycasts = true;
        PauseGame();

        yield return Fade(0f, 1f, fadeInDuration);

        float hourAngle = hourHand != null ? hourHand.localEulerAngles.z : 0f;
        float minuteAngle = minuteHand != null ? minuteHand.localEulerAngles.z : 0f;

        yield return Spin(minuteAngle, hourAngle, spinDuration, (minA, hA) =>
        {
            minuteAngle = minA;
            hourAngle = hA;
        });

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nextSceneName);
            while (asyncLoad != null && !asyncLoad.isDone)
                yield return null;
        }

        yield return null;
        ResumeGame();

        yield return SpinAndFadeOut(minuteAngle, hourAngle, fadeOutDuration);

        if (panelGroup != null) panelGroup.alpha = 0f;
        if (panelGroup != null) panelGroup.blocksRaycasts = false;
        if (tickSource != null) tickSource.Stop();
        isTransitioning = false;
    }

    private IEnumerator Spin(float startMinute, float startHour, float duration, System.Action<float, float> onEnd)
    {
        float t = 0f;
        float minuteAngle = startMinute;
        float hourAngle = startHour;
        float tickTimer = 0f;

        while (t < duration)
        {
            if (!this || !gameObject.activeInHierarchy || hourHand == null || minuteHand == null) yield break;

            float dt = Time.unscaledDeltaTime;
            t += dt;

            minuteAngle -= handSpeed * dt;
            hourAngle -= (handSpeed / 12f) * dt;

            minuteHand.localRotation = Quaternion.Euler(0, 0, minuteAngle);
            hourHand.localRotation = Quaternion.Euler(0, 0, hourAngle);

            tickTimer += dt;
            if (tickTimer >= tickInterval) { tickTimer = 0f; PlayTick(1f); }

            yield return null;
        }

        onEnd?.Invoke(minuteAngle, hourAngle);
    }

    private IEnumerator SpinAndFadeOut(float startMinute, float startHour, float duration)
    {
        float t = 0f;
        float minuteAngle = startMinute;
        float hourAngle = startHour;
        float tickTimer = 0f;

        while (t < duration)
        {
            if (!this || !gameObject.activeInHierarchy || panelGroup == null || hourHand == null || minuteHand == null) yield break;

            float dt = Time.unscaledDeltaTime;
            t += dt;
            float progress = t / duration;

            panelGroup.alpha = Mathf.Lerp(1f, 0f, progress);

            minuteAngle -= handSpeed * dt;
            hourAngle -= (handSpeed / 12f) * dt;

            minuteHand.localRotation = Quaternion.Euler(0, 0, minuteAngle);
            hourHand.localRotation = Quaternion.Euler(0, 0, hourAngle);

            tickTimer += dt;
            if (tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                float scale = 1f - progress;
                PlayTick(scale);
            }

            yield return null;
        }

        if (tickSource != null) tickSource.Stop();
        if (panelGroup != null) panelGroup.alpha = 0f;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            if (!this || !gameObject.activeInHierarchy || panelGroup == null) yield break;

            t += Time.unscaledDeltaTime;
            panelGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        if (panelGroup != null) panelGroup.alpha = to;
    }

    private void PlayTick(float scaleFactor)
    {
        if (tickSource == null || tickClip == null) return;

        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        float finalVolume = tickBaseVolume * sfxVolume * scaleFactor;

        if (finalVolume <= 0.01f) return;

        tickSource.Stop();
        tickSource.clip = tickClip;
        tickSource.volume = finalVolume;
        tickSource.Play();
    }

    private void PauseGame() { if (pauseTimeScale) Time.timeScale = 0f; }
    private void ResumeGame() { if (pauseTimeScale) Time.timeScale = 1f; }
}