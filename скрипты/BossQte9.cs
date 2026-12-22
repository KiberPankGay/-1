using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BossQte9 : MonoBehaviour
{
    [Header("Настройки QTE")]
    public int requiredPresses = 10;
    public BossClock9 bossClock;

    [Header("UI элементы (создаются автоматически)")]
    public GameObject circleVisual;
    public Text progressText;
    public Image progressFill;

    private int currentPresses = 0;
    private bool qteActive = false;
    private GameObject uiRoot;
    private Canvas qteCanvas;

    void Awake()
    {
        BuildQteUI();
        HideQte();

        if (bossClock == null)
            bossClock = FindAnyObjectByType<BossClock9>();
    }

    void BuildQteUI()
    {
        GameObject canvasObj = new GameObject("QteCanvas9");
        canvasObj.transform.SetParent(transform, false);
        uiRoot = canvasObj;

        qteCanvas = canvasObj.AddComponent<Canvas>();
        qteCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        qteCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject centerObj = new GameObject("QteCenter9");
        centerObj.transform.SetParent(canvasObj.transform, false);

        RectTransform centerRect = centerObj.AddComponent<RectTransform>();
        centerRect.anchorMin = new Vector2(0.5f, 0.5f);
        centerRect.anchorMax = new Vector2(0.5f, 0.5f);
        centerRect.pivot = new Vector2(0.5f, 0.5f);
        centerRect.anchoredPosition = Vector2.zero;
        centerRect.sizeDelta = new Vector2(220f, 220f);

        circleVisual = centerObj;

        Sprite circleSprite = CreateCircleSprite(128);

        GameObject bgObj = new GameObject("QteCircleBg9");
        bgObj.transform.SetParent(centerObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = circleSprite;
        bgImage.color = new Color(0f, 0f, 0f, 0.65f);
        bgImage.raycastTarget = false;

        GameObject fillObj = new GameObject("QteProgressFill9");
        fillObj.transform.SetParent(centerObj.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(10f, 10f);
        fillRect.offsetMax = new Vector2(-10f, -10f);

        progressFill = fillObj.AddComponent<Image>();
        progressFill.sprite = circleSprite;
        progressFill.color = new Color(1f, 0.85f, 0.1f, 0.85f);
        progressFill.type = Image.Type.Filled;
        progressFill.fillMethod = Image.FillMethod.Radial360;
        progressFill.fillOrigin = (int)Image.Origin360.Top;
        progressFill.fillClockwise = true;
        progressFill.fillAmount = 0f;
        progressFill.raycastTarget = false;

        Font font = GetBuiltinFont();

        GameObject eObj = new GameObject("QteLetterE9");
        eObj.transform.SetParent(centerObj.transform, false);
        RectTransform eRect = eObj.AddComponent<RectTransform>();
        eRect.anchorMin = Vector2.zero;
        eRect.anchorMax = Vector2.one;
        eRect.offsetMin = Vector2.zero;
        eRect.offsetMax = Vector2.zero;

        Text eText = eObj.AddComponent<Text>();
        eText.font = font;
        eText.text = "E";
        eText.fontSize = 96;
        eText.fontStyle = FontStyle.Bold;
        eText.alignment = TextAnchor.MiddleCenter;
        eText.color = Color.white;
        eText.raycastTarget = false;

        GameObject countObj = new GameObject("QteCountText9");
        countObj.transform.SetParent(centerObj.transform, false);
        RectTransform countRect = countObj.AddComponent<RectTransform>();
        countRect.anchorMin = new Vector2(0.5f, 0f);
        countRect.anchorMax = new Vector2(0.5f, 0f);
        countRect.pivot = new Vector2(0.5f, 1f);
        countRect.anchoredPosition = new Vector2(0f, -20f);
        countRect.sizeDelta = new Vector2(300f, 50f);

        progressText = countObj.AddComponent<Text>();
        progressText.font = font;
        progressText.fontSize = 32;
        progressText.fontStyle = FontStyle.Bold;
        progressText.alignment = TextAnchor.MiddleCenter;
        progressText.color = Color.white;
        progressText.raycastTarget = false;

        GameObject hintObj = new GameObject("QteHintText9");
        hintObj.transform.SetParent(centerObj.transform, false);
        RectTransform hintRect = hintObj.AddComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 0f);
        hintRect.anchorMax = new Vector2(0.5f, 0f);
        hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.anchoredPosition = new Vector2(0f, -65f);
        hintRect.sizeDelta = new Vector2(400f, 40f);

        Text hintText = hintObj.AddComponent<Text>();
        hintText.font = font;
        hintText.text = "Быстро нажимайте E!";
        hintText.fontSize = 24;
        hintText.alignment = TextAnchor.MiddleCenter;
        hintText.color = new Color(1f, 1f, 1f, 0.9f);
        hintText.raycastTarget = false;
    }

    Sprite CreateCircleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float radius = size * 0.5f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01(radius - dist);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    Font GetBuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    public void StartQte(BossClock9 boss)
    {
        if (boss != null) bossClock = boss;
        else if (bossClock == null) bossClock = FindAnyObjectByType<BossClock9>();

        // 1. Удаляем все снаряды босса со сцены
        BossProjectile9.DestroyAllActive();

        // 2. Блокируем игрока
        Player9Controller player = FindAnyObjectByType<Player9Controller>();
        if (player != null) player.SetCutsceneLock(true);

        currentPresses = 0;
        qteActive = true;

        if (uiRoot != null) uiRoot.SetActive(true);
        UpdateUI();
    }

    public void HideQte()
    {
        qteActive = false;
        if (uiRoot != null) uiRoot.SetActive(false);
    }

    void Update()
    {
        if (!qteActive) return;

        if (IsEPressed())
        {
            currentPresses++;
            UpdateUI();

            if (currentPresses >= requiredPresses)
            {
                qteActive = false;
                HideQte();

                if (bossClock == null)
                    bossClock = FindAnyObjectByType<BossClock9>();

                if (bossClock != null)
                    bossClock.OnQteCompleted();
            }
        }
    }

    bool IsEPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.eKey.wasPressedThisFrame;
#endif
        return Input.GetKeyDown(KeyCode.E);
    }

    void UpdateUI()
    {
        if (progressText != null)
            progressText.text = currentPresses + " / " + requiredPresses;

        if (progressFill != null)
            progressFill.fillAmount = Mathf.Clamp01((float)currentPresses / requiredPresses);
    }
}