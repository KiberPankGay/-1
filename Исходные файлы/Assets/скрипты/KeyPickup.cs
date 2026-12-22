using UnityEngine;
using TMPro;

public class KeyPickup : MonoBehaviour
{
    public GameObject visualKey;
    public TextMeshProUGUI hintText;
    public GameObject arrow;

    [Header("Звук подбора")]
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    private bool isPlayerInside = false;

    void Start()
    {
        if (hintText != null) hintText.gameObject.SetActive(false);

        // Если ключ уже подобран, прячем его картинку и включаем стрелку
        if (PlayerPrefs.GetInt("HasKey", 0) == 1)
        {
            if (visualKey != null) visualKey.SetActive(false);
            if (arrow != null) arrow.SetActive(true);

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
        else
        {
            if (arrow != null) arrow.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            if (hintText != null && PlayerPrefs.GetInt("HasKey", 0) == 0)
                hintText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            if (hintText != null) hintText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isPlayerInside && Input.GetKeyDown(KeyCode.E) && PlayerPrefs.GetInt("HasKey", 0) == 0)
        {
            if (visualKey != null) visualKey.SetActive(false);
            if (hintText != null) hintText.gameObject.SetActive(false);
            if (arrow != null) arrow.SetActive(true);

            PlayPickupSound();

            PlayerPrefs.SetInt("HasKey", 1);
            PlayerPrefs.Save();

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }

    private void PlayPickupSound()
    {
        if (pickupSound == null) return;

        // Громкость берётся из ползунка "Звуки (Общие)"
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        float finalVolume = Mathf.Clamp01(sfxVolume * soundVolume);

        if (finalVolume <= 0.001f) return;

        GameObject tempAudio = new GameObject("TempAudio_KeyPickup");
        DontDestroyOnLoad(tempAudio);

        AudioSource source = tempAudio.AddComponent<AudioSource>();
        source.clip = pickupSound;
        source.volume = finalVolume;
        source.spatialBlend = 0f; // 2D-звук, не зависит от камеры
        source.playOnAwake = false;
        source.Play();

        Destroy(tempAudio, pickupSound.length + 0.1f);
    }
}