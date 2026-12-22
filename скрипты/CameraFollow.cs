using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Сюда перетащите игрока
    public SpriteRenderer backgroundSprite; // Сюда перетащите объект фона (у которого есть Sprite Renderer)
    public float smoothSpeed = 5f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null || backgroundSprite == null) return;

        // 1. Получаем границы спрайта фона
        Bounds bounds = backgroundSprite.bounds;

        // 2. Считаем, сколько видит камера в текущий момент (учитывая сплющивание экрана)
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        // 3. Вычисляем максимальные и минимальные координаты для камеры
        float minX = bounds.min.x + camWidth;
        float maxX = bounds.max.x - camWidth;
        float minY = bounds.min.y + camHeight;
        float maxY = bounds.max.y - camHeight;

        // Защита: если фон слишком маленький, камера зафиксируется по центру
        if (minX > maxX) { minX = bounds.center.x; maxX = bounds.center.x; }
        if (minY > maxY) { minY = bounds.center.y; maxY = bounds.center.y; }

        // 4. Куда хочет поехать камера
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);

        // 5. Ограничиваем позицию камеры краями фона
        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        // 6. Плавно двигаем камеру
        Vector3 clampedPosition = new Vector3(clampedX, clampedY, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, clampedPosition, smoothSpeed * Time.deltaTime);
    }
}