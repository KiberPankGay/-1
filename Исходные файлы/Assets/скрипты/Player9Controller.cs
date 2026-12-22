using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(-100)]
public class Player9Controller : MonoBehaviour
{
    [Header("Движение (только влево-вправо)")]
    public float speed = 6f;
    public bool controlsEnabled = true;

    [Header("Прыжок и двойной прыжок")]
    public float jumpForce = 13f;
    public int maxJumps = 2;
    public Transform groundCheck;
    public float groundCheckRadius = 0.25f;
    public LayerMask groundLayer;

    [Header("Здоровье и урон")]
    public int maxHits = 3;
    public float invincibleTime = 2f;
    public float startSafeTime = 2f;
    public float knockbackForce = 8f;
    public float knockbackTime = 0.25f;
    public float fallThreshold = -15f;
    public HealthHearts9 healthUI;

    [Header("Анимация")]
    public Animator animator;
    public string idleAnim = "Idleright";
    public string runAnim = "goingright";
    public string jumpPrepAnim = "JumpPrep";
    public string jumpAirAnim = "JumpAir";
    public string landAnim = "Land";

    [Header("Звук шагов")]
    public AudioClip defaultFootstepSound;
    public float stepVolume = 1f;

    private Rigidbody2D rb;
    private BoxCollider2D box;
    private SpriteRenderer sr;
    private AudioSource audioSource;

    private float moveX;
    private int jumpsLeft;
    private bool isGrounded;
    private bool wasGrounded;
    private bool isInvincible;
    private float invincibleTimer;
    private float knockbackTimer;
    private int hits;
    private bool isDead;
    private bool isCutsceneLocked;

    private bool isPreparingJump;
    private int jumpPrepFramesLeft;
    private bool isLanding;
    private int landFramesLeft;

    private string currentPlayingState = "";
    private float animTimer = 0f;
    private float startTime;

    void Awake()
    {
        startTime = Time.time;

        foreach (MonoBehaviour mb in GetComponents<MonoBehaviour>())
        {
            if (mb != this && mb != null && mb.GetType().Name == "PlayerMovement")
                mb.enabled = false;
        }

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        box = GetComponent<BoxCollider2D>();
        if (box == null) box = gameObject.AddComponent<BoxCollider2D>();

        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();

        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && defaultFootstepSound != null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (groundCheck == null)
        {
            Transform existing = transform.Find("GroundCheck");
            if (existing != null) groundCheck = existing;
            else
            {
                GameObject gc = new GameObject("GroundCheck");
                gc.transform.SetParent(transform, false);
                gc.transform.localPosition = new Vector3(0f, -0.6f, 0f);
                groundCheck = gc.transform;
            }
        }

        if (healthUI == null)
            healthUI = FindAnyObjectByType<HealthHearts9>();

        GameSession.returningFromSettings = false;
        PauseMenu.IsGamePaused = false;
    }

    void Start()
    {
        jumpsLeft = maxJumps;
        if (healthUI != null) healthUI.ResetHearts();
    }

    // Вызывается при старте QTE / финальной катсцены
    public void SetCutsceneLock(bool locked)
    {
        isCutsceneLocked = locked;
        controlsEnabled = !locked;

        if (locked)
        {
            moveX = 0f;
            isPreparingJump = false;
            jumpPrepFramesLeft = 0;
            isLanding = false;
            landFramesLeft = 0;
            knockbackTimer = 0f;

            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            StopFootsteps();
            currentPlayingState = "";
        }
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = CheckGrounded();
        if (isGrounded && !wasGrounded && rb.linearVelocity.y <= 0.1f)
        {
            jumpsLeft = maxJumps;

            if (!isPreparingJump && knockbackTimer <= 0f && controlsEnabled && !isCutsceneLocked)
            {
                isLanding = true;
                landFramesLeft = 1;
                currentPlayingState = "";
            }
        }
        wasGrounded = isGrounded;

        if (isGrounded && rb.linearVelocity.y <= 0.1f)
            jumpsLeft = maxJumps;

        if (isCutsceneLocked || !controlsEnabled)
        {
            moveX = 0f;
            if (rb != null)
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            StopFootsteps();
            UpdateInvincibility();
            DriveAnimations(Time.deltaTime);
            TickOneFrameTimers();
            return;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            UpdateInvincibility();
            DriveAnimations(Time.deltaTime);
            TickOneFrameTimers();
            return;
        }

        moveX = 0f;
        if (IsLeftPressed()) moveX = -1f;
        if (IsRightPressed()) moveX = 1f;

        if (IsJumpPressed() && jumpsLeft > 0)
        {
            jumpsLeft--;
            isLanding = false;
            landFramesLeft = 0;

            isPreparingJump = true;
            jumpPrepFramesLeft = 1;
            currentPlayingState = "";

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (Mathf.Abs(moveX) > 0.1f && isGrounded && Time.timeScale > 0)
        {
            if (audioSource != null && defaultFootstepSound != null && !audioSource.isPlaying)
            {
                float savedVol = PlayerPrefs.GetFloat("FootstepVolume", 100f) / 100f;
                audioSource.clip = defaultFootstepSound;
                audioSource.loop = true;
                audioSource.volume = savedVol * stepVolume;
                audioSource.Play();
            }
        }
        else StopFootsteps();

        UpdateInvincibility();

        if (transform.position.y < fallThreshold)
            Die();

        DriveAnimations(Time.deltaTime);
        TickOneFrameTimers();
    }

    void TickOneFrameTimers()
    {
        if (isPreparingJump)
        {
            jumpPrepFramesLeft--;
            if (jumpPrepFramesLeft <= 0) isPreparingJump = false;
        }

        if (isLanding)
        {
            landFramesLeft--;
            if (landFramesLeft <= 0) isLanding = false;
        }
    }

    void FixedUpdate()
    {
        if (isDead || rb == null) return;

        if (isCutsceneLocked || !controlsEnabled)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (knockbackTimer > 0f) return;

        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        if (sr != null)
        {
            if (moveX > 0.01f) sr.flipX = false;
            else if (moveX < -0.01f) sr.flipX = true;
        }
    }

    bool CheckGrounded()
    {
        if (groundCheck == null) return false;
        if (rb != null && rb.linearVelocity.y > 0.5f) return false;

        Collider2D[] cols = Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius);
        foreach (Collider2D c in cols)
        {
            if (c == null || c.isTrigger) continue;
            if (c.transform == transform || c.transform.IsChildOf(transform)) continue;
            if (c.GetComponentInParent<Player9Controller>() != null) continue;
            if (c.GetComponentInParent<BossProjectile9>() != null) continue;

            if (c.bounds.center.y < transform.position.y + 0.2f)
                return true;
        }
        return false;
    }

    void DriveAnimations(float dt)
    {
        if (animator == null) return;
        animator.speed = 1f;

        if (isPreparingJump)
        {
            ForceAnimFrame(jumpPrepAnim, "JumpPrep", "JumpAir", "goingright");
            return;
        }

        if (isLanding)
        {
            ForceAnimFrame(landAnim, "Land", "Idleright", "goingright");
            return;
        }

        if (!isGrounded)
        {
            PlayLoopAnim(jumpAirAnim, "JumpAir", "goingright", dt);
            return;
        }

        if (Mathf.Abs(moveX) > 0.05f && !isCutsceneLocked)
        {
            PlayLoopAnim(runAnim, "goingright", "Idleright", dt);
            return;
        }

        PlayLoopAnim(idleAnim, "Idleright", "goingright", dt);
    }

    void ForceAnimFrame(params string[] candidates)
    {
        string state = ResolveState(candidates);
        if (string.IsNullOrEmpty(state)) return;

        currentPlayingState = state;
        animTimer = 0f;
        animator.Play(state, 0, 0f);
    }

    void PlayLoopAnim(string preferred, string fallback1, string fallback2, float dt)
    {
        string state = ResolveState(preferred, fallback1, fallback2);
        if (string.IsNullOrEmpty(state)) return;

        if (currentPlayingState != state)
        {
            currentPlayingState = state;
            animTimer = 0f;
        }

        animTimer += dt;
        float norm = Mathf.Repeat(animTimer * 1.6f, 0.99f);
        animator.Play(state, 0, norm);
    }

    string ResolveState(params string[] candidates)
    {
        if (animator == null) return null;
        foreach (string s in candidates)
        {
            if (string.IsNullOrEmpty(s)) continue;
            if (animator.HasState(0, Animator.StringToHash(s)))
                return s;
        }
        return null;
    }

    void UpdateInvincibility()
    {
        if (!isInvincible) return;
        invincibleTimer -= Time.deltaTime;

        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.PingPong(Time.time * 12f, 1f);
            sr.color = c;
        }

        if (invincibleTimer <= 0f)
        {
            isInvincible = false;
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 1f;
                sr.color = c;
            }
        }
    }

    void StopFootsteps()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    bool IsLeftPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed;
#endif
        return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
    }

    bool IsRightPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed;
#endif
        return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
    }

    bool IsJumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            return Keyboard.current.wKey.wasPressedThisFrame
                || Keyboard.current.upArrowKey.wasPressedThisFrame
                || Keyboard.current.spaceKey.wasPressedThisFrame;
        }
#endif
        return Input.GetKeyDown(KeyCode.W)
            || Input.GetKeyDown(KeyCode.UpArrow)
            || Input.GetKeyDown(KeyCode.Space);
    }

    public void TakeHit(Vector3 sourcePos)
    {
        if (isDead || isInvincible) return;
        if (isCutsceneLocked || !controlsEnabled) return;
        if (Time.time - startTime < startSafeTime) return;

        hits++;
        if (healthUI != null) healthUI.OnDamage(hits);

        Vector2 dir = (transform.position - sourcePos).normalized;
        if (dir.sqrMagnitude < 0.01f) dir = Vector2.up;
        dir.y = Mathf.Max(dir.y, 0.4f);

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
        knockbackTimer = knockbackTime;

        if (hits >= maxHits)
        {
            Die();
            return;
        }

        isInvincible = true;
        invincibleTimer = invincibleTime;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        StopFootsteps();
        if (BossManager9.Instance != null)
            BossManager9.Instance.OnPlayerDied();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead || isInvincible || isCutsceneLocked) return;
        BossProjectile9 proj = other.GetComponentInParent<BossProjectile9>();
        if (proj != null)
        {
            TakeHit(other.transform.position);
            Destroy(proj.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (isDead || isInvincible || isCutsceneLocked) return;
        BossProjectile9 proj = col.gameObject.GetComponentInParent<BossProjectile9>();
        if (proj != null)
        {
            TakeHit(col.transform.position);
            Destroy(proj.gameObject);
        }
    }
}