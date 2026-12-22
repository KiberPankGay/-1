using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[DefaultExecutionOrder(-100)]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    [Header("Звук шагов")]
    public AudioClip defaultFootstepSound;
    public float stepVolume = 1f;

    [Header("Стелс")]
    public bool isCaught = false;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private float lastX = 0f;
    private float lastY = -1f;

    private AudioSource audioSource;
    private AudioClip currentFootstepClip;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        currentFootstepClip = defaultFootstepSound;

        if (GameSession.returningFromSettings)
        {
            if (PlayerPrefs.HasKey("PlayerX"))
            {
                Vector3 savedPos = new Vector3(
                    PlayerPrefs.GetFloat("PlayerX"),
                    PlayerPrefs.GetFloat("PlayerY"),
                    PlayerPrefs.GetFloat("PlayerZ")
                );

                transform.position = savedPos;

                if (rb != null)
                {
                    rb.position = savedPos;
                    rb.linearVelocity = Vector2.zero;
                    rb.simulated = false;
                    StartCoroutine(EnablePhysicsDelayed());
                }

                BackgroundFollow cam = FindAnyObjectByType<BackgroundFollow>();
                if (cam != null) cam.SnapToPlayer();
            }
            GameSession.returningFromSettings = false;
        }
    }

    private IEnumerator EnablePhysicsDelayed()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        if (this == null || rb == null) yield break;
        rb.simulated = true;
    }

    public void SetFootstepZone(AudioClip newClip)
    {
        if (newClip != null)
        {
            currentFootstepClip = newClip;

            if (audioSource != null && audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    public void ResetFootstepZone()
    {
        currentFootstepClip = defaultFootstepSound;

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    void Update()
    {
        if (isCaught) return;

        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY = -1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY = 1f;
        }
        else
        {
            moveX = Input.GetAxisRaw("Horizontal");
            moveY = Input.GetAxisRaw("Vertical");
        }

        moveInput = new Vector2(moveX, moveY).normalized;
        float animX = moveX;
        float animY = moveY;

        if (moveX != 0 && moveY != 0) animX = 0;

        if (animX != 0 || animY != 0) { lastX = animX; lastY = animY; }

        if (anim != null)
        {
            anim.SetFloat("MoveX", lastX);
            anim.SetFloat("MoveY", lastY);
            anim.SetFloat("Speed", moveInput.magnitude);
        }

        if (moveInput.magnitude > 0.1f && Time.timeScale > 0)
        {
            if (audioSource != null && currentFootstepClip != null && !audioSource.isPlaying)
            {
                float savedStepVolume = PlayerPrefs.GetFloat("FootstepVolume", 100f) / 100f;
                audioSource.clip = currentFootstepClip;
                audioSource.loop = true;
                audioSource.volume = savedStepVolume * stepVolume;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource != null && audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    void FixedUpdate()
    {
        if (rb == null || !rb.simulated) return;
        if (isCaught)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = moveInput * speed;
    }

    public void CatchPlayer()
    {
        if (isCaught) return;
        isCaught = true;
        moveInput = Vector2.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        if (anim != null)
            anim.SetFloat("Speed", 0f);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = Color.black;

        enabled = false;
        Debug.Log("Игрок пойман!");

        if (LoseController7.Instance != null)
            LoseController7.Instance.ShowLose();
    }
}