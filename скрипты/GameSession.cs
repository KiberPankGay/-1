using UnityEngine;
using System.Collections.Generic;

public static class GameSession
{
    public static Dictionary<string, Vector3> savedBoxPositions = new Dictionary<string, Vector3>();

    // ДОБАВЛЯЕМ ЭТО:
    // Хранит индекс последней разблокированной страницы (0 = ничего не пройдено)
    public static int unlockedPagesCount
    {
        get { return PlayerPrefs.GetInt("UnlockedPages", 0); }
        set { PlayerPrefs.SetInt("UnlockedPages", value); PlayerPrefs.Save(); }
    }

    public static Vector3 savedPlayerPos
    {
        get { return new Vector3(PlayerPrefs.GetFloat("PlayerX", 0), PlayerPrefs.GetFloat("PlayerY", 0), PlayerPrefs.GetFloat("PlayerZ", 0)); }
        set
        {
            PlayerPrefs.SetFloat("PlayerX", value.x);
            PlayerPrefs.SetFloat("PlayerY", value.y);
            PlayerPrefs.SetFloat("PlayerZ", value.z);
            PlayerPrefs.Save();
        }
    }

    public static bool returningFromSettings
    {
        get { return PlayerPrefs.GetInt("ReturningFromSettings", 0) == 1; }
        set { PlayerPrefs.SetInt("ReturningFromSettings", value ? 1 : 0); PlayerPrefs.Save(); }
    }
}