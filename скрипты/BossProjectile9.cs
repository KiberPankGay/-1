using System.Collections.Generic;
using UnityEngine;

public class BossProjectile9 : MonoBehaviour
{
    public static readonly List<BossProjectile9> Active = new List<BossProjectile9>();

    [Header("Полёт")]
    public float speed = 6f;
    public float lifetime = 8f;
    public Vector2 direction = Vector2.left;

    [Header("Визуал")]
    public bool flipX = false;

    private float timer;
    private SpriteRenderer sr;
    private Vector2 moveDir;
    private bool initialized = false;
    private float spawnTime;
    private float fixedZ;

    void OnEnable()
    {
        if (!Active.Contains(this)) Active.Add(this);
    }

    void OnDisable()
    {
        Active.Remove(this);
    }

    public static void DestroyAllActive()
    {
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            if (Active[i] != null)
                Destroy(Active[i].gameObject);
        }
        Active.Clear();
    }

    void Awake()
    {
        spawnTime = Time.time;
        timer = lifetime;
        MakeVisibleAndSetup();
        if (!initialized)
            moveDir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.left;
    }

    public void Init(Vector2 dir, float spd)
    {
        moveDir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.left;
        speed = spd;
        initialized = true;
        MakeVisibleAndSetup();
    }

    void MakeVisibleAndSetup()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

        sr.enabled = true;
        sr.color = Color.white;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 1000;

        if (sr.sprite == null)
            sr.sprite = CreateFallbackSprite();

        if (sr.sharedMaterial == null || sr.sharedMaterial.shader == null ||
            sr.sharedMaterial.shader.name.Contains("Lit"))
        {
            Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (unlit == null) unlit = Shader.Find("Sprites/Default");
            if (unlit != null) sr.material = new Material(unlit);
        }

        if (flipX) sr.flipX = true;

        if (transform.localScale.x == 0f || transform.localScale.y == 0f)
            transform.localScale = Vector3.one;

        fixedZ = Camera.main != null ? Camera.main.transform.position.z + 10f : 0f;
        Vector3 p = transform.position;
        transform.position = new Vector3(p.x, p.y, fixedZ);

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

    Sprite CreateFallbackSprite()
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
                Color col = Color.Lerp(new Color(1f, 0.2f, 0f, a), new Color(1f, 0.9f, 0.2f, a), a);
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.x += moveDir.x * speed * Time.deltaTime;
        pos.y += moveDir.y * speed * Time.deltaTime;
        pos.z = fixedZ;
        transform.position = pos;

        timer -= Time.deltaTime;
        if (timer <= 0f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<BossClock9>() != null) return;
        if (Time.time - spawnTime < 0.15f) return;

        Player9Controller player = other.GetComponentInParent<Player9Controller>();
        if (player != null)
        {
            player.TakeHit(transform.position);
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Ground") || other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}