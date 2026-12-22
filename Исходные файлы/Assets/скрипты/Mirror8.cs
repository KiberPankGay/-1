using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Mirror8 : MonoBehaviour
{
    [Header("Настройки зеркала 8")]
    public Dir8 outputDir8 = Dir8.Right8;

    [Header("Триггер вокруг зеркала 8")]
    public float triggerRadius8 = 0.9f;
    public KeyCode rotateKey8 = KeyCode.E;

    public Vector2 GetOutputVector8()
    {
        return outputDir8.ToVector8();
    }

    private void Awake()
    {
        CreateTrigger8();
    }

    private void CreateTrigger8()
    {
        MirrorTrigger8 existing8 = GetComponentInChildren<MirrorTrigger8>();
        if (existing8 != null)
        {
            existing8.triggerRadius8 = triggerRadius8;
            existing8.rotateKey8 = rotateKey8;
            existing8.ApplySettings8();
            return;
        }

        GameObject triggerObj8 = new GameObject("Триггер8");
        if (triggerObj8 == null) return;

        triggerObj8.transform.SetParent(transform, false);
        triggerObj8.transform.localPosition = Vector3.zero;

        CircleCollider2D circle8 = triggerObj8.AddComponent<CircleCollider2D>();
        if (circle8 != null)
        {
            circle8.isTrigger = true;
            circle8.radius = triggerRadius8;
        }

        MirrorTrigger8 mt8 = triggerObj8.AddComponent<MirrorTrigger8>();
        if (mt8 != null)
        {
            mt8.mirror8 = this;
            mt8.triggerRadius8 = triggerRadius8;
            mt8.rotateKey8 = rotateKey8;
            mt8.ApplySettings8();
        }
    }

    public void NextDirection8()
    {
        if (this == null || !gameObject.activeInHierarchy) return;

        int next8 = ((int)outputDir8 + 1) % 4;
        outputDir8 = (Dir8)next8;
    }

    private void OnValidate()
    {
        MirrorTrigger8 existing8 = GetComponentInChildren<MirrorTrigger8>();
        if (existing8 != null)
        {
            existing8.triggerRadius8 = triggerRadius8;
            existing8.rotateKey8 = rotateKey8;
            existing8.ApplySettings8();
        }
    }
}