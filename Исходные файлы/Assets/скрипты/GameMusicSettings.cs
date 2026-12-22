using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameMusicSettings : MonoBehaviour
{
    [Header("Музыка в игре")]
    public Slider gameMusicSlider;
    public TextMeshProUGUI musicPercentText;

    [Header("Звуки (Общие — ключи, камера, портал)")]
    public Slider sfxSlider;
    public TextMeshProUGUI sfxPercentText;

    [Header("Звуки Шагов")]
    public Slider footstepSlider;
    public TextMeshProUGUI footstepPercentText;

    [Header("Музыка Меню")]
    public Slider menuMusicSlider;
    public TextMeshProUGUI menuMusicPercentText;

    private bool isInitializing = true;

    void Start()
    {
        if (this == null) return;

        isInitializing = true;

        ConfigureSlider(gameMusicSlider, musicPercentText, "GameMusicVolume", 50f);
        ConfigureSlider(sfxSlider, sfxPercentText, "SFXVolume", 100f);
        ConfigureSlider(footstepSlider, footstepPercentText, "FootstepVolume", 100f);
        ConfigureSlider(menuMusicSlider, menuMusicPercentText, "MenuMusicVolume", 50f);

        ApplyMusicVolume();

        isInitializing = false;
    }

    private void ConfigureSlider(Slider slider, TextMeshProUGUI text, string prefKey, float defaultValue)
    {
        if (slider == null) return;

        try
        {
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.wholeNumbers = true;

            float savedValue = PlayerPrefs.GetFloat(prefKey, defaultValue);
            slider.value = savedValue;
            UpdateText(text, savedValue);

            slider.onValueChanged.AddListener((val) =>
            {
                if (isInitializing || this == null || slider == null) return;

                UpdateText(text, val);
                PlayerPrefs.SetFloat(prefKey, val);
                PlayerPrefs.Save();

                ApplyMusicVolume();
            });
        }
        catch (MissingReferenceException) { }
    }

    private void ApplyMusicVolume()
    {
        if (this == null) return;

        // 1. Глобальный MusicManager
        try
        {
            if (MusicManager.instance != null)
                MusicManager.instance.ApplyCurrentVolume();
        }
        catch (MissingReferenceException) { }

        // 2. Локальная музыка
        try
        {
            GameMusicPause[] localMusics = FindObjectsByType<GameMusicPause>(FindObjectsInactive.Exclude);
            foreach (var local in localMusics)
            {
                if (local == null) continue;
                try { local.ApplyVolume(); }
                catch (MissingReferenceException) { }
            }
        }
        catch (MissingReferenceException) { }

        // 3. SFX дверей/порталов
        try
        {
            LevelDoor[] levelDoors = FindObjectsByType<LevelDoor>(FindObjectsInactive.Include);
            foreach (var door in levelDoors)
            {
                if (door == null) continue;
                try { door.ApplySfxVolume(); }
                catch (MissingReferenceException) { }
            }
        }
        catch (MissingReferenceException) { }

        // 4. Портал в игре 5
        try
        {
            Portal[] portals = FindObjectsByType<Portal>(FindObjectsInactive.Include);
            foreach (var portal in portals)
            {
                if (portal == null) continue;
                try { portal.ApplySfxVolume(); }
                catch (MissingReferenceException) { }
            }
        }
        catch (MissingReferenceException) { }

        // 5. Ключи в игре 5
        try
        {
            Key5Pickup[] keys = FindObjectsByType<Key5Pickup>(FindObjectsInactive.Include);
            foreach (var key in keys)
            {
                if (key == null) continue;
                try { key.ApplySfxVolume(); }
                catch (MissingReferenceException) { }
            }
        }
        catch (MissingReferenceException) { }

        // 6. Ключ в игре 6 (SFXVolume — ползунок "Звук")
        try
        {
            KeyPickup6[] keys6 = FindObjectsByType<KeyPickup6>(FindObjectsInactive.Include);
            foreach (var key6 in keys6)
            {
                if (key6 == null) continue;
                try { key6.ApplySfxVolume6(); }
                catch (MissingReferenceException) { }
            }
        }
        catch (MissingReferenceException) { }

        // 7. Ключ в игре 7 (SFXVolume — ползунок "Звук")
        try
        {
            KeyPickup7[] keys7 = FindObjectsByType<KeyPickup7>(FindObjectsInactive.Include);
            foreach (var key7 in keys7)
            {
                if (key7 == null) continue;
                try { key7.ApplySfxVolume7(); }
                catch (MissingReferenceException) { }
            }
        }
        catch (MissingReferenceException) { }
    }

    private void UpdateText(TextMeshProUGUI textElement, float value)
    {
        if (this == null || textElement == null) return;

        try { textElement.text = value.ToString("0") + "%"; }
        catch (MissingReferenceException) { }
    }

    public void SaveSettings()
    {
        if (this == null) return;
        PlayerPrefs.Save();
        Debug.Log("<color=green>Настройки сохранены!</color>");
    }

    public void CancelSettings()
    {
        if (this == null) return;

        isInitializing = true;

        try
        {
            if (menuMusicSlider != null) menuMusicSlider.value = PlayerPrefs.GetFloat("MenuMusicVolume", 50f);
            if (gameMusicSlider != null) gameMusicSlider.value = PlayerPrefs.GetFloat("GameMusicVolume", 50f);
            if (sfxSlider != null) sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 100f);
            if (footstepSlider != null) footstepSlider.value = PlayerPrefs.GetFloat("FootstepVolume", 100f);
        }
        catch (MissingReferenceException) { }

        ApplyMusicVolume();
        isInitializing = false;
    }

    private void OnDestroy()
    {
        try
        {
            if (menuMusicSlider != null) menuMusicSlider.onValueChanged.RemoveAllListeners();
            if (gameMusicSlider != null) gameMusicSlider.onValueChanged.RemoveAllListeners();
            if (sfxSlider != null) sfxSlider.onValueChanged.RemoveAllListeners();
            if (footstepSlider != null) footstepSlider.onValueChanged.RemoveAllListeners();
        }
        catch (MissingReferenceException) { }
    }
}