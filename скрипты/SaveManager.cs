using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Слоты")]
    public int maxSlots = 3;
    public int activeSlot = 0;

    [Header("Имена сцен уровней 1..9")]
    public string[] levelSceneNames = new string[]
    {
        "", "долок1", "игра2", "игра3", "игра4",
        "игра5", "игра6", "игра7", "игра8", "игра9"
    };

    public SaveData CurrentData { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        activeSlot = PlayerPrefs.GetInt("ActiveSaveSlot", 0);
        LoadSlot(activeSlot);
    }

    private string GetSavePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.txt");
    }

    public bool SaveExists(int slot)
    {
        return File.Exists(GetSavePath(slot));
    }

    // ТОЛЬКО при явном старте новой игры с нуля
    public void CreateNewSave(int slot)
    {
        activeSlot = Mathf.Clamp(slot, 0, maxSlots - 1);
        PlayerPrefs.SetInt("ActiveSaveSlot", activeSlot);

        CurrentData = new SaveData();
        CurrentData.slotIndex = activeSlot;
        CurrentData.highestUnlockedLevel = 1;
        CurrentData.unlockedPagesCount = 0;

        PlayerPrefs.SetInt("UnlockedPages", 0);
        PlayerPrefs.SetInt("HighestUnlockedLevel", 1);
        for (int i = 1; i <= 9; i++)
        {
            PlayerPrefs.SetInt($"Game{i}Completed", 0);
            PlayerPrefs.SetInt($"HasKey{i}", 0);
            PlayerPrefs.SetInt($"PhotoProgress_игра{i}", 0);
        }
        PlayerPrefs.Save();

        SaveCurrent();
    }

    public void LoadSlot(int slot)
    {
        activeSlot = Mathf.Clamp(slot, 0, maxSlots - 1);
        PlayerPrefs.SetInt("ActiveSaveSlot", activeSlot);

        string path = GetSavePath(activeSlot);

        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                CurrentData = JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Ошибка чтения слота {slot}: {e.Message}");
                CurrentData = null;
            }

            if (CurrentData == null || CurrentData.levels == null || CurrentData.levels.Length < 10)
                CurrentData = BuildFromExistingPrefs(activeSlot);

            MergeWithPlayerPrefs();
            ApplyToGameSession();
            SaveCurrent();
        }
        else
        {
            // Файла нет — переносим текущий прогресс из PlayerPrefs, НЕ обнуляем
            CurrentData = BuildFromExistingPrefs(activeSlot);
            ApplyToGameSession();
            SaveCurrent();
        }
    }

    private SaveData BuildFromExistingPrefs(int slot)
    {
        SaveData data = new SaveData();
        data.slotIndex = slot;
        data.unlockedPagesCount = PlayerPrefs.GetInt("UnlockedPages", GameSession.unlockedPagesCount);
        data.savedPlayerPos = GameSession.savedPlayerPos;
        data.returningFromSettings = GameSession.returningFromSettings;

        data.savedBoxPositions = new List<BoxPosEntry>();
        foreach (var kv in GameSession.savedBoxPositions)
            data.savedBoxPositions.Add(new BoxPosEntry { key = kv.Key, position = kv.Value });

        int maxCompleted = 0;
        for (int i = 1; i <= 9; i++)
        {
            bool completed = PlayerPrefs.GetInt($"Game{i}Completed", 0) == 1;
            bool hasKey = PlayerPrefs.GetInt($"HasKey{i}", 0) == 1;
            int photo = PlayerPrefs.GetInt($"PhotoProgress_игра{i}", 0);

            data.levels[i].completed = completed;
            data.levels[i].hasKey = hasKey;
            data.levels[i].photoProgress = photo;

            if (completed || hasKey || photo > 0)
                maxCompleted = Mathf.Max(maxCompleted, i);
        }

        int highest = Mathf.Max(1, maxCompleted + 1);
        if (PlayerPrefs.HasKey("HighestUnlockedLevel"))
            highest = Mathf.Max(highest, PlayerPrefs.GetInt("HighestUnlockedLevel", 1));
        highest = Mathf.Max(highest, Mathf.Clamp(data.unlockedPagesCount, 1, 9));

        data.highestUnlockedLevel = Mathf.Clamp(highest, 1, 9);
        data.lastLevelScene = PlayerPrefs.GetString("PreviousScene", "");
        data.saveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        return data;
    }

    // Если .txt ранее был сохранён с нулями — берём максимум из PlayerPrefs, чтобы не потерять прогресс
    private void MergeWithPlayerPrefs()
    {
        if (CurrentData == null) return;

        int prefPages = PlayerPrefs.GetInt("UnlockedPages", 0);
        if (prefPages > CurrentData.unlockedPagesCount)
            CurrentData.unlockedPagesCount = prefPages;

        for (int i = 1; i <= 9; i++)
        {
            bool prefCompleted = PlayerPrefs.GetInt($"Game{i}Completed", 0) == 1;
            bool prefKey = PlayerPrefs.GetInt($"HasKey{i}", 0) == 1;
            int prefPhoto = PlayerPrefs.GetInt($"PhotoProgress_игра{i}", 0);

            if (prefCompleted) CurrentData.levels[i].completed = true;
            if (prefKey) CurrentData.levels[i].hasKey = true;
            if (prefPhoto > CurrentData.levels[i].photoProgress)
                CurrentData.levels[i].photoProgress = prefPhoto;
        }

        if (PlayerPrefs.HasKey("HighestUnlockedLevel"))
        {
            int prefHighest = PlayerPrefs.GetInt("HighestUnlockedLevel", 1);
            if (prefHighest > CurrentData.highestUnlockedLevel)
                CurrentData.highestUnlockedLevel = prefHighest;
        }

        CurrentData.highestUnlockedLevel = Mathf.Clamp(CurrentData.highestUnlockedLevel, 1, 9);
    }

    private void ApplyToGameSession()
    {
        if (CurrentData == null) return;

        GameSession.unlockedPagesCount = CurrentData.unlockedPagesCount;
        GameSession.savedPlayerPos = CurrentData.savedPlayerPos;
        GameSession.returningFromSettings = CurrentData.returningFromSettings;

        GameSession.savedBoxPositions.Clear();
        if (CurrentData.savedBoxPositions != null)
        {
            foreach (var e in CurrentData.savedBoxPositions)
                if (e != null && !string.IsNullOrEmpty(e.key))
                    GameSession.savedBoxPositions[e.key] = e.position;
        }

        for (int i = 1; i <= 9; i++)
        {
            var ls = CurrentData.levels[i];
            if (ls == null) continue;
            PlayerPrefs.SetInt($"Game{i}Completed", ls.completed ? 1 : 0);
            PlayerPrefs.SetInt($"HasKey{i}", ls.hasKey ? 1 : 0);
            PlayerPrefs.SetInt($"PhotoProgress_игра{i}", ls.photoProgress);
        }

        PlayerPrefs.SetInt("HighestUnlockedLevel", CurrentData.highestUnlockedLevel);
        PlayerPrefs.Save();
    }

    public void SaveCurrent()
    {
        if (CurrentData == null) return;

        CurrentData.unlockedPagesCount = GameSession.unlockedPagesCount;
        CurrentData.savedPlayerPos = GameSession.savedPlayerPos;
        CurrentData.returningFromSettings = GameSession.returningFromSettings;

        CurrentData.savedBoxPositions = new List<BoxPosEntry>();
        foreach (var kv in GameSession.savedBoxPositions)
            CurrentData.savedBoxPositions.Add(new BoxPosEntry { key = kv.Key, position = kv.Value });

        CurrentData.saveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        File.WriteAllText(GetSavePath(activeSlot), JsonUtility.ToJson(CurrentData, true));
    }

    public bool IsLevelUnlocked(int levelNumber)
    {
        if (CurrentData == null) return levelNumber == 1;
        return levelNumber >= 1 && levelNumber <= CurrentData.highestUnlockedLevel;
    }

    public void CompleteLevel(int levelNumber, int unlockedPages)
    {
        if (CurrentData == null) return;
        if (levelNumber < 1 || levelNumber > 9) return;

        CurrentData.levels[levelNumber].completed = true;
        CurrentData.levels[levelNumber].hasKey = true;
        CurrentData.levels[levelNumber].photoProgress = 1;

        int next = Mathf.Clamp(levelNumber + 1, 1, 9);
        if (next > CurrentData.highestUnlockedLevel)
            CurrentData.highestUnlockedLevel = next;

        if (unlockedPages > CurrentData.unlockedPagesCount)
            CurrentData.unlockedPagesCount = unlockedPages;

        GameSession.unlockedPagesCount = CurrentData.unlockedPagesCount;

        PlayerPrefs.SetInt($"Game{levelNumber}Completed", 1);
        PlayerPrefs.SetInt($"HasKey{levelNumber}", 1);
        PlayerPrefs.SetInt($"PhotoProgress_игра{levelNumber}", 1);
        PlayerPrefs.SetInt("HighestUnlockedLevel", CurrentData.highestUnlockedLevel);
        PlayerPrefs.Save();

        SaveCurrent();
    }

    public void StartLevel(int levelNumber)
    {
        if (!IsLevelUnlocked(levelNumber))
        {
            Debug.LogWarning($"[SaveManager] Уровень {levelNumber} ещё не открыт!");
            return;
        }

        if (levelSceneNames == null ||
            levelNumber < 0 ||
            levelNumber >= levelSceneNames.Length ||
            string.IsNullOrEmpty(levelSceneNames[levelNumber]))
        {
            Debug.LogError($"[SaveManager] Не задана сцена для уровня {levelNumber}");
            return;
        }

        string sceneName = levelSceneNames[levelNumber];
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[SaveManager] Сцена '{sceneName}' не в Build Settings!");
            return;
        }

        // Сброс только локального прохождения выбранного уровня (как ты и просила — перепроходим его с начала)
        PlayerPrefs.SetInt($"Game{levelNumber}Completed", 0);
        PlayerPrefs.SetInt($"HasKey{levelNumber}", 0);
        PlayerPrefs.SetInt($"PhotoProgress_игра{levelNumber}", 0);
        PlayerPrefs.DeleteKey($"PhotoProgress_{sceneName}");
        PlayerPrefs.Save();

        if (CurrentData != null)
        {
            CurrentData.lastLevelScene = sceneName;
            SaveCurrent();
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}