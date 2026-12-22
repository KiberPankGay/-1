using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Portal : MonoBehaviour
{
    public static bool IsPortalActive = false;

    [Header("Настройки QTE")]
    public int requiredPresses = 10;
    public float approachSpeed = 20f;
    public float approachScaleMultiplier = 2.2f;
    public float maxApproachFactor = 0.9f;
    public float suckDuration = 0.55f;

    [Header("Затухание и вращение")]
    public float decayDelay = 0.35f;
    public float decaySpeed = 0.25f;
    public float rotationSpeed = 140f;

    [Header("Вспышка кнопки E")]
    public float buttonFlashSpeed = 3f;

    [Header("Звук портала")]
    public AudioClip suckSound;
    [Range(0f, 1f)]
    public float suckSoundVolume = 1f;

    private AudioSource audioSource;
    private bool sequenceActive = false;
    private bool isSucking = false;

    private float currentFill = 0f;
    private float idleTimer = 0f;
    private float buttonFlash = 0f;

    private Transform player;
    private Rigidbody2D playerRb;
    private Player5Controller playerController;
    private Vector3 baseScale;
    private Vector3 basePosition;

    private Canvas canvas;
    private Image fillRing;
    private Image eButtonImage;
    private RectTransform eButtonRect;

    void Awake()
    {
        IsPortalActive = false;

        baseScale = transform.localScale;
        basePosition = transform.position;

        Rigidbody2D portalRb = GetComponent<Rigidbody2D>();
        if (portalRb != null)
        {
            portalRb.bodyType = RigidbodyType2D.Kinematic;
            portalRb.gravityScale = 0f;
            portalRb.linearVelocity = Vector2.zero;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        ApplySfxVolume();

        CreateUI();
        if (canvas != null) canvas.gameObject.SetActive(false);
    }

    public void ApplySfxVolume()
    {
        if (audioSource != null)
        {
            float sfxMultiplier = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
            audioSource.volume = Mathf.Clamp01(suckSoundVolume * sfxMultiplier);
        }
    }

    void OnDestroy()
    {
        IsPortalActive = false;
    }

    public void StartPortalSequence(Transform playerTransform)
    {
        if (sequenceActive) return;
        sequenceActive = true;
        IsPortalActive = true;

        player = playerTransform;
        playerRb = player.GetComponent<Rigidbody2D>();
        playerController = player.GetComponent<Player5Controller>();

        if (playerController != null)
        {
            playerController.SetAutoRun(false);
            playerController.SetControlsEnabled(false);
            playerController.invulnerableMode = true;
        }

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        currentFill = 0f;
        idleTimer = decayDelay;
        buttonFlash = 1f;

        if (canvas != null)
        {
            canvas.gameObject.SetActive(true);
            fillRing.fillAmount = 0f;
        }
    }

    void Update()
    {
        if (!sequenceActive || isSucking || player == null) return;

        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.E))
        {
            currentFill += 1f / requiredPresses;
            currentFill = Mathf.Clamp01(currentFill);
            idleTimer = 0f;
            buttonFlash = 1f;
        }
        else
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= decayDelay && currentFill > 0f)
            {
                currentFill -= decaySpeed * Time.deltaTime;
                currentFill = Mathf.Max(0f, currentFill);
            }
        }

        if (fillRing != null)
            fillRing.fillAmount = currentFill;

        float approachT = Mathf.Lerp(0f, maxApproachFactor, currentFill);
        Vector3 playerTarget = new Vector3(
            player.position.x,
            player.position.y + 0.3f,
            basePosition.z
        );
        Vector3 targetPos = Vector3.Lerp(basePosition, playerTarget, approachT);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            approachSpeed * Time.deltaTime
        );

        transform.localScale = Vector3.Lerp(
            baseScale,
            baseScale * approachScaleMultiplier,
            currentFill
        );

        if (buttonFlash > 0f)
            buttonFlash -= Time.deltaTime * buttonFlashSpeed;

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
        float brightness = Mathf.Clamp01(0.65f + 0.2f * pulse + 0.5f * buttonFlash);

        if (eButtonImage != null)
            eButtonImage.color = new Color(brightness, brightness, brightness, 1f);

        if (eButtonRect != null)
            eButtonRect.localScale = Vector3.one * (1f + 0.18f * Mathf.Max(0f, buttonFlash) + 0.04f * pulse);

        if (playerRb != null)
            playerRb.linearVelocity = new Vector2(0f, playerRb.linearVelocity.y);

        if (currentFill >= 0.999f)
            StartCoroutine(SuckInRoutine());
    }

    IEnumerator SuckInRoutine()
    {
        isSucking = true;
        if (canvas != null) canvas.gameObject.SetActive(false);

        if (suckSound != null && audioSource != null)
        {
            float sfxMultiplier = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
            audioSource.PlayOneShot(suckSound, Mathf.Clamp01(suckSoundVolume * sfxMultiplier));
        }

        Vector3 startPlayerPos = player.position;
        Vector3 startPlayerScale = player.localScale;
        Vector3 portalCenter = transform.position;
        float timer = 0f;

        while (timer < suckDuration)
        {
            timer += Time.deltaTime;
            float p = Mathf.Clamp01(timer / suckDuration);
            float s = p * p * (3f - 2f * p);

            if (playerRb != null)
                playerRb.linearVelocity = Vector2.zero;

            player.position = Vector3.Lerp(startPlayerPos, portalCenter, s);
            player.localScale = Vector3.Lerp(startPlayerScale, Vector3.zero, s);

            transform.Rotate(0f, 0f, 900f * Time.deltaTime);
            transform.localScale = baseScale * (approachScaleMultiplier + 0.8f * s);

            yield return null;
        }

        IsPortalActive = false;

        if (Game5Manager.Instance != null)
            Game5Manager.Instance.GoToPreviousLocation();
    }

    // ================== UI ==================

    void CreateUI()
    {
        Sprite ringSprite = CreateRingSprite(256, 0.84f, 0.15f);
        Sprite eButtonSprite = CreateEButtonSprite(128);

        GameObject canvasObj = new GameObject("PortalQTE_Canvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // ВАЖНО: ниже основного Canvas (0), чтобы пауза перекрывала кнопку E и кольцо
        canvas.sortingOrder = -10;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject bgObj = new GameObject("BgRing");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = ringSprite;
        bgImage.color = new Color(0.25f, 0.25f, 0.25f, 0.85f);
        bgImage.rectTransform.sizeDelta = new Vector2(190, 190);
        bgImage.rectTransform.anchoredPosition = new Vector2(0, 50);

        GameObject fillObj = new GameObject("FillRing");
        fillObj.transform.SetParent(canvasObj.transform, false);
        fillRing = fillObj.AddComponent<Image>();
        fillRing.sprite = ringSprite;
        fillRing.color = Color.white;
        fillRing.rectTransform.sizeDelta = new Vector2(190, 190);
        fillRing.rectTransform.anchoredPosition = new Vector2(0, 50);
        fillRing.type = Image.Type.Filled;
        fillRing.fillMethod = Image.FillMethod.Radial360;
        fillRing.fillOrigin = (int)Image.Origin360.Top;
        fillRing.fillClockwise = true;
        fillRing.fillAmount = 0f;

        GameObject eObj = new GameObject("E_Button");
        eObj.transform.SetParent(canvasObj.transform, false);
        eButtonImage = eObj.AddComponent<Image>();
        eButtonImage.sprite = eButtonSprite;
        eButtonImage.color = Color.white;
        eButtonRect = eButtonImage.rectTransform;
        eButtonRect.sizeDelta = new Vector2(95, 95);
        eButtonRect.anchoredPosition = new Vector2(0, 50);
    }

    Sprite CreateRingSprite(int size, float radius, float thickness)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x / (float)(size - 1)) * 2f - 1f;
                float ny = (y / (float)(size - 1)) * 2f - 1f;
                float dist = Mathf.Sqrt(nx * nx + ny * ny);
                float diff = Mathf.Abs(dist - radius);
                float a = Mathf.Clamp01((thickness - diff) / 0.025f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    Sprite CreateEButtonSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x / (float)(size - 1)) * 2f - 1f;
                float ny = (y / (float)(size - 1)) * 2f - 1f;
                float dist = Mathf.Sqrt(nx * nx + ny * ny);

                bool inCircle = dist <= 0.88f;
                Color col = inCircle ? Color.white : new Color(1f, 1f, 1f, 0f);

                bool spine = (nx >= -0.32f && nx <= -0.12f) && (ny >= -0.45f && ny <= 0.45f);
                bool topBar = (nx >= -0.32f && nx <= 0.36f) && (ny >= 0.26f && ny <= 0.45f);
                bool midBar = (nx >= -0.32f && nx <= 0.22f) && (ny >= -0.09f && ny <= 0.09f);
                bool botBar = (nx >= -0.32f && nx <= 0.36f) && (ny >= -0.45f && ny <= -0.26f);

                if (inCircle && (spine || topBar || midBar || botBar))
                    col = new Color(0.08f, 0.08f, 0.08f, 1f);

                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}