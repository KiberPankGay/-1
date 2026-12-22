using UnityEngine;

public class Camera5Follow : MonoBehaviour
{
    public Transform target;
    public float smooth = 0.15f;
    public Vector3 offset = new Vector3(3f, 1f, -10f);

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth);
    }
}