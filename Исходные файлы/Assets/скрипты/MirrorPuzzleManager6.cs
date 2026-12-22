using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MirrorPuzzleManager6 : MonoBehaviour
{
    [Header("Все 12 кнопок (отличие1..6 и отличие1 (1)..отличие6 (1))")]
    public Button[] allDifferenceButtons6;

    [Header("Автопоиск кнопок 'отличие' в сцене, если массив пустой")]
    public bool autoFindButtons6 = true;

    [Header("Объекты сцены")]
    public GameObject keyObject6;        // ключ
    public Button checkButton6;          // кнопка "здать задание" (ПРОВЕРИТЬ)
    public GameObject foundTextObject6;  // объект "найдено"
    public GameObject timerTextObject6;  // объект "таймер"

    [Header("Настройки 6")]
    public float startTime6 = 60f;
    public bool useTimer6 = true;
    public bool hideKeyAtStart6 = true;
    public bool hideDifferenceSprites6 = true;

    [Header("Красная подсветка 6")]
    public bool showRedGlow6 = true;
    public Color outlineColor6 = new Color(1f, 0.15f, 0.15f, 1f);
    public Color fillColor6 = new Color(1f, 0.15f, 0.15f, 0.25f);
    public float outlineThickness6 = 6f;

    private Dictionary<string, List<Button>> pairs6 = new Dictionary<string, List<Button>>();
    private HashSet<string> foundKeys6 = new HashSet<string>();
    private int totalDifferences6 = 0;
    private int foundCount6 = 0;
    private float timeLeft6 = 0f;
    private bool timerRunning6 = false;
    private bool puzzleSolved6 = false;

    private TMP_Text foundTMP6;
    private Text foundLegacy6;
    private TMP_Text timerTMP6;
    private Text timerLegacy6;

    void Start()
    {
        if (this == null) return;

        // Находим текстовые компоненты заранее
        if (foundTextObject6 != null)
        {
            foundTMP6 = foundTextObject6.GetComponent<TMP_Text>();
            foundLegacy6 = foundTextObject6.GetComponent<Text>();
        }
        if (timerTextObject6 != null)
        {
            timerTMP6 = timerTextObject6.GetComponent<TMP_Text>();
            timerLegacy6 = timerTextObject6.GetComponent<Text>();
        }

        if (hideKeyAtStart6 && keyObject6 != null)
            keyObject6.SetActive(false);

        BuildPairs6();
        totalDifferences6 = pairs6.Count;
        foundCount6 = 0;
        foundKeys6.Clear();
        puzzleSolved6 = false;

        foreach (var pair in pairs6)
        {
            string key6 = pair.Key;
            foreach (Button btn6 in pair.Value)
            {
                if (btn6 == null) continue;

                SetupButton6(btn6);

                try
                {
                    btn6.onClick.RemoveAllListeners();
                    btn6.onClick.AddListener(() => OnDifferenceClicked6(key6));
                }
                catch (MissingReferenceException) { }
            }
        }

        if (checkButton6 != null)
        {
            try
            {
                checkButton6.interactable = true;
                checkButton6.onClick.RemoveAllListeners();
                checkButton6.onClick.AddListener(OnCheckButtonClicked6);
            }
            catch (MissingReferenceException) { }
        }

        timeLeft6 = startTime6;
        timerRunning6 = useTimer6;

        UpdateFoundText6();
        UpdateTimerText6();
    }

    void OnDestroy()
    {
        try
        {
            if (checkButton6 != null)
                checkButton6.onClick.RemoveAllListeners();

            foreach (var pair in pairs6)
            {
                if (pair.Value == null) continue;
                foreach (Button btn6 in pair.Value)
                {
                    if (btn6 != null)
                        btn6.onClick.RemoveAllListeners();
                }
            }
        }
        catch (MissingReferenceException) { }
    }

    void BuildPairs6()
    {
        pairs6.Clear();

        List<Button> list6 = new List<Button>();

        if (allDifferenceButtons6 != null && allDifferenceButtons6.Length > 0)
        {
            foreach (Button b6 in allDifferenceButtons6)
            {
                if (b6 != null) list6.Add(b6);
            }
        }

        if (list6.Count == 0 && autoFindButtons6)
        {
            try
            {
                Button[] found6 = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (Button b6 in found6)
                {
                    if (b6 != null && b6.name.StartsWith("отличие"))
                        list6.Add(b6);
                }
            }
            catch (MissingReferenceException) { }
        }

        foreach (Button b6 in list6)
        {
            if (b6 == null) continue;

            string baseName6 = b6.name.Replace(" (1)", "").Trim();

            if (!pairs6.ContainsKey(baseName6))
                pairs6[baseName6] = new List<Button>();

            pairs6[baseName6].Add(b6);
        }
    }

    void SetupButton6(Button btn6)
    {
        if (this == null || btn6 == null) return;

        try
        {
            btn6.gameObject.SetActive(true);
            btn6.transition = Selectable.Transition.None;
            btn6.interactable = true;

            Image img6 = btn6.GetComponent<Image>();
            if (img6 != null)
            {
                img6.raycastTarget = true;
                if (hideDifferenceSprites6)
                {
                    Color c6 = img6.color;
                    c6.a = 0f;
                    img6.color = c6;
                }
            }
        }
        catch (MissingReferenceException) { }
    }

    void DisableButtonSafe6(Button btn6)
    {
        if (btn6 == null) return;

        try
        {
            btn6.transition = Selectable.Transition.None;
            btn6.targetGraphic = null; // чтобы Unity не трогал Image при отключении
            btn6.interactable = false;
        }
        catch (MissingReferenceException) { }
    }

    void Update()
    {
        if (this == null || !timerRunning6) return;

        timeLeft6 -= Time.deltaTime;
        if (timeLeft6 < 0f) timeLeft6 = 0f;

        UpdateTimerText6();

        if (timeLeft6 <= 0f)
        {
            timerRunning6 = false;
            Debug.Log("MirrorPuzzleManager6: Время вышло!");
        }
    }

    void OnDifferenceClicked6(string baseName6)
    {
        if (this == null || puzzleSolved6) return;
        if (useTimer6 && !timerRunning6) return;
        if (string.IsNullOrEmpty(baseName6)) return;
        if (foundKeys6.Contains(baseName6)) return;

        foundKeys6.Add(baseName6);
        foundCount6++;

        if (pairs6.TryGetValue(baseName6, out List<Button> group6) && group6 != null)
        {
            foreach (Button btn6 in group6)
            {
                if (btn6 == null) continue;

                DisableButtonSafe6(btn6);

                if (showRedGlow6)
                {
                    RectTransform rt6 = btn6.GetComponent<RectTransform>();
                    if (rt6 != null)
                        CreateRedHighlight6(rt6);
                }
            }
        }

        UpdateFoundText6();
        Debug.Log($"MirrorPuzzleManager6: найдено {foundCount6}/{totalDifferences6}. Нажмите ПРОВЕРИТЬ.");
    }

    void OnCheckButtonClicked6()
    {
        if (this == null || puzzleSolved6) return;

        if (useTimer6 && !timerRunning6)
        {
            Debug.Log("MirrorPuzzleManager6: Время вышло, проверить нельзя.");
            return;
        }

        if (foundCount6 >= totalDifferences6 && totalDifferences6 > 0)
        {
            OpenKey6();
        }
        else
        {
            Debug.Log($"MirrorPuzzleManager6: найдено {foundCount6}/{totalDifferences6} — найдите все отличия!");
        }
    }

    void OpenKey6()
    {
        if (this == null || puzzleSolved6) return;
        puzzleSolved6 = true;
        timerRunning6 = false;

        DisableButtonSafe6(checkButton6);

        if (keyObject6 != null)
            keyObject6.SetActive(true);

        Debug.Log("MirrorPuzzleManager6: ПРОВЕРКА ПРОЙДЕНА — КЛЮЧ ПОЯВИЛСЯ!");
    }

    void CreateRedHighlight6(RectTransform parentRt6)
    {
        if (this == null || parentRt6 == null) return;

        try
        {
            if (parentRt6.Find("RedHighlight6") != null) return;

            GameObject root6 = new GameObject("RedHighlight6", typeof(RectTransform), typeof(Image));
            RectTransform rootRt6 = root6.GetComponent<RectTransform>();
            rootRt6.SetParent(parentRt6, false);
            rootRt6.anchorMin = Vector2.zero;
            rootRt6.anchorMax = Vector2.one;
            rootRt6.offsetMin = Vector2.zero;
            rootRt6.offsetMax = Vector2.zero;

            Image fill6 = root6.GetComponent<Image>();
            if (fill6 != null)
            {
                fill6.color = fillColor6;
                fill6.raycastTarget = false;
            }

            float t6 = Mathf.Max(1f, outlineThickness6);

            CreateStrip6(rootRt6, "Top6", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, t6));
            CreateStrip6(rootRt6, "Bottom6", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, t6));
            CreateStrip6(rootRt6, "Left6", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(t6, 0f));
            CreateStrip6(rootRt6, "Right6", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(t6, 0f));
        }
        catch (MissingReferenceException) { }
    }

    void CreateStrip6(RectTransform parentRt6, string name6,
        Vector2 anchorMin6, Vector2 anchorMax6, Vector2 pivot6, Vector2 sizeDelta6)
    {
        if (parentRt6 == null) return;

        try
        {
            GameObject stripObj6 = new GameObject(name6, typeof(RectTransform), typeof(Image));
            RectTransform stripRt6 = stripObj6.GetComponent<RectTransform>();
            stripRt6.SetParent(parentRt6, false);
            stripRt6.anchorMin = anchorMin6;
            stripRt6.anchorMax = anchorMax6;
            stripRt6.pivot = pivot6;
            stripRt6.sizeDelta = sizeDelta6;
            stripRt6.anchoredPosition = Vector2.zero;

            Image stripImg6 = stripObj6.GetComponent<Image>();
            if (stripImg6 != null)
            {
                stripImg6.color = outlineColor6;
                stripImg6.raycastTarget = false;
            }
        }
        catch (MissingReferenceException) { }
    }

    void UpdateFoundText6()
    {
        if (this == null) return;

        string text6 = $"{foundCount6}/{totalDifferences6}";

        try
        {
            if (foundTMP6 != null) foundTMP6.text = text6;
            else if (foundLegacy6 != null) foundLegacy6.text = text6;
        }
        catch (MissingReferenceException) { }
    }

    void UpdateTimerText6()
    {
        if (this == null) return;

        string text6 = Mathf.CeilToInt(timeLeft6).ToString();

        try
        {
            if (timerTMP6 != null) timerTMP6.text = text6;
            else if (timerLegacy6 != null) timerLegacy6.text = text6;
        }
        catch (MissingReferenceException) { }
    }
}