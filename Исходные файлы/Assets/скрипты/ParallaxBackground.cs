using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("Параллакс")]
    public Transform cameraTransform;
    public float parallax = 0.6f;
    public float tileWidth = 20f;
    public bool loop = true;

    [Header("Движение во время портала (в обратную сторону)")]
    public float portalScrollSpeed = 5f;

    private float startX;
    private float extraScrollX = 0f;

    void Start()
    {
        startX = transform.position.x;
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        // Во время портала сдвигаем виртуальную камеру назад, чтобы фон поехал в другую сторону
        if (Portal.IsPortalActive)
            extraScrollX -= portalScrollSpeed * Time.deltaTime;

        float virtualCamX = cameraTransform.position.x + extraScrollX;
        float x = startX + virtualCamX * parallax;

        if (loop)
        {
            float rel = virtualCamX - x;
            x += Mathf.Floor(rel / tileWidth) * tileWidth;
        }

        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}