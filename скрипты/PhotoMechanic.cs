using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DG.Tweening;

public class PhotoMechanic : MonoBehaviour
{
    [Header("Ссылки")]
    public MouseCameraFollow mouseFollow;
    public Image flashImage;
    public RectTransform wordListPanel;

    [Header("Звук фотоаппарата")]
    public AudioClip shutterClip;
    [Range(0f, 2f)] public float shutterVolumeMultiplier = 1f;
    private AudioSource sfxSource;

    [Header("Список нужных слов (имена как в Hierarchy)")]
    public List<string> targetWords = new List<string>();

    [Header("Настройки вспышки и исчезновения")]
    public float flashMaxAlpha = 0.65f;
    public float flashFadeIn = 0.08f;
    public float flashFadeOut = 0.35f;
    public float symbolFadeDuration = 0.3f;

    [Header("Ключ (появляется после всех слов)")]
    public GameObject keyObject;
    public SpriteRenderer keyRenderer;
    public AudioClip keyFoundSound;
    [Range(0f, 2f)] public float keySoundVolumeMultiplier = 1f;
    public float keyRevealDelay = 0.5f;
    public float returnDelayAfterKey = 0.6f;
    public string returnSceneName = "долок4";
    public bool useClockTransition = true;

    [Header("Надпись 'найди ключ' в списке (необязательно)")]
    public TMP_Text keyHintTMP;
    public Text keyHintLegacy;

    // Внутренний сет хранит НОРМАЛИЗОВАННЫЕ (обрезанные) имена в нижнем регистре
    private HashSet<string> foundWords = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
    private string progressKey;

    private bool keyStageActive = false;
    private bool keyFound = false;

    void Awake()
    {
        GameObject sfxObj = new GameObject("ShutterAudio");
        sfxObj.transform.SetParent(transform, false);
        sfxSource = sfxObj.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = 1f;

        progressKey = "PhotoProgress_" + SceneManager.GetActiveScene().name;

        if (keyObject != null)
        {
            if (keyRenderer == null)
                keyRenderer = keyObject.GetComponentInChildren<SpriteRenderer>(true);
            keyObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("PhotoMechanic: keyObject НЕ НАЗНАЧЕН в Inspector — ключ никогда не появится!");
        }

        EnsureKeyHintUI();
        ShowKeyHint(false);
    }

    void Start()
    {
        if (flashImage != null)
        {
            Color c = flashImage.color;
            c.a = 0f;
            flashImage.color = c;
        }

        LoadProgress();
    }

    void Update()
    {
        if (PauseMenu.IsGamePaused || Time.timeScale <= 0f)
            return;

        if (Input.GetKeyDown(KeyCode.E))
            TryTakePhoto();
    }

    // Нормализация имени: обрезаем пробелы, приводим к нижнему регистру
    static string Norm(string s)
    {
        return string.IsNullOrEmpty(s) ? string.Empty : s.Trim().ToLowerInvariant();
    }

    void TryTakePhoto()
    {
        if (PauseMenu.IsGamePaused || Time.timeScale <= 0f) return;

        if (mouseFollow == null)
        {
            Debug.LogWarning("PhotoMechanic: не назначен Mouse Follow в Inspector!");
            return;
        }
        if (mouseFollow.cameraMask == null) return;

        Vector3 center = mouseFollow.MaskWorldCenter;
        Vector2 size = mouseFollow.MaskWorldSize;
        Bounds viewBounds = new Bounds(center, new Vector3(size.x, size.y, 10f));

        // 1. Этап ключа — проверяем ключ
        if (keyStageActive && !keyFound && keyObject != null && keyObject.activeInHierarchy)
        {
            if (keyRenderer == null)
                keyRenderer = keyObject.GetComponentInChildren<SpriteRenderer>(true);

            if (keyRenderer != null && keyRenderer.bounds.Intersects(viewBounds))
            {
                StartCoroutine(CollectKeySequence());
                return;
            }
        }

        // 2. Поиск символов на стене
        SpriteRenderer[] allSprites = FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude);

        foreach (SpriteRenderer sr in allSprites)
        {
            if (sr == null || !sr.gameObject.activeInHierarchy) continue;
            if (!sr.CompareTag("Symbol")) continue;
            if (keyRenderer != null && sr == keyRenderer) continue;

            if (!sr.bounds.Intersects(viewBounds)) continue;

            string symbolName = sr.gameObject.name;
            string symbolNorm = Norm(symbolName);

            if (IsTargetWord(symbolName) && !foundWords.Contains(symbolNorm))
            {
                foundWords.Add(symbolNorm);   // ← храним НОРМАЛИЗОВАННОЕ имя
                Debug.Log($"Сфотографировано: '{symbolName}' ({foundWords.Count}/{targetWords.Count})");

                SaveProgress();

                PlayFlash();
                CrossOutWordInUI(symbolName);
                StartCoroutine(FadeOutSymbol(sr));

                if (AreAllWordsFound() && !keyStageActive)
                {
                    StartCoroutine(RevealKeySequence());
                }

                return;
            }
            else if (!IsTargetWord(symbolName))
            {
                Debug.Log($"Ложный символ: '{symbolName}'");
            }
        }
    }

    // ---------- ЭТАП КЛЮЧА ----------

    IEnumerator RevealKeySequence()
    {
        if (keyStageActive) yield break;
        keyStageActive = true;

        // Realtime — чтобы пауза (timeScale=0) не ломала появление ключа
        yield return new WaitForSecondsRealtime(keyRevealDelay);

        EnterKeyStage();
    }

    void EnterKeyStage()
    {
        keyStageActive = true;

        Debug.Log($"EnterKeyStage: keyObject={(keyObject != null ? keyObject.name : "NULL")}, " +
                  $"keyFound={keyFound}, parentActive={(keyObject != null && keyObject.transform.parent != null ? keyObject.transform.parent.gameObject.activeInHierarchy : true)}");

        EnsureKeyHintUI();
        ShowKeyHint(true);

        if (keyObject == null)
        {
            Debug.LogError("PhotoMechanic: keyObject == null! Назначьте объект ключа в Inspector.");
            return;
        }

        if (keyFound) return;

        // Проверка активных родителей
        Transform p = keyObject.transform.parent;
        while (p != null)
        {
            if (!p.gameObject.activeSelf)
            {
                Debug.LogWarning($"PhotoMechanic: родитель ключа '{p.name}' ВЫКЛЮЧЕН — ключ не будет виден!");
                break;
            }
            p = p.parent;
        }

        if (keyRenderer == null)
            keyRenderer = keyObject.GetComponentInChildren<SpriteRenderer>(true);

        if (keyRenderer == null)
            Debug.LogWarning("PhotoMechanic: у ключа не найден SpriteRenderer (ни на самом объекте, ни на детях).");
        else if (!keyRenderer.gameObject.activeSelf)
            Debug.LogWarning($"PhotoMechanic: SpriteRenderer ключа на объекте '{keyRenderer.gameObject.name}' ВЫКЛЮЧЕН — включите его или снимите SpriteRenderer на сам keyObject.");

        KeySway sway = keyObject.GetComponent<KeySway>();
        if (sway == null)
            sway = keyObject.AddComponent<KeySway>();

        keyObject.SetActive(true);

        Debug.Log("Все слова найдены! Появился ключ.");
    }

    IEnumerator CollectKeySequence()
    {
        if (keyFound) yield break;
        keyFound = true;

        PlayFlash();
        PlayKeySound();

        if (keyObject != null)
        {
            KeySway sway = keyObject.GetComponent<KeySway>();
            if (sway != null) sway.enabled = false;
        }

        if (keyRenderer != null)
            yield return StartCoroutine(FadeOutSymbol(keyRenderer));
        else if (keyObject != null)
            keyObject.SetActive(false);

        ShowKeyHint(false);

        yield return new WaitForSecondsRealtime(returnDelayAfterKey);

        string currentScene = SceneManager.GetActiveScene().name;
        string numberStr = Regex.Replace(currentScene, "[^0-9]", "");
        int levelNum = 4;
        if (!string.IsNullOrEmpty(numberStr))
            int.TryParse(numberStr, out levelNum);

        string saveKey = (levelNum == 1) ? "GameCompleted" : "Game" + levelNum + "Completed";
        string keyKey = (levelNum == 1) ? "HasKey" : "HasKey" + levelNum;

        PlayerPrefs.DeleteKey(keyKey);
        PlayerPrefs.SetInt(saveKey, 1);
        PlayerPrefs.DeleteKey("SavedGameRound");
        PlayerPrefs.DeleteKey(progressKey);
        GameSession.returningFromSettings = true;
        PlayerPrefs.Save();

        string targetScene = string.IsNullOrEmpty(returnSceneName)
            ? "долок" + levelNum
            : returnSceneName;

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

    void PlayKeySound()
    {
        if (keyFoundSound == null || sfxSource == null) return;

        float sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f);
        float finalVolume = sfxVolume * keySoundVolumeMultiplier;
        if (finalVolume <= 0.0001f) return;

        sfxSource.PlayOneShot(keyFoundSound, finalVolume);
    }

    // ---------- ПРОВЕРКА ВСЕХ СЛОВ ----------

    bool AreAllWordsFound()
    {
        if (targetWords == null || targetWords.Count == 0) return false;

        foreach (string w in targetWords)
        {
            string norm = Norm(w);
            if (!foundWords.Contains(norm))
            {
                Debug.LogWarning($"PhotoMechanic: ещё не найдено слово '{w}'. " +
                                 "Проверьте, что объект с таким именем есть в сцене и имеет тег 'Symbol'.");
                return false;
            }
        }
        return true;
    }

    // ---------- СОХРАНЕНИЕ / ЗАГРУЗКА ----------

    void SaveProgress()
    {
        if (string.IsNullOrEmpty(progressKey)) return;
        string data = string.Join("|", foundWords);
        PlayerPrefs.SetString(progressKey, data);
        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        if (string.IsNullOrEmpty(progressKey)) return;

        string data = PlayerPrefs.GetString(progressKey, "");
        if (!string.IsNullOrEmpty(data))
        {
            string[] savedWords = data.Split('|');
            foreach (string raw in savedWords)
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;

                string norm = Norm(raw);
                foundWords.Add(norm);
                CrossOutWordInUI(raw.Trim());
                HideSymbolOnWall(raw.Trim());
            }

            Debug.Log($"PhotoMechanic: восстановлен прогресс ({foundWords.Count}/{targetWords.Count})");
        }

        if (AreAllWordsFound() && !keyStageActive && !keyFound)
        {
            EnterKeyStage();
        }
    }

    void HideSymbolOnWall(string symbolName)
    {
        string target = Norm(symbolName);
        SpriteRenderer[] allSprites = FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude);
        foreach (SpriteRenderer sr in allSprites)
        {
            if (sr == null) continue;
            if (!sr.CompareTag("Symbol")) continue;

            if (Norm(sr.gameObject.name) == target)
                sr.gameObject.SetActive(false);
        }
    }

    // ---------- ЗВУК / ВСПЫШКА / UI ----------

    void PlayShutterSound()
    {
        if (shutterClip == null || sfxSource == null) return;

        float sfxPercent = PlayerPrefs.GetFloat("SFXVolume", 100f);
        float sfxVolume = Mathf.Clamp01(sfxPercent / 100f);
        float finalVolume = sfxVolume * shutterVolumeMultiplier;
        if (finalVolume <= 0.0001f) return;

        sfxSource.volume = 1f;
        sfxSource.PlayOneShot(shutterClip, finalVolume);
    }

    bool IsTargetWord(string name)
    {
        string n = Norm(name);
        foreach (string w in targetWords)
        {
            if (Norm(w) == n) return true;
        }
        return false;
    }

    void PlayFlash(Color? customColor = null, float? customMaxAlpha = null)
    {
        PlayShutterSound();
        if (flashImage == null) return;

        Color col = customColor ?? new Color(1f, 0.97f, 0.85f, 0f);
        float maxA = customMaxAlpha ?? flashMaxAlpha;

        flashImage.DOKill();
        col.a = 0f;
        flashImage.color = col;

        Sequence seq = DOTween.Sequence();
        seq.Append(flashImage.DOFade(maxA, flashFadeIn).SetEase(Ease.OutQuad));
        seq.Append(flashImage.DOFade(0f, flashFadeOut).SetEase(Ease.InQuad));
    }

    IEnumerator FadeOutSymbol(SpriteRenderer sr)
    {
        Color startColor = sr.color;
        float t = 0f;
        while (t < symbolFadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / symbolFadeDuration);
            sr.color = new Color(startColor.r, startColor.g, startColor.b, a);
            yield return null;
        }
        sr.color = startColor;
        sr.gameObject.SetActive(false);
    }

    void CrossOutWordInUI(string symbolName)
    {
        string target = Norm(symbolName);
        Transform searchRoot = wordListPanel != null ? (Transform)wordListPanel : null;

        TMP_Text[] tmpTexts = searchRoot != null
            ? searchRoot.GetComponentsInChildren<TMP_Text>(true)
            : FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude);

        foreach (TMP_Text txt in tmpTexts)
        {
            if (txt == keyHintTMP) continue;

            string clean = txt.text.Replace("<s>", "").Replace("</s>", "").Trim();
            if (Norm(clean) == target)
            {
                txt.text = $"<s>{clean}</s>";
                txt.color = new Color(0.45f, 0.45f, 0.45f, 0.85f);
                return;
            }
        }

        Text[] legacyTexts = searchRoot != null
            ? searchRoot.GetComponentsInChildren<Text>(true)
            : FindObjectsByType<Text>(FindObjectsInactive.Exclude);

        foreach (Text txt in legacyTexts)
        {
            if (txt == keyHintLegacy) continue;

            if (Norm(txt.text) == target)
            {
                txt.color = new Color(0.45f, 0.45f, 0.45f, 0.85f);
                if (txt.rectTransform.Find("StrikeLine") == null)
                    CreateStrikeLine(txt.rectTransform);
                return;
            }
        }
    }

    void CreateStrikeLine(RectTransform wordRect)
    {
        GameObject lineObj = new GameObject("StrikeLine", typeof(RectTransform), typeof(Image));
        lineObj.transform.SetParent(wordRect, false);

        RectTransform rt = lineObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.offsetMin = new Vector2(0f, -1.5f);
        rt.offsetMax = new Vector2(0f, 1.5f);

        Image img = lineObj.GetComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);
        img.raycastTarget = false;
    }

    // ---------- ПОДСКАЗКА "НАЙДИ КЛЮЧ" ----------

    void EnsureKeyHintUI()
    {
        if (keyHintTMP != null || keyHintLegacy != null) return;

        Transform parent = wordListPanel != null ? (Transform)wordListPanel : null;
        if (parent == null) return;

        Transform existing = parent.Find("KeyHint");
        if (existing != null)
        {
            keyHintTMP = existing.GetComponent<TMP_Text>();
            keyHintLegacy = existing.GetComponent<Text>();
            if (keyHintTMP != null || keyHintLegacy != null) return;
        }

        TMP_Text sampleTMP = null;
        Text sampleLegacy = null;
        foreach (Transform child in parent)
        {
            if (child.name == "KeyHint") continue;
            sampleTMP = child.GetComponent<TMP_Text>();
            if (sampleTMP != null) break;
            sampleLegacy = child.GetComponent<Text>();
            if (sampleLegacy != null) break;
        }

        GameObject go = new GameObject("KeyHint", typeof(RectTransform));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        Transform lastWord = parent.Find("Word_5");
        if (lastWord == null)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                if (parent.GetChild(i) != go.transform)
                {
                    lastWord = parent.GetChild(i);
                    break;
                }
            }
        }

        if (lastWord is RectTransform lastRt && parent.GetComponent<LayoutGroup>() == null)
        {
            rt.anchorMin = lastRt.anchorMin;
            rt.anchorMax = lastRt.anchorMax;
            rt.pivot = lastRt.pivot;
            rt.sizeDelta = new Vector2(lastRt.sizeDelta.x, Mathf.Max(50f, lastRt.sizeDelta.y));
            rt.anchoredPosition = lastRt.anchoredPosition + new Vector2(0f, -(lastRt.sizeDelta.y * 0.5f + 35f));
        }
        else
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(300f, 50f);
            rt.anchoredPosition = new Vector2(0f, -180f);
        }

        if (sampleTMP != null)
        {
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = sampleTMP.font;
            tmp.fontSharedMaterial = sampleTMP.fontSharedMaterial;
            tmp.fontSize = sampleTMP.fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.text = "найди ключ";
            tmp.color = new Color(1f, 0.85f, 0.3f, 1f);
            tmp.raycastTarget = false;
            keyHintTMP = tmp;
        }
        else if (sampleLegacy != null)
        {
            Text txt = go.AddComponent<Text>();
            txt.font = sampleLegacy.font;
            txt.fontSize = sampleLegacy.fontSize;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = "найди ключ";
            txt.color = new Color(1f, 0.85f, 0.3f, 1f);
            txt.raycastTarget = false;
            keyHintLegacy = txt;
        }
        else
        {
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 28;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.text = "найди ключ";
            tmp.color = new Color(1f, 0.85f, 0.3f, 1f);
            tmp.raycastTarget = false;
            keyHintTMP = tmp;
        }

        go.SetActive(false);
    }

    void ShowKeyHint(bool show)
    {
        if (keyHintTMP != null)
        {
            keyHintTMP.text = "найди ключ";
            keyHintTMP.gameObject.SetActive(show);
        }
        if (keyHintLegacy != null)
        {
            keyHintLegacy.text = "найди ключ";
            keyHintLegacy.gameObject.SetActive(show);
        }
    }
}