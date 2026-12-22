using System.Collections;
using UnityEngine;

public class Player5Controller : MonoBehaviour
{
    [Header("Бег")]
    public float runSpeed = 5f;
    public bool autoRunEnabled = true;

    [Header("Прыжок")]
    public float jumpForce = 13f;
    public int maxJumps = 2;
    public float jumpPrepTime = 0.07f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Перекат")]
    public float rollSpeed = 9f;
    public float rollDuration = 0.4f;

    [Header("Здоровье и прохождение сквозь предметы")]
    public int maxHits = 3;
    public float invincibleTime = 2f;
    public float deathRestartDelay = 0.8f;

    [Header("UI Сердечки")]
    public HealthHearts5 healthUI;

    [Header("Анимация")]
    public Animator animator;
    public float landDuration = 0.14f;

    [Header("Имена состояний в Animator")]
    public string runAnim = "goingright";
    public string jumpPrepAnim = "JumpPrep";
    public string jumpAirAnim = "JumpAir";
    public string landAnim = "Land";
    public string rollAnim = "Roll";

    [Header("Прочее")]
    public float fallThreshold = -10f;
    public bool invulnerableMode = false;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private BoxCollider2D ghostGroundCollider;
    private SpriteRenderer sr;
    private Vector2 originalSize, originalOffset;

    private const int GHOST_LAYER = 30;

    private int jumpsLeft;
    private bool isGrounded, wasGrounded;
    private bool isRolling;
    private float rollTimer;
    private bool isInvincible;
    private float invincibleTimer;
    private float knockbackTimer;
    private int hits;

    private bool controlsEnabled = true;
    private bool isLanding;
    private float landTimer;

    private bool isPreparingJump;
    private float jumpPrepTimer;

    private string currentAnimState = "";

    void Awake()
    {
        // Сбрасываем флаг, чтобы SceneLoader возвращал в меню, а не обратно в игра5
        GameSession.returningFromSettings = false;
        PauseMenu.IsGamePaused = false;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        originalSize = boxCollider.size;
        originalOffset = boxCollider.offset;
        jumpsLeft = maxJumps;

        if (healthUI != null)
            healthUI.ResetHearts();

        SetupGhostGroundCollider();
    }

    void SetupGhostGroundCollider()
    {
        int groundLayerIndex = GetGroundLayerIndex();

        for (int i = 0; i < 32; i++)
        {
            if (i == GHOST_LAYER) continue;
            Physics2D.IgnoreLayerCollision(GHOST_LAYER, i, i != groundLayerIndex);
        }

        GameObject ghostObj = new GameObject("GhostGroundCollider");
        ghostObj.transform.SetParent(transform, false);
        ghostObj.layer = GHOST_LAYER;

        ghostGroundCollider = ghostObj.AddComponent<BoxCollider2D>();
        ghostGroundCollider.size = originalSize;
        ghostGroundCollider.offset = originalOffset;
        ghostGroundCollider.enabled = false;
    }

    int GetGroundLayerIndex()
    {
        for (int i = 0; i < 32; i++)
        {
            if ((groundLayer.value & (1 << i)) != 0)
                return i;
        }
        return 0;
    }

    void Update()
    {
        wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && !wasGrounded)
        {
            jumpsLeft = maxJumps;
            isPreparingJump = false;

            if (!isRolling && controlsEnabled)
            {
                isLanding = true;
                landTimer = landDuration;
                PlayAnim(landAnim, true);
            }
        }

        if (isLanding)
        {
            landTimer -= Time.deltaTime;
            if (landTimer <= 0f)
            {
                isLanding = false;
                if (!isRolling && isGrounded)
                    PlayAnim(runAnim);
            }
        }

        if (isPreparingJump)
        {
            jumpPrepTimer -= Time.deltaTime;
            if (jumpPrepTimer <= 0f)
            {
                isPreparingJump = false;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                PlayAnim(jumpAirAnim, true);
            }
        }

        if (!controlsEnabled)
        {
            if (isRolling) EndRoll();
            if (isPreparingJump) isPreparingJump = false;
            isLanding = false;
            landTimer = 0f;

            // Во время портала на земле продолжаем анимацию ходьбы
            if (isGrounded)
                PlayAnim(runAnim);
        }
        else if (knockbackTimer <= 0f)
        {
            if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
                && jumpsLeft > 0 && !isRolling)
            {
                if (isGrounded)
                {
                    jumpsLeft--;
                    isLanding = false;
                    landTimer = 0f;
                    isPreparingJump = true;
                    jumpPrepTimer = jumpPrepTime;
                    PlayAnim(jumpPrepAnim, true);
                }
                else
                {
                    jumpsLeft--;
                    isPreparingJump = false;
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    PlayAnim(jumpAirAnim, true);
                }
            }

            if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.LeftShift))
                && isGrounded && !isRolling && !isPreparingJump)
            {
                StartRoll();
                isLanding = false;
                landTimer = 0f;
            }
        }

        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            float progress = 1f - Mathf.Clamp01(rollTimer / rollDuration);

            if (animator != null)
                animator.Play(rollAnim, 0, Mathf.Min(progress, 0.99f));

            if (rollTimer <= 0f)
                EndRoll();
        }

        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            float a = Mathf.PingPong(Time.time * 12f, 1f);
            Color c = sr.color; c.a = a; sr.color = c;

            if (invincibleTimer <= 0f)
            {
                isInvincible = false;
                c.a = 1f; sr.color = c;
                StopGhostMode();
            }
        }

        if (transform.position.y < fallThreshold && Game5Manager.Instance != null)
            Game5Manager.Instance.RestartLevel();

        UpdateBaseAnimation();
    }

    void FixedUpdate()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        if (isRolling)
            rb.linearVelocity = new Vector2(rollSpeed, rb.linearVelocity.y);
        else if (autoRunEnabled && controlsEnabled)
            rb.linearVelocity = new Vector2(runSpeed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    void UpdateBaseAnimation()
    {
        if (animator != null)
            animator.speed = 1f;

        if (isRolling || isLanding || isPreparingJump) return;

        if (!isGrounded)
            PlayAnim(jumpAirAnim);
        else
            PlayAnim(runAnim);
    }

    void PlayAnim(string stateName, bool forceRestart = false)
    {
        if (animator == null || string.IsNullOrEmpty(stateName)) return;
        if (!forceRestart && currentAnimState == stateName) return;

        currentAnimState = stateName;
        animator.Play(stateName, 0, 0f);
    }

    void StartRoll()
    {
        isRolling = true;
        rollTimer = rollDuration;

        float newH = originalSize.y * 0.5f;
        Vector2 newSize = new Vector2(originalSize.x, newH);
        Vector2 newOffset = new Vector2(originalOffset.x,
            originalOffset.y - (originalSize.y - newH) / 2f);

        boxCollider.size = newSize;
        boxCollider.offset = newOffset;

        if (ghostGroundCollider != null)
        {
            ghostGroundCollider.size = newSize;
            ghostGroundCollider.offset = newOffset;
        }

        if (animator != null)
            animator.Play(rollAnim, 0, 0f);
        currentAnimState = rollAnim;
    }

    void EndRoll()
    {
        isRolling = false;
        boxCollider.size = originalSize;
        boxCollider.offset = originalOffset;

        if (ghostGroundCollider != null)
        {
            ghostGroundCollider.size = originalSize;
            ghostGroundCollider.offset = originalOffset;
        }

        if (!isGrounded)
            PlayAnim(jumpAirAnim, true);
        else
            PlayAnim(runAnim, true);
    }

    public void SetAutoRun(bool enabled) => autoRunEnabled = enabled;

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled)
        {
            if (isRolling) EndRoll();
            isPreparingJump = false;
            isLanding = false;
            landTimer = 0f;

            if (isGrounded)
                PlayAnim(runAnim);
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (invulnerableMode || isInvincible) return;
        if (col.gameObject.CompareTag("Ground")) return;

        bool isBarrel = col.gameObject.CompareTag("Barrel") || col.gameObject.GetComponent<Barrel>() != null;
        bool isWall = col.gameObject.CompareTag("Wall");

        if (isBarrel || isWall)
        {
            Vector3 hitPoint = col.collider.ClosestPoint(transform.position);
            if ((hitPoint - transform.position).sqrMagnitude < 0.001f)
                hitPoint = col.transform.position;

            TakeHit(hitPoint);
        }
    }

    void TakeHit(Vector3 sourcePos)
    {
        hits++;

        if (healthUI != null)
            healthUI.OnDamage(hits);

        Vector2 dir = (transform.position - sourcePos).normalized;
        dir.y = Mathf.Max(dir.y, 0.4f);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * 9f, ForceMode2D.Impulse);
        knockbackTimer = 0.35f;

        StartGhostMode(invincibleTime);

        if (hits >= maxHits && Game5Manager.Instance != null)
            StartCoroutine(RestartAfterDelay());
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(deathRestartDelay);
        if (Game5Manager.Instance != null)
            Game5Manager.Instance.RestartLevel();
    }

    void StartGhostMode(float duration)
    {
        isInvincible = true;
        invincibleTimer = Mathf.Max(invincibleTimer, duration);

        if (boxCollider != null)
            boxCollider.enabled = false;

        if (ghostGroundCollider != null)
        {
            ghostGroundCollider.size = boxCollider.size;
            ghostGroundCollider.offset = boxCollider.offset;
            ghostGroundCollider.enabled = true;
        }
    }

    void StopGhostMode()
    {
        if (ghostGroundCollider != null)
            ghostGroundCollider.enabled = false;

        if (boxCollider != null)
            boxCollider.enabled = true;

        if (isRolling)
        {
            float newH = originalSize.y * 0.5f;
            boxCollider.size = new Vector2(originalSize.x, newH);
            boxCollider.offset = new Vector2(originalOffset.x,
                originalOffset.y - (originalSize.y - newH) / 2f);
        }
        else
        {
            boxCollider.size = originalSize;
            boxCollider.offset = originalOffset;
        }
    }
}