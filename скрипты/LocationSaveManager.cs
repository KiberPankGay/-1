using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LocationSaveManager : MonoBehaviour
{
    public static LocationSaveManager Instance { get; private set; }

    private const string FolderName = "сохранения";
    private const string FileName = "save.txt";

    public int LastLocation { get; private set; } = 0;
    public string LastScene { get; private set; } = "";

    private readonly HashSet<int> unlockedLocations = new HashSet<int>();

    public static string SaveFolderPath => Path.Combine(Application.dataPath, FolderName);
    public static string SaveFilePath => Path.Combine(SaveFolderPath, FileName);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("LocationSaveManager");
        DontDestroyOnLoad(go);
        go.AddComponent<LocationSaveManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene == null) return;

        if (TryExtractLocation(scene.name, out int locationNumber, out bool isDolok))
        {
            unlockedLocations.Add(locationNumber);
            LastLocation = locationNumber;

            // Всегда сохраняем старт локации "долокN",
            // чтобы при продолжении начать с начала локации и переиграть мини-игру.
            LastScene = "долок" + locationNumber;

            Save();
        }
    }

    public static bool TryExtractLocation(string sceneName, out int locationNumber, out bool isDolok)
    {
        locationNumber = 0;
        isDolok = false;

        if (string.IsNullOrEmpty(sceneName)) return false;

        string name = sceneName;
        int slash = name.LastIndexOf('/');
        if (slash >= 0) name = name.Substring(slash + 1);

        if (name.StartsWith("долок", StringComparison.OrdinalIgnoreCase))
        {
            string numPart = name.Substring("долок".Length);
            if (int.TryParse(numPart, out locationNumber) && locationNumber > 0)
            {
                isDolok = true;
                return true;
            }
        }
        else if (name.StartsWith("игра", StringComparison.OrdinalIgnoreCase))
        {
            string numPart = name.Substring("игра".Length);
            if (int.TryParse(numPart, out locationNumber) && locationNumber > 0)
            {
                isDolok = false;
                return true;
            }
        }

        return false;
    }

    public bool IsLocationUnlocked(int locationNumber)
    {
        if (locationNumber <= 0) return false;
        return unlockedLocations.Contains(locationNumber);
    }

    public string GetResumeScene()
    {
        if (!string.IsNullOrEmpty(LastScene)) return LastScene;
        if (LastLocation > 0) return "долок" + LastLocation;
        return "долок1";
    }

    public bool TryLoadLocation(int locationNumber)
    {
        if (!IsLocationUnlocked(locationNumber))
        {
            Debug.Log($"<color=yellow>Локация {locationNumber} ещё не открыта!</color>");
            return false;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("долок" + locationNumber);
        return true;
    }

    public void ResetSave()
    {
        LastLocation = 0;
        LastScene = "";
        unlockedLocations.Clear();

        try
        {
            if (File.Exists(SaveFilePath))
                File.Delete(SaveFilePath);

            Save();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Не удалось сбросить сохранение: {e.Message}");
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SaveFolderPath);

            var sb = new StringBuilder();
            sb.AppendLine("LastLocation=" + LastLocation);
            sb.AppendLine("LastScene=" + LastScene);

            var list = new List<int>(unlockedLocations);
            list.Sort();
            sb.AppendLine("Unlocked=" + string.Join(",", list));

            File.WriteAllText(SaveFilePath, sb.ToString(), Encoding.UTF8);
            Debug.Log($"<color=green>Сохранено в {SaveFilePath}: локация {LastLocation}, открыты: {string.Join(",", list)}</color>");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Ошибка сохранения в {SaveFilePath}: {e.Message}");
        }
    }

    public void Load()
    {
        LastLocation = 0;
        LastScene = "";
        unlockedLocations.Clear();

        try
        {
            if (!File.Exists(SaveFilePath)) return;

            string[] lines = File.ReadAllLines(SaveFilePath, Encoding.UTF8);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                int eq = line.IndexOf('=');
                if (eq < 0) continue;

                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();

                if (key.Equals("LastLocation", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(value, out int loc);
                    LastLocation = loc;
                }
                else if (key.Equals("LastScene", StringComparison.OrdinalIgnoreCase))
                {
                    LastScene = value;
                }
                else if (key.Equals("Unlocked", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        string[] parts = value.Split(',');
                        foreach (string p in parts)
                        {
                            if (int.TryParse(p.Trim(), out int n) && n > 0)
                                unlockedLocations.Add(n);
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Ошибка загрузки сохранения: {e.Message}");
        }
    }
}