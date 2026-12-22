using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDoor9 : MonoBehaviour
{
    [Header("Сцена при входе в дверь")]
    public string journalSceneName = "журнал";

    [Header("Куда вернуться после закрытия журнала")]
    public string returnSceneAfterJournal = "меню";

    [Header("Разблокировка страницы журнала")]
    public int completedLevelIndex = 9;
    public bool unlockJournalPage = true;

    [Header("Проверки")]
    public bool requireBossDefeated = true;
    public bool autoMakeTrigger = true;

    [Header("Визуал (необязательно — можно перетащить свой спрайт двери)")]
    public Sprite doorSprite;
    public int sortingOrder = 1000;
    public Color doorColor = Color.white;

    private bool triggered = false;
    private SpriteRenderer sr;
    private float fixedZ;

    void Awake()
    {
        // 1. Если объект засунут в Canvas — вытаскиваем в корень сцены
        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
            transform.SetParent(null, true);

        EnsureVisibleAndSetup();
    }

    void Start()
    {
        EnsureVisibleAndSetup();
    }

    public void EnsureVisibleAndSetup()
    {
        // SpriteRenderer
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

        sr.enabled = true;
        sr.color = doorColor;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = sortingOrder;

        // Спрайт: из инспектора -> из дочерних -> из самого SR -> рисуем кодом
        if (doorSprite != null)
            sr.sprite = doorSprite;

        if (sr.sprite == null)
        {
            SpriteRenderer childSr = GetComponentInChildren<SpriteRenderer>();
            if (childSr != null && childSr != sr && childSr.sprite != null)
                sr.sprite = childSr.sprite;
        }

        if (sr.sprite == null)
            sr.sprite = CreateFallbackDoorSprite();

        // Unlit-материал, чтобы URP 2D свет не делал дверь невидимой
        if (sr.sharedMaterial == null || sr.sharedMaterial.shader == null ||
            sr.sharedMaterial.shader.name.Contains("Lit"))
        {
            Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (unlit == null) unlit = Shader.Find("Sprites/Default");
            if (unlit != null) sr.material = new Material(unlit);
        }

        // Масштаб не нулевой
        if (transform.localScale.x == 0f || transform.localScale.y == 0f)
            transform.localScale = Vector3.one;

        // Z перед камерой
        fixedZ = Camera.main != null ? Camera.main.transform.position.z + 10f : 0f;
        Vector3 p = transform.position;
        transform.position = new Vector3(p.x, p.y, fixedZ);

        // Коллайдер-триггер
        if (autoMakeTrigger)
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col == null)
            {
                BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
            }
            else col.isTrigger = true;
        }
    }

    Sprite CreateFallbackDoorSprite()
    {
        // Простая светящаяся дверь/портал кодом, если спрайт не назначен
        int w = 64, h = 96;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Светящаяся рамка + внутренность
                bool border = x < 6 || x > w - 7 || y < 6 || y > h - 7;
                float nx = (x - w * 0.5f) / (w * 0.5f);
                float ny = (y - h * 0.5f) / (h * 0.5f);
                float dist = Mathf.Sqrt(nx * nx + ny * ny);

                Color c;
                if (border)
                    c = new Color(0.2f, 0.9f, 1f, 1f); // яркая рамка
                else
                    c = Color.Lerp(new Color(0.1f, 0.6f, 1f, 0.9f), new Color(0.8f, 0.3f, 1f, 0.9f), dist);

                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        if (Camera.main != null)
        {
            fixedZ = Camera.main.transform.position.z + 10f;
            Vector3 p = transform.position;
            if (!Mathf.Approximately(p.z, fixedZ))
                transform.position = new Vector3(p.x, p.y, fixedZ);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryEnter(other);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        TryEnter(col.collider);
    }

    void TryEnter(Collider2D other)
    {
        if (triggered || other == null) return;

        Player9Controller player = other.GetComponentInParent<Player9Controller>();
        if (player == null) return;

        if (requireBossDefeated)
        {
            BossClock9 boss = FindAnyObjectByType<BossClock9>();
            if (boss != null && !boss.IsDefeated) return;
        }

        triggered = true;
        EnterJournal();
    }

    void EnterJournal()
    {
        Time.timeScale = 1f;

        if (unlockJournalPage)
        {
            if (completedLevelIndex + 1 > GameSession.unlockedPagesCount)
                GameSession.unlockedPagesCount = completedLevelIndex + 1;

            PlayerPrefs.SetInt("Game9Completed", 1);
            PlayerPrefs.SetInt("HasKey9", 1);
            PlayerPrefs.SetInt("PhotoProgress_игра9", 1);
        }

        PlayerPrefs.SetString("JournalReturnScene", returnSceneAfterJournal);
        PlayerPrefs.SetString("PreviousScene", returnSceneAfterJournal);
        PlayerPrefs.Save();

        SceneManager.LoadScene(journalSceneName);
    }
}