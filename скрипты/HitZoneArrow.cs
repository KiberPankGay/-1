using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HitZoneArrow : MonoBehaviour
{
    [Header("Визуал")]
    public Image arrowImage;
    public Color normalColor = Color.white;
    public Color hitColor = new Color(0.3f, 1f, 0.3f, 1f);

    [Header("Анимация попадания")]
    public float flashDuration = 0.15f;
    public Vector3 punchScale = new Vector3(0.15f, 0.15f, 0f);
    public float punchDuration = 0.15f;

    [Header("Звук (опционально)")]
    public AudioSource audioSource;
    public AudioClip hitSound;
    [Range(0f, 1f)] public float hitSoundVolume = 1f;

    private Vector3 initialScale;
    private Coroutine flashRoutine;

    private void Awake()
    {
        if (arrowImage == null)
            arrowImage = GetComponent<Image>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        initialScale = transform.localScale;

        if (arrowImage != null)
        {
            normalColor = arrowImage.color;
            arrowImage.raycastTarget = false;
        }
    }

    public void TriggerHit()
    {
        // Защита от уничтоженных / неактивных объектов
        if (this == null || !gameObject.activeInHierarchy) return;
        if (arrowImage == null) return;

        // Убиваем старые твины, если они были навешаны раньше
        arrowImage.DOKill();
        transform.DOKill();

        // Перезапускаем безопасную корутину вспышки
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());

        PlayHitSound();
    }

    private IEnumerator FlashRoutine()
    {
        if (this == null || arrowImage == null) yield break;

        float half = flashDuration * 0.5f;

        // 1. Быстрая смена цвета и увеличение
        float t = 0f;
        while (t < half)
        {
            if (this == null || arrowImage == null || !gameObject.activeInHierarchy) yield break;
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / half);

            arrowImage.color = Color.Lerp(normalColor, hitColor, k);
            transform.localScale = Vector3.Lerp(initialScale, initialScale + punchScale, k);
            yield return null;
        }

        // 2. Возврат обратно
        t = 0f;
        while (t < half)
        {
            if (this == null || arrowImage == null || !gameObject.activeInHierarchy) yield break;
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / half);

            arrowImage.color = Color.Lerp(hitColor, normalColor, k);
            transform.localScale = Vector3.Lerp(initialScale + punchScale, initialScale, k);
            yield return null;
        }

        if (this != null && arrowImage != null)
        {
            arrowImage.color = normalColor;
            transform.localScale = initialScale;
        }

        flashRoutine = null;
    }

    private void PlayHitSound()
    {
        if (hitSound == null) return;

        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
        float finalVolume = hitSoundVolume * sfxVolume;
        if (finalVolume <= 0.001f) return;

        if (audioSource != null && audioSource.gameObject != null)
        {
            audioSource.PlayOneShot(hitSound, finalVolume);
        }
        else
        {
            // Если AudioSource на объекте нет — создаём временный
            GameObject temp = new GameObject("TempAudio_HitZone");
            AudioSource src = temp.AddComponent<AudioSource>();
            src.clip = hitSound;
            src.volume = finalVolume;
            src.spatialBlend = 0f;
            src.Play();
            Destroy(temp, hitSound.length + 0.1f);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        flashRoutine = null;

        if (arrowImage != null)
        {
            arrowImage.DOKill();
            arrowImage.color = normalColor;
        }

        transform.DOKill();
        transform.localScale = initialScale;
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
        flashRoutine = null;

        if (arrowImage != null)
            arrowImage.DOKill();

        transform.DOKill();
    }
}