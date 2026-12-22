using UnityEngine;

public class KeySway : MonoBehaviour
{
    [Header("Покачивание ключа")]
    public float angle = 8f;        // амплитуда поворота в градусах
    public float speed = 2f;        // скорость покачивания
    public float bobAmount = 0.05f; // лёгкое покачивание вверх-вниз
    public float bobSpeed = 2.5f;

    private Quaternion startLocalRotation;
    private Vector3 startLocalPosition;

    void Awake()
    {
        startLocalRotation = transform.localRotation;
        startLocalPosition = transform.localPosition;
    }

    void OnEnable()
    {
        startLocalRotation = transform.localRotation;
        startLocalPosition = transform.localPosition;
    }

    void Update()
    {
        float z = Mathf.Sin(Time.time * speed) * angle;
        transform.localRotation = startLocalRotation * Quaternion.Euler(0f, 0f, z);

        Vector3 p = startLocalPosition;
        p.y += Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.localPosition = p;
    }
}