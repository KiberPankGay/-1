using UnityEngine;

public class RhythmNote : MonoBehaviour
{
    public float speed = 5f;
    public int direction; // 0 = Up, 1 = Down, 2 = Left, 3 = Right
    public bool isPlayerNote = true;

    public bool isHit = false;
    public bool isMissed = false;

    void Update()
    {
        // ВАЖНО: Space.World заставляет стрелку лететь строго вверх, 
        // даже если на картинке она нарисована смотрящей влево или вправо.
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);

        // Если стрелка улетела за верхнюю границу экрана и не была нажата
        if (transform.position.y > 10f && !isHit && !isMissed)
        {
            if (isPlayerNote)
            {
                Debug.Log("<color=red>MISS! (Стрелка улетела)</color>");
            }
            Destroy(gameObject);
        }
    }
}