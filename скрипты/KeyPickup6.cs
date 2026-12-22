using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class KeyPickup6 : MonoBehaviour
{
    [Header("Звук взятия ключа (перетащи 'ключ...')")]
    public AudioClip pickupSound6;

    [Header("Настройки 6")]
    public float delayBeforeLoad6 = 0.8f;
    public bool hideKeyOnPickup6 = true;

    private const string TargetScene6 = "долок6";

    private AudioSource audioSource6;
    private Button keyButton6;
    private Image keyImage6;
    private bool picked6 = false;

    void Awake()
    {
        if (this == null) return;

        keyImage6 = GetComponent<Image>();
        if (keyImage6 != null)
        {
            try { keyImage6.raycastTarget = true; }
            catch (MissingReferenceException) { }
        }

        keyButton6 = GetComponent<Button>();
        if (keyButton6 == null)
            keyButton6 = gameObject.AddComponent<Button>();

        if (keyButton6 != null)
        {
            try
            {
                keyButton6.transition = Selectable.Transition.None;
                if (keyImage6 != null)
                    keyButton6.targetGraphic = keyImage6;

                keyButton6.onClick.RemoveAllListeners();
                keyButton6.onClick.AddListener(OnKeyClicked6);
            }
            catch (MissingReferenceException) { }
        }

        audioSource6 = GetComponent<AudioSource>();
        if (audioSource6 == null)
            audioSource6 = gameObject.AddComponent<AudioSource>();

        if (audioSource6 != null)
        {
            try
            {
                audioSource6.playOnAwake = false;
                audioSource6.loop = false;
                audioSource6.spatialBlend = 0f;
                audioSource6.ignoreListenerPause = true;
            }
            catch (MissingReferenceException) { }
        }

        ApplySfxVolume6();
    }

    public void ApplySfxVolume6()
    {
        if (this == null) return;
        if (audioSource6 == null) return;

        try
        {
            float sfxVol6 = Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f);
            audioSource6.volume = sfxVol6;
        }
        catch (MissingReferenceException) { }
    }

    void OnKeyClicked6()
    {
        if (this == null || picked6) return;
        picked6 = true;

        // Безопасно отключаем кнопку, не трогая уничтоженный Image
        if (keyButton6 != null)
        {
            try
            {
                keyButton6.transition = Selectable.Transition.None;
                keyButton6.targetGraphic = null;
                keyButton6.interactable = false;
            }
            catch (MissingReferenceException) { }
        }

        ApplySfxVolume6();

        if (pickupSound6 != null && audioSource6 != null)
        {
            try { audioSource6.PlayOneShot(pickupSound6); }
            catch (MissingReferenceException) { }
        }
        else
        {
            Debug.LogWarning("KeyPickup6: перетащи звук 'ключ...' в поле Pickup Sound 6!");
        }

        if (hideKeyOnPickup6 && keyImage6 != null)
        {
            try { keyImage6.enabled = false; }
            catch (MissingReferenceException) { }
        }

        // Фиксируем завершение игры 6
        PlayerPrefs.SetInt("Game6Completed", 1);
        PlayerPrefs.DeleteKey("HasKey6");
        PlayerPrefs.SetString("PreviousScene", TargetScene6);
        PlayerPrefs.Save();

        try { GameSession.returningFromSettings = true; }
        catch { }

        if (isActiveAndEnabled)
            StartCoroutine(LoadSceneAfterDelay6());
        else
            LoadSceneNow6();
    }

    IEnumerator LoadSceneAfterDelay6()
    {
        if (delayBeforeLoad6 > 0f)
            yield return new WaitForSeconds(delayBeforeLoad6);

        if (this == null) yield break;

        LoadSceneNow6();
    }

    void LoadSceneNow6()
    {
        try
        {
            if (!Application.CanStreamedLevelBeLoaded(TargetScene6))
            {
                Debug.LogError($"KeyPickup6: сцена '{TargetScene6}' не найдена в Build Profiles!");
                return;
            }

            Debug.Log($"KeyPickup6: возврат в '{TargetScene6}', Game6Completed=1.");

            if (TransitionManager.Instance != null)
                TransitionManager.Instance.StartTransition(TargetScene6);
            else
                SceneManager.LoadScene(TargetScene6);
        }
        catch (MissingReferenceException) { }
    }
}