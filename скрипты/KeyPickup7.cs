using UnityEngine;
using System.Collections;

public class KeyPickup7 : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public Level7Quest quest;
    public float pickupDistance = 1f;

    [Header("Звук подбора")]
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    [Header("Результат")]
    public GameObject winPanel;
    public bool destroyAfterPickup = true;

    private bool pickedUp = false;
    private AudioSource audioSource;
    private SpriteRenderer[] sprites;
    private Collider2D[] colliders;
    private Coroutine disableRoutine;
    private float currentSfxVolume = 1f;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("игрок");
            if (p != null) player = p.transform;
        }

        if (quest == null)
            quest = Level7Quest.Instance;
        if (quest == null)
            quest = FindAnyObjectByType<Level7Quest>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && pickupSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        colliders = GetComponentsInChildren<Collider2D>(true);

        ApplySfxVolume7();

        // Если ключ уже был подобран ранее (например, вернулись из настроек) —
        // мгновенно скрываем его без звука и без повторной выдачи ключа.
        if (PlayerPrefs.GetInt(Level7Quest.KeySavePref, 0) == 1)
        {
            pickedUp = true;
            HideKeyObjects();
            return;
        }
    }

    void OnDestroy()
    {
        if (disableRoutine != null)
            StopCoroutine(disableRoutine);
    }

    private void HideKeyObjects()
    {
        if (sprites != null)
        {
            foreach (var s in sprites)
                if (s != null) s.enabled = false;
        }

        if (colliders != null)
        {
            foreach (var c in colliders)
                if (c != null) c.enabled = false;
        }
    }

    public void ApplySfxVolume7()
    {
        if (this == null) return;

        float savedSfx = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        currentSfxVolume = Mathf.Clamp01(savedSfx * Mathf.Clamp01(soundVolume));

        if (audioSource != null)
        {
            try { audioSource.volume = currentSfxVolume; }
            catch (MissingReferenceException) { }
        }
    }

    void Update()
    {
        if (pickedUp || player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= pickupDistance)
        {
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            if (pm != null && pm.isCaught) return;

            pickedUp = true;
            HideKeyObjects();

            // Сохраняем факт подбора ключа
            PlayerPrefs.SetInt(Level7Quest.KeySavePref, 1);
            PlayerPrefs.Save();

            if (quest == null)
                quest = Level7Quest.Instance;
            if (quest == null)
                quest = FindAnyObjectByType<Level7Quest>();

            if (quest != null)
                quest.OnKeyPicked();

            ApplySfxVolume7();

            if (pickupSound != null)
            {
                if (audioSource != null)
                {
                    try
                    {
                        audioSource.volume = 1f;
                        audioSource.PlayOneShot(pickupSound, currentSfxVolume);

                        if (destroyAfterPickup)
                            disableRoutine = StartCoroutine(DisableAfterSound(pickupSound.length));
                    }
                    catch (MissingReferenceException) { }
                }
                else
                {
                    Vector3 pos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
                    AudioSource.PlayClipAtPoint(pickupSound, pos, currentSfxVolume);

                    if (destroyAfterPickup)
                        gameObject.SetActive(false);
                }
            }
            else
            {
                if (destroyAfterPickup)
                    gameObject.SetActive(false);
            }

            Debug.Log("Ключ подобран! Иди обратно.");

            if (winPanel != null)
                winPanel.SetActive(true);
        }
    }

    IEnumerator DisableAfterSound(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if (this == null || gameObject == null) yield break;
        gameObject.SetActive(false);
    }
}