using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 5f;

    // Границы, за которые камера не должна выезжать (настройте под свою карту)
    public float minX = -3.5f;
    public float maxX = 3.5f;
    public float minY = -1.7f;
    public float maxY = 1.7f;

    // Метод для мгновенного перемещения (при телепортации)
    public void SnapToPlayer()
    {
        if (player == null) return;

        Vector3 targetPosition = new Vector3(player.position.x, player.position.y, transform.position.z);
        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

        transform.position = targetPosition;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Берем позицию игрока
        Vector3 targetPosition = new Vector3(player.position.x, player.position.y, transform.position.z);

        // Ограничиваем камеру границами карты
        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

        // Плавно двигаем камеру
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}