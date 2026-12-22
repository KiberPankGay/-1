using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Barrel : MonoBehaviour
{
    [Header("Движение")]
    public float rollSpeed = 4f;
    public int direction = -1;          // -1 = влево (на игрока), +1 = вправо

    [Header("Отскок без затухания")]
    [Range(0f, 1f)]
    public float bounceFactor = 1f;
    public float minBounceVelocity = 2f;

    [Header("Визуал")]
    public Transform visual;
    public float rotationVisualSpeed = 360f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 2f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void FixedUpdate()
    {
        // Всегда едет по своей траектории с постоянной горизонтальной скоростью
        rb.linearVelocity = new Vector2(direction * rollSpeed, rb.linearVelocity.y);
    }

    void Update()
    {
        if (visual != null)
            visual.Rotate(0f, 0f, -direction * rotationVisualSpeed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        int groundLayerIndex = LayerMask.NameToLayer("Ground");

        bool isWall = col.gameObject.CompareTag("Wall");
        bool isGround = col.gameObject.CompareTag("Ground") ||
                        (groundLayerIndex != -1 && col.gameObject.layer == groundLayerIndex);

        // Игнорируем игрока и всё остальное — бочка не отскакивает от персонажа
        if (!isWall && !isGround) return;

        foreach (ContactPoint2D contact in col.contacts)
        {
            Vector2 n = contact.normal;

            // Отскок от пола (подпрыгивание вверх)
            if (isGround && n.y > 0.7f)
            {
                float vy = rb.linearVelocity.y;
                if (vy < 0f)
                {
                    float impact = Mathf.Abs(vy);
                    float newVy = Mathf.Max(impact * bounceFactor, minBounceVelocity);
                    rb.linearVelocity = new Vector2(direction * rollSpeed, newVy);
                }
                return;
            }

            // Отскок от вертикальной стены (разворот по горизонтали)
            if (isWall && Mathf.Abs(n.x) > 0.7f)
            {
                direction = (int)Mathf.Sign(n.x);
                rb.linearVelocity = new Vector2(direction * rollSpeed, rb.linearVelocity.y);
                return;
            }
        }
    }
}