using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TaxiTransitionManager : MonoBehaviour
{
    public static TaxiTransitionManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private RectTransform taxi;
    [SerializeField] private RectTransform frontWheel;
    [SerializeField] private RectTransform rearWheel;
    [SerializeField] private RectTransform roadLines;

    [Header("Skip Transition")]
    [Tooltip("Сцены, при переходе в которые НЕ должно быть никакого перехода (ни чёрного фона, ни такси).")]
    [SerializeField] private string[] skipTaxiScenes = new[] { "сцены/меню", "меню" };

    [Header("Fade")]
    [SerializeField] private float fadeInDuration = 0.6f;
    [SerializeField] private float fadeOutDuration = 1.2f;

    [Header("Taxi")]
    [SerializeField] private float driveDuration = 1.5f;
    [SerializeField] private float wheelSpeed = 720f;
    [SerializeField] private float roadScrollSpeed = 600f;
    [SerializeField] private float roadLineWrapDistance = 200f;
    [SerializeField] private float taxiBobAmount = 3f;
    [SerializeField] private float taxiBobSpeed = 12f;

    [Header("Audio")]
    [SerializeField] private AudioClip engineClip;
    [SerializeField] private float engineBaseVolume = 0.7f;

    [Header("Game")]
    [SerializeField] private bool pauseTimeScale = true;

    private AudioSource engineSource;
    private bool isTransitioning;
    private Vector2 taxiBasePos;
    private Vector2 roadLinesBasePos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        engineSource = GetComponent<AudioSource>();
        if (engineSource == null) engineSource = gameObject.AddComponent<AudioSource>();
        engineSource.playOnAwake = false;
        engineSource.loop = true;

        if (taxi != null) taxiBasePos = taxi.anchoredPosition;
        if (roadLines != null) roadLinesBasePos = roadLines.anchoredPosition;

        if (panelGroup != null)
        {
            panelGroup.alpha = 0f;
            panelGroup.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Страховка: в сцене меню такси гарантированно выключено, даже если ссылки пересоздались.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool skip = ShouldSkipTaxi(scene.name);
        SetTaxiVisible(!skip);
        if (skip && engineSource != null) engineSource.Stop();
        if (skip && panelGroup != null)
        {
            panelGroup.alpha = 0f;
            panelGroup.blocksRaycasts = false;
        }
    }

    public void StartTransition(string nextSceneName)
    {
        if (isTransitioning) return;

        // Переход в сцену из списка skipTaxiScenes (меню) — БЕЗ перехода вообще:
        // ни чёрного фона, ни такси, ни паузы, ни звука. Мгновенная загрузка сцены.
        if (ShouldSkipTaxi(nextSceneName))
        {
            isTransitioning = true;

            if (engineSource != null) engineSource.Stop();
            SetTaxiVisible(false);
            if (panelGroup != null)
            {
                panelGroup.alpha = 0f;
                panelGroup.blocksRaycasts = false;
            }

            StartCoroutine(LoadSceneInstant(nextSceneName));
            return;
        }

        StartCoroutine(TransitionRoutine(nextSceneName));
    }

    private IEnumerator LoadSceneInstant(string nextSceneName)
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nextSceneName);
            while (asyncLoad != null && !asyncLoad.isDone)
                yield return null;
        }
        isTransitioning = false;
    }

    private static string NormalizeSceneName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return string.Empty;
        int slash = sceneName.LastIndexOf('/');
        return (slash >= 0 ? sceneName.Substring(slash + 1) : sceneName).Trim();
    }

    private bool ShouldSkipTaxi(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;

        string target = NormalizeSceneName(sceneName);

        // Сцена меню из Build Profiles: "сцены/меню" / "меню"
        if (string.Equals(target, "меню", System.StringComparison.OrdinalIgnoreCase))
            return true;

        if (skipTaxiScenes != null)
        {
            for (int i = 0; i < skipTaxiScenes.Length; i++)
            {
                string skip = NormalizeSceneName(skipTaxiScenes[i]);
                if (!string.IsNullOrEmpty(skip) &&
                    string.Equals(skip, target, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            }
        }

        return false;
    }

    private void SetTaxiVisible(bool visible)
    {
        if (taxi != null) taxi.gameObject.SetActive(visible);
        if (frontWheel != null) frontWheel.gameObject.SetActive(visible);
        if (rearWheel != null) rearWheel.gameObject.SetActive(visible);
        if (roadLines != null) roadLines.gameObject.SetActive(visible);
    }

    private IEnumerator TransitionRoutine(string nextSceneName)
    {
        isTransitioning = true;
        if (panelGroup != null) panelGroup.blocksRaycasts = true;
        PauseGame();

        SetTaxiVisible(true);

        if (taxi != null) taxi.anchoredPosition = taxiBasePos;
        if (roadLines != null) roadLines.anchoredPosition = roadLinesBasePos;

        yield return Fade(0f, 1f, fadeInDuration);

        PlayEngine(1f);

        float wheelAngle = 0f;
        float roadOffset = 0f;
        float bobPhase = 0f;

        yield return Drive(driveDuration, false, (w, r, b) =>
        {
            wheelAngle = w;
            roadOffset = r;
            bobPhase = b;
        });

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nextSceneName);
            while (asyncLoad != null && !asyncLoad.isDone)
                yield return null;
        }

        yield return null;
        ResumeGame();

        yield return DriveAndFadeOut(fadeOutDuration, wheelAngle, roadOffset, bobPhase);

        if (panelGroup != null) { panelGroup.alpha = 0f; panelGroup.blocksRaycasts = false; }
        if (engineSource != null) engineSource.Stop();

        isTransitioning = false;
    }

    private IEnumerator Drive(float duration, bool fadeOut, System.Action<float, float, float> onEnd)
    {
        float t = 0f;
        float wheelAngle = 0f;
        float roadOffset = 0f;
        float bobPhase = 0f;

        while (t < duration)
        {
            if (!this || !gameObject.activeInHierarchy || frontWheel == null || rearWheel == null) yield break;
            float dt = Time.unscaledDeltaTime;
            t += dt;

            wheelAngle -= wheelSpeed * dt;
            roadOffset += roadScrollSpeed * dt;
            bobPhase += taxiBobSpeed * dt;

            ApplyFrame(wheelAngle, roadOffset, bobPhase);
            yield return null;
        }
        onEnd?.Invoke(wheelAngle, roadOffset, bobPhase);
    }

    private IEnumerator DriveAndFadeOut(float duration, float startWheel, float startRoad, float startBob)
    {
        float t = 0f;
        float wheelAngle = startWheel;
        float roadOffset = startRoad;
        float bobPhase = startBob;
        float startVol = engineSource != null ? engineSource.volume : 0f;

        while (t < duration)
        {
            if (!this || !gameObject.activeInHierarchy || panelGroup == null) yield break;
            float dt = Time.unscaledDeltaTime;
            t += dt;
            float progress = Mathf.Clamp01(t / duration);

            panelGroup.alpha = Mathf.Lerp(1f, 0f, progress);
            float speedMul = Mathf.Lerp(1f, 0.3f, progress);

            wheelAngle -= wheelSpeed * speedMul * dt;
            roadOffset += roadScrollSpeed * speedMul * dt;
            bobPhase += taxiBobSpeed * speedMul * dt;

            ApplyFrame(wheelAngle, roadOffset, bobPhase);

            if (engineSource != null)
                engineSource.volume = startVol * (1f - progress);

            yield return null;
        }
        if (engineSource != null) engineSource.Stop();
        if (panelGroup != null) panelGroup.alpha = 0f;
    }

    private void ApplyFrame(float wheelAngle, float roadOffset, float bobPhase)
    {
        if (this == null) return;

        if (frontWheel != null) frontWheel.localRotation = Quaternion.Euler(0f, 0f, wheelAngle);
        if (rearWheel != null) rearWheel.localRotation = Quaternion.Euler(0f, 0f, wheelAngle);

        if (roadLines != null)
        {
            float x = -(roadOffset % roadLineWrapDistance);
            roadLines.anchoredPosition = roadLinesBasePos + new Vector2(x, 0f);
        }

        if (taxi != null)
        {
            float y = Mathf.Sin(bobPhase) * taxiBobAmount;
            taxi.anchoredPosition = taxiBasePos + new Vector2(0f, y);
        }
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

    private void PlayEngine(float scaleFactor)
    {
        if (engineSource == null || engineClip == null) return;
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        float finalVolume = engineBaseVolume * sfxVolume * scaleFactor;
        if (finalVolume <= 0.01f) return;

        engineSource.Stop();
        engineSource.clip = engineClip;
        engineSource.volume = finalVolume;
        engineSource.loop = true;
        engineSource.Play();
    }

    private void PauseGame() { if (pauseTimeScale) Time.timeScale = 0f; }
    private void ResumeGame() { if (pauseTimeScale) Time.timeScale = 1f; }
}