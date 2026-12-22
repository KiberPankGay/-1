using UnityEngine;
using DG.Tweening;

public class MouseCameraFollow : MonoBehaviour
{
    [Header("Ссылки")]
    public Camera mainCamera;
    public Transform cameraMask;               // CameraMask в сцене
    public SpriteMask maskComponent;           // SpriteMask на CameraMask
    public SpriteRenderer maskSpriteRenderer;  // Спрайт маски (для размеров)
    public RectTransform cameraFrame;          // Картинка камеры в Canvas
    public RectTransform lcdWindow;            // Окошко экрана внутри CameraFrame
    public SpriteRenderer wallRenderer;        // Объект Wall (фон стены)

    [Header("Обычный режим (квадратик за мышкой)")]
    public float maskZ = -2f;
    public float normalOrthoSize = 1.8f;
    public float wallPadding = 0.15f;
    public float maskStretchFactor = 1.06f;

    [Header("Перетаскивание экрана (ЛКМ или колесико)")]
    public bool allowDragPan = true;

    [Header("Режим Tab (список открыт)")]
    public float tabOrthoSize = 3.5f;
    public float tabFrameScale = 0.45f;
    public Vector2 tabFrameScreenOffset = Vector2.zero;
    public float animationDuration = 0.4f;

    public bool isListOpen { get; private set; }

    public Vector2 MaskWorldSize { get; private set; }
    public Vector3 MaskWorldCenter => cameraMask.position;

    private float initialCameraZ;
    private Vector3 normalCamPos;
    private Vector3 initialFrameScale;
    private Vector2 baseMaskSpriteSize = Vector2.one;
    private float overviewT = 0f;

    private Vector2 wallMin, wallMax;

    private bool wasDraggingLastFrame = false;
    private Vector3 lastMouseScreenPos;

    void Start()
    {
        initialCameraZ = mainCamera.transform.position.z;
        normalCamPos = mainCamera.transform.position;
        initialFrameScale = cameraFrame.localScale;
        isListOpen = false;
        overviewT = 0f;

        if (maskComponent == null)
            maskComponent = cameraMask.GetComponent<SpriteMask>();
        if (maskComponent != null)
            maskComponent.enabled = true;

        if (maskSpriteRenderer == null)
            maskSpriteRenderer = cameraMask.GetComponent<SpriteRenderer>();

        if (maskSpriteRenderer != null && maskSpriteRenderer.sprite != null)
            baseMaskSpriteSize = maskSpriteRenderer.sprite.bounds.size;
        else if (maskComponent != null && maskComponent.sprite != null)
            baseMaskSpriteSize = maskComponent.sprite.bounds.size;
        else
            baseMaskSpriteSize = Vector2.one;

        mainCamera.orthographicSize = normalOrthoSize;
        UpdateWallBounds();
    }

    void UpdateWallBounds()
    {
        if (wallRenderer != null && wallRenderer.sprite != null)
        {
            wallMin = wallRenderer.bounds.min;
            wallMax = wallRenderer.bounds.max;
        }
        else
        {
            wallMin = new Vector2(-5f, -3f);
            wallMax = new Vector2(5f, 3f);
        }
    }

    public void SetListOpen(bool open)
    {
        isListOpen = open;

        DOTween.Kill(this);
        DOTween.To(() => overviewT, x => overviewT = x, open ? 1f : 0f, animationDuration)
            .SetEase(Ease.InOutQuad)
            .SetId(this);
    }

    void Update()
    {
        // На паузе камера и маска не двигаются
        if (PauseMenu.IsGamePaused || Time.timeScale <= 0f)
            return;

        UpdateWallBounds();

        float currentOrtho = Mathf.Lerp(normalOrthoSize, tabOrthoSize, overviewT);
        mainCamera.orthographicSize = currentOrtho;

        Vector3 targetFrameScale = initialFrameScale * Mathf.Lerp(1f, tabFrameScale, overviewT);
        cameraFrame.localScale = targetFrameScale;

        // 1. Перетаскивание экрана (камеры) в обычном режиме ЛКМ или колесиком
        bool isHoldingDrag = allowDragPan && !isListOpen && overviewT < 0.01f &&
                             (Input.GetMouseButton(0) || Input.GetMouseButton(2));

        if (isHoldingDrag)
        {
            if (!wasDraggingLastFrame)
            {
                lastMouseScreenPos = Input.mousePosition;
            }

            Vector3 screenDelta = Input.mousePosition - lastMouseScreenPos;
            float worldPerPixel = (2f * currentOrtho) / Screen.height;

            normalCamPos += new Vector3(-screenDelta.x, -screenDelta.y, 0f) * worldPerPixel;
        }
        wasDraggingLastFrame = isHoldingDrag;
        lastMouseScreenPos = Input.mousePosition;

        // Ограничиваем положение обычной камеры пределами фона стены
        float halfCamH = currentOrtho;
        float halfCamW = currentOrtho * mainCamera.aspect;

        float minCamX = wallMin.x + halfCamW;
        float maxCamX = wallMax.x - halfCamW;
        if (minCamX > maxCamX)
            normalCamPos.x = (wallMin.x + wallMax.x) * 0.5f;
        else
            normalCamPos.x = Mathf.Clamp(normalCamPos.x, minCamX, maxCamX);

        float minCamY = wallMin.y + halfCamH;
        float maxCamY = wallMax.y - halfCamH;
        if (minCamY > maxCamY)
            normalCamPos.y = (wallMin.y + wallMax.y) * 0.5f;
        else
            normalCamPos.y = Mathf.Clamp(normalCamPos.y, minCamY, maxCamY);

        normalCamPos.z = initialCameraZ;

        // 2. Позиция камеры: в обычном режиме — normalCamPos, в Tab — центр стены
        Vector3 tabCamPos = new Vector3(
            (wallMin.x + wallMax.x) * 0.5f,
            (wallMin.y + wallMax.y) * 0.5f,
            initialCameraZ
        );

        mainCamera.transform.position = Vector3.Lerp(normalCamPos, tabCamPos, overviewT);

        // 3. Точный экранный прямоугольник окошка LcdWindow
        Vector3[] corners = new Vector3[4];
        lcdWindow.GetWorldCorners(corners);
        Vector2 screenMin = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
        Vector2 screenMax = RectTransformUtility.WorldToScreenPoint(null, corners[2]);

        float dist = Mathf.Abs(mainCamera.transform.position.z - maskZ);
        Vector3 worldMin = mainCamera.ScreenToWorldPoint(new Vector3(screenMin.x, screenMin.y, dist));
        Vector3 worldMax = mainCamera.ScreenToWorldPoint(new Vector3(screenMax.x, screenMax.y, dist));

        float lcdWorldW = Mathf.Abs(worldMax.x - worldMin.x) * maskStretchFactor;
        float lcdWorldH = Mathf.Abs(worldMax.y - worldMin.y) * maskStretchFactor;

        MaskWorldSize = new Vector2(lcdWorldW, lcdWorldH);
        cameraMask.localScale = new Vector3(
            lcdWorldW / baseMaskSpriteSize.x,
            lcdWorldH / baseMaskSpriteSize.y,
            1f
        );

        // 4. Позиция маски
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, dist)
        );

        float halfW = lcdWorldW * 0.5f;
        float halfH = lcdWorldH * 0.5f;

        float minMaskX = wallMin.x + halfW;
        float maxMaskX = wallMax.x - halfW;
        float clampedX = minMaskX > maxMaskX
            ? (wallMin.x + wallMax.x) * 0.5f
            : Mathf.Clamp(mouseWorld.x, minMaskX, maxMaskX);

        float minMaskY = wallMin.y + halfH;
        float maxMaskY = wallMax.y - halfH;
        float clampedY = minMaskY > maxMaskY
            ? (wallMin.y + wallMax.y) * 0.5f
            : Mathf.Clamp(mouseWorld.y, minMaskY, maxMaskY);

        Vector3 normalMaskPos = new Vector3(clampedX, clampedY, maskZ);
        Vector3 overviewMaskPos = new Vector3(
            mainCamera.transform.position.x,
            mainCamera.transform.position.y,
            maskZ
        );

        cameraMask.position = Vector3.Lerp(normalMaskPos, overviewMaskPos, overviewT);
    }

    void LateUpdate()
    {
        if (cameraMask == null || cameraFrame == null || lcdWindow == null || mainCamera == null)
            return;

        Vector3 maskScreenPos = mainCamera.WorldToScreenPoint(cameraMask.position);
        Vector3 offset = Vector3.Lerp(Vector3.zero, tabFrameScreenOffset * overviewT, overviewT);

        Vector3 delta = (maskScreenPos + offset) - lcdWindow.position;
        cameraFrame.position += delta;
    }
}