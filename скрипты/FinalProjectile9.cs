using UnityEngine;

public class FinalProjectile9 : MonoBehaviour
{
    [Header("Полёт к боссу")]
    public float speed = 18f;
    public Transform targetBoss;
    public float hitDistance = 0.9f;

    private bool hasHit = false;
    private float fixedZ;

    void Start()
    {
        EnsureVisible();

        if (targetBoss == null)
        {
            BossClock9 boss = FindAnyObjectByType<BossClock9>();
            if (boss != null) targetBoss = boss.transform;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
        {
            CircleCollider2D circle = gameObject.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
        }
        else col.isTrigger = true;
    }

    void EnsureVisible()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

        sr.enabled = true;
        sr.color = Color.white;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 1000;

        if (sr.sprite == null)
            sr.sprite = CreateBrightSprite();

        if (sr.sharedMaterial == null || sr.sharedMaterial.shader == null ||
            sr.sharedMaterial.shader.name.Contains("Lit"))
        {
            Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (unlit == null) unlit = Shader.Find("Sprites/Default");
            if (unlit != null) sr.material = new Material(unlit);
        }

        if (transform.localScale.x == 0f || transform.localScale.y == 0f)
            transform.localScale = Vector3.one;

        fixedZ = Camera.main != null ? Camera.main.transform.position.z + 10f : 0f;
        Vector3 p = transform.position;
        transform.position = new Vector3(p.x, p.y, fixedZ);
    }

    Sprite CreateBrightSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
        float r = size * 0.45f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c);
                float a = Mathf.Clamp01(r - d);
                Color col = Color.Lerp(new Color(1f, 0.4f, 0f, a), new Color(1f, 1f, 0.4f, a), a);
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        if (hasHit) return;

        if (targetBoss == null)
        {
            BossClock9 boss = FindAnyObjectByType<BossClock9>();
            if (boss != null) targetBoss = boss.transform;
            else return;
        }

        Vector3 targetPos = new Vector3(targetBoss.position.x, targetBoss.position.y, fixedZ);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPos) <= hitDistance)
            HitBoss();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        BossClock9 boss = other.GetComponentInParent<BossClock9>();
        if (boss != null) HitBoss();
    }

    void HitBoss()
    {
        if (hasHit) return;
        hasHit = true;

        BossClock9 boss = targetBoss != null
            ? targetBoss.GetComponentInParent<BossClock9>()
            : null;

        if (boss == null)
            boss = FindAnyObjectByType<BossClock9>();

        if (boss != null)
            boss.OnDefeatedByFinalShot();

        Destroy(gameObject);
    }
}