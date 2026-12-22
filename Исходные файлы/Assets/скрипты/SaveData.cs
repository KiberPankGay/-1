using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BoxPosEntry
{
    public string key;
    public Vector3 position;
}

[Serializable]
public class LevelSave
{
    public int levelNumber = 1;
    public bool completed = false;
    public bool hasKey = false;
    public int photoProgress = 0;
}

[Serializable]
public class SaveData
{
    public int slotIndex = 0;
    public int highestUnlockedLevel = 1;
    public int unlockedPagesCount = 0;
    public string lastLevelScene = "";
    public string saveDate = "";

    public LevelSave[] levels = new LevelSave[10];
    public List<BoxPosEntry> savedBoxPositions = new List<BoxPosEntry>();
    public Vector3 savedPlayerPos = Vector3.zero;
    public bool returningFromSettings = false;

    public SaveData()
    {
        levels = new LevelSave[10];
        for (int i = 0; i < 10; i++)
        {
            levels[i] = new LevelSave();
            levels[i].levelNumber = i;
        }
    }
}