using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ShieldPlate : MonoBehaviour, IPointerDownHandler
{
    [Header("Идентичность")]
    [Tooltip("0=Лев, 1=Корона, 2=Меч, 3=Книга")]
    public int symbolId;

    [Header("Визуал")]
    public Image plateImage;
    public Color normalColor = new Color(0.30f, 0.24f, 0.15f); // тёмная бронза
    public Color flashColor = new Color(1f, 0.85f, 0.35f);     // золотой блик
    [Tooltip("Скорость перехода цвета")]
    public float colorTransitionTime = 0.08f;

    [Header("Звук (опционально)")]
    public AudioSource audioSource;
    public AudioClip flashSound;

    public event Action<int> OnClicked;

    private RectTransform _rect;
    public RectTransform RectTransform
    {
        get
        {
            if (_rect == null) _rect = GetComponent<RectTransform>();
            return _rect;
        }
    }

    private void Awake()
    {
        if (plateImage == null) plateImage = GetComponent<Image>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    // Включить / выключить свечение
    public void SetLit(bool isLit)
    {
        plateImage.DOKill();
        plateImage.DOColor(isLit ? flashColor : normalColor, colorTransitionTime);

        if (isLit && audioSource != null && flashSound != null)
        {
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
            if (sfxVolume > 0.001f)
                audioSource.PlayOneShot(flashSound, sfxVolume);
        }
    }

    // Плавно переместить в новую anchoredPosition
    public void MoveTo(Vector2 targetAnchoredPosition, float duration)
    {
        RectTransform.DOKill();
        RectTransform.DOAnchorPos(targetAnchoredPosition, duration).SetEase(Ease.InOutQuad);
    }

    // Короткая пульсация при правильном клике
    public void PulseOnClick()
    {
        RectTransform.DOKill();
        RectTransform.DOPunchScale(Vector3.one * 0.08f, 0.15f, 8, 1f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnClicked?.Invoke(symbolId);
    }
}