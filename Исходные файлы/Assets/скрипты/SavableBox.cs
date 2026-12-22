using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public class SavableBox : MonoBehaviour // <--- Вот эта приписка : MonoBehaviour и есть решение проблемы
{
    [Tooltip("Уникальный ID коробки. Если пусто, возьмется имя объекта.")]
    public string boxID;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (!GameSession.returningFromSettings) return;

        string id = string.IsNullOrEmpty(boxID) ? gameObject.name : boxID;
        string key = SceneManager.GetActiveScene().name + "_" + id;

        if (GameSession.savedBoxPositions.TryGetValue(key, out Vector3 savedPos))
        {
            transform.position = savedPos;
            if (rb != null)
            {
                rb.position = savedPos;
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
                Invoke(nameof(EnablePhysics), 0.1f);
            }
        }
    }

    private void EnablePhysics()
    {
        if (rb != null) rb.simulated = true;
    }

    public void SavePosition()
    {
        string id = string.IsNullOrEmpty(boxID) ? gameObject.name : boxID;
        string key = SceneManager.GetActiveScene().name + "_" + id;
        GameSession.savedBoxPositions[key] = transform.position;
    }
}