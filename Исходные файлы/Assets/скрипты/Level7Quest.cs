using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Level7Quest : MonoBehaviour
{
    public static Level7Quest Instance;
    public const string KeySavePref = "Game7KeyPicked";

    [Header("UI текст")]
    public TMP_Text tmpText;
    public Text legacyText;

    [Header("Тексты")]
    public string textBeforeKey = "Забери ключ, чтобы уйти";
    public string textAfterKey = "Иди обратно";

    [Header("Тайминги (сек)")]
    public float displayDuration = 5f;
    public float fadeDuration = 1f;

    [HideInInspector] public bool keyPicked = false;

    private Coroutine routine;

    void Awake()
    {
        Instance = this;
        // Восстанавливаем состояние ключа ДО Start, чтобы ExitTrigger и ключ видели актуальное значение
        keyPicked = PlayerPrefs.GetInt(KeySavePref, 0) == 1;
    }

    void Start()
    {
        if (keyPicked)
            ShowText(textAfterKey);
        else
            ShowText(textBeforeKey);
    }

    void OnDestroy()
    {
        if (routine != null)
            StopCoroutine(routine);

        if (Instance == this)
            Instance = null;
    }

    public void OnKeyPicked()
    {
        keyPicked = true;
        PlayerPrefs.SetInt(KeySavePref, 1);
        PlayerPrefs.Save();
        ShowText(textAfterKey);
    }

    public void ShowText(string value)
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        SetText(value);
        SetAlpha(1f);
        routine = StartCoroutine(ShowAndFadeRoutine());
    }

    private IEnumerator ShowAndFadeRoutine()
    {
        yield return new WaitForSecondsRealtime(displayDuration);

        if (this == null) yield break;

        float t = 0f;
        while (t < 1f && fadeDuration > 0f)
        {
            if (this == null) yield break;

            t += Time.unscaledDeltaTime / fadeDuration;
            SetAlpha(Mathf.Lerp(1f, 0f, Mathf.Clamp01(t)));
            yield return null;
        }

        if (this == null) yield break;

        SetAlpha(0f);
        SetText("");
        routine = null;
    }

    private void SetText(string value)
    {
        if (tmpText != null) tmpText.text = value;
        if (legacyText != null) legacyText.text = value;
    }

    private void SetAlpha(float alpha)
    {
        if (tmpText != null)
        {
            Color c = tmpText.color;
            c.a = alpha;
            tmpText.color = c;
        }

        if (legacyText != null)
        {
            Color c = legacyText.color;
            c.a = alpha;
            legacyText.color = c;
        }
    }
}