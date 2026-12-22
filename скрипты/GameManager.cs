using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Ссылки")]
    public ShieldPlate[] plates;
    public RoundSettings[] rounds;

    [Header("UI (опционально)")]
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI messageText;
    public Image timerBar;

    [Header("Тайминги между раундами")]
    public float delayBeforeRound = 0.8f;
    public float delayBetweenRounds = 1.2f;

    [Header("Звук (опционально)")]
    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip roundCompleteSound;

    public event Action OnLocationComplete;
    public event Action OnLocationFailed;

    private List<int> _sequence = new List<int>();
    private int _currentRoundIndex;
    private int _expectedInputIndex;
    private bool _awaitingInput;
    private int _pendingSymbol = -1;
    private bool _roundCompleted;
    private bool _gameOver;
    private Vector2[] _initialPositions;

    public int CurrentRoundIndex => _currentRoundIndex;

    private void Start()
    {
        _initialPositions = new Vector2[plates.Length];
        for (int i = 0; i < plates.Length; i++)
        {
            _initialPositions[i] = plates[i].RectTransform.anchoredPosition;
            plates[i].OnClicked += HandlePlateClicked;
        }

        if (timerBar != null) timerBar.fillAmount = 1f;

        int startRound = 0;
        if (PlayerPrefs.HasKey("SavedGameRound"))
        {
            startRound = PlayerPrefs.GetInt("SavedGameRound", 0);
            PlayerPrefs.DeleteKey("SavedGameRound");
            PlayerPrefs.Save();
        }

        StartCoroutine(GameFlow(startRound));
    }

    private void OnDestroy()
    {
        foreach (var p in plates)
            if (p != null) p.OnClicked -= HandlePlateClicked;
    }

    private IEnumerator GameFlow(int startRound = 0)
    {
        for (_currentRoundIndex = startRound; _currentRoundIndex < rounds.Length; _currentRoundIndex++)
        {
            yield return StartCoroutine(RunRound(rounds[_currentRoundIndex]));

            if (_gameOver) yield break;

            // Пауза только МЕЖДУ раундами, не после последнего
            if (_currentRoundIndex < rounds.Length - 1)
                yield return new WaitForSeconds(delayBetweenRounds);
        }

        SetMessage("Локация пройдена!");
        OnLocationComplete?.Invoke();
    }

    private IEnumerator RunRound(RoundSettings settings)
    {
        _roundCompleted = false;
        SetRoundText($"Раунд {_currentRoundIndex + 1} / {rounds.Length}");
        SetMessage("Смотри...");
        ResetAllLit();

        _sequence.Clear();
        for (int i = 0; i < settings.sequenceLength; i++)
            _sequence.Add(UnityEngine.Random.Range(0, 4));

        Debug.Log($"[Round {_currentRoundIndex + 1}] Sequence: {string.Join(", ", _sequence)}");

        yield return new WaitForSeconds(delayBeforeRound);

        yield return StartCoroutine(ShowSequence(settings));

        if (settings.swapsInFinalRound && settings.swapCount > 0)
        {
            SetMessage("Следи!");
            yield return new WaitForSeconds(0.3f);
            yield return StartCoroutine(SwapPlates(settings));
            yield return new WaitForSeconds(0.3f);
        }

        SetMessage("Повтори!");
        yield return StartCoroutine(WaitForPlayerInput(settings));

        if (!_roundCompleted)
        {
            SetMessage("Ошибка! Начинаем заново...");
            PlaySfx(wrongSound);
            yield return new WaitForSeconds(1.5f);

            for (int i = 0; i < plates.Length; i++)
                plates[i].MoveTo(_initialPositions[i], 0.3f);
            yield return new WaitForSeconds(0.4f);

            _gameOver = true;
            OnLocationFailed?.Invoke();

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        PlaySfx(roundCompleteSound);
    }

    private IEnumerator ShowSequence(RoundSettings settings)
    {
        foreach (int symbolId in _sequence)
        {
            var plate = FindPlate(symbolId);
            if (plate == null) continue;

            plate.SetLit(true);
            yield return new WaitForSeconds(settings.flashDuration);
            plate.SetLit(false);
            yield return new WaitForSeconds(settings.gapBetweenFlashes);
        }
    }

    private IEnumerator SwapPlates(RoundSettings settings)
    {
        for (int i = 0; i < settings.swapCount; i++)
        {
            int a = UnityEngine.Random.Range(0, plates.Length);
            int b = UnityEngine.Random.Range(0, plates.Length);
            while (b == a) b = UnityEngine.Random.Range(0, plates.Length);

            var plateA = plates[a];
            var plateB = plates[b];

            Vector2 posA = plateA.RectTransform.anchoredPosition;
            Vector2 posB = plateB.RectTransform.anchoredPosition;

            plateA.MoveTo(posB, settings.swapDuration);
            plateB.MoveTo(posA, settings.swapDuration);

            yield return new WaitForSeconds(settings.swapDuration + settings.pauseBetweenSwaps);
        }
    }

    private IEnumerator WaitForPlayerInput(RoundSettings settings)
    {
        _awaitingInput = true;
        _expectedInputIndex = 0;

        while (_expectedInputIndex < _sequence.Count)
        {
            float timeLeft = settings.playerReactionWindow;
            _pendingSymbol = -1;
            UpdateTimerBar(1f);

            while (timeLeft > 0f && _pendingSymbol == -1)
            {
                timeLeft -= Time.deltaTime;
                UpdateTimerBar(timeLeft / settings.playerReactionWindow);
                yield return null;
            }

            if (_pendingSymbol == -1)
            {
                _awaitingInput = false;
                UpdateTimerBar(0f);
                SetMessage("Не успел!");
                yield break;
            }

            if (_pendingSymbol != _sequence[_expectedInputIndex])
            {
                _awaitingInput = false;
                UpdateTimerBar(0f);
                SetMessage("Неверный герб!");
                yield break;
            }

            var clicked = FindPlate(_pendingSymbol);
            if (clicked != null) clicked.PulseOnClick();
            PlaySfx(correctSound);

            _expectedInputIndex++;
        }

        _awaitingInput = false;
        _roundCompleted = true;
        UpdateTimerBar(1f);
        SetMessage("Верно!");
        yield return new WaitForSeconds(0.1f);
    }

    private void HandlePlateClicked(int symbolId)
    {
        if (!_awaitingInput) return;
        if (_pendingSymbol != -1) return;
        _pendingSymbol = symbolId;
    }

    private ShieldPlate FindPlate(int symbolId)
    {
        foreach (var p in plates)
            if (p.symbolId == symbolId) return p;
        return null;
    }

    private void ResetAllLit()
    {
        foreach (var p in plates) p.SetLit(false);
    }

    private void UpdateTimerBar(float fill)
    {
        if (timerBar != null) timerBar.fillAmount = Mathf.Clamp01(fill);
    }

    private void SetRoundText(string text)
    {
        if (roundText != null) roundText.text = text;
    }

    private void SetMessage(string text)
    {
        if (messageText != null) messageText.text = text;
    }

    // Проигрывание звука с учётом ползунка "Звуки" (SFXVolume)
    private void PlaySfx(AudioClip clip, float baseVolume = 1f)
    {
        if (clip == null || audioSource == null) return;

        float sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f);
        float finalVolume = sfxVolume * baseVolume;

        if (finalVolume <= 0.0001f) return; // при 0% на ползунке молчим

        audioSource.PlayOneShot(clip, finalVolume);
    }
}