using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFitScreen : MonoBehaviour
{
    // Ширина игрового мира, которую мы хотим видеть всегда. 
    // Подберите это значение (например, 10, 15 или 20), чтобы фон смотрелся красиво.
    public float targetWidth = 16f;

    private float lastAspect;

    void Start()
    {
        AdjustCamera();
    }

    void Update()
    {
        // Проверяем, не изменилось ли соотношение сторон (например, при повороте телефона)
        float currentAspect = (float)Screen.width / Screen.height;
        if (currentAspect != lastAspect)
        {
            AdjustCamera();
        }
    }

    void AdjustCamera()
    {
        Camera cam = GetComponent<Camera>();
        lastAspect = (float)Screen.width / Screen.height;

        // Если экран шире, чем 16:9, мы "отъезжаем" камерой назад,
        // чтобы по бокам не было пустоты.
        if (lastAspect > 16f / 9f)
        {
            cam.orthographicSize = targetWidth / (2f * lastAspect);
        }
        else
        {
            // Для более узких экранов оставляем стандартный размер,
            // чтобы не обрезать контент сверху и снизу.
            cam.orthographicSize = targetWidth / (2f * (16f / 9f));
        }
    }
}