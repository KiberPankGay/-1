using UnityEngine;

public class Key5Pickup : MonoBehaviour
{
    [Header("Звук подбора")]
    public AudioClip pickupSound;
    [Range(0f, 1f)]
    public float pickupVolume = 1f;

    [Header("Визуал (покачивание ключа)")]
    public bool enableBobbing = true;
    public float bobAmplitude = 0.12f;
    public float bobSpeed = 3f;

    private Vector3 basePosition;
    private bool collected = false;

    void Start()
    {
        basePosition = transform.position;
        ApplySfxVolume();
    }

    public void ApplySfxVolume()
    {
        // Метод вызывается из GameMusicSettings при изменении ползунка SFXVolume
        // Громкость также считывается напрямую при воспроизведении.
    }

    void Update()
    {
        if (collected || !enableBobbing) return;

        float offsetY = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        transform.position = new Vector3(basePosition.x, basePosition.y + offsetY, basePosition.z);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        TryCollect(col.collider);
    }

    void TryCollect(Collider2D other)
    {
        if (collected || other == null) return;

        bool isPlayer = other.CompareTag("Player") || other.GetComponent<Player5Controller>() != null;
        if (!isPlayer) return;

        collected = true;

        if (pickupSound != null)
        {
            float sfxMultiplier = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;

            GameObject soundObj = new GameObject("KeyPickupSound");
            soundObj.transform.position = transform.position;

            AudioSource src = soundObj.AddComponent<AudioSource>();
            src.clip = pickupSound;
            src.volume = Mathf.Clamp01(pickupVolume * sfxMultiplier);
            src.spatialBlend = 0f;
            src.Play();

            Destroy(soundObj, pickupSound.length + 0.1f);
        }

        if (Game5Manager.Instance != null)
            Game5Manager.Instance.AddKey();

        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
            sr.enabled = false;

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        Destroy(gameObject, 0.05f);
    }
}