using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Вызывается кнопкой "Настройки" в главном меню
    public void LoadSettingsScene()
    {
        if (this == null) return;

        SavePlayerPositionAndScene();

        Time.timeScale = 1f;
        SceneManager.LoadScene("настройки");
    }

    // Сохраняет сцену и позицию игрока перед уходом в настройки
    public void SavePlayerPositionAndScene()
    {
        if (this == null) return;

        try
        {
            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene != "меню" && currentScene != "настройки" && currentScene != "журнал")
            {
                PlayerPrefs.SetString("PreviousScene", currentScene);

                PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
                if (player != null)
                {
                    Vector3 pos = player.transform.position;

                    Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        pos.x = rb.position.x;
                        pos.y = rb.position.y;
                    }

                    PlayerPrefs.SetFloat("PlayerX", pos.x);
                    PlayerPrefs.SetFloat("PlayerY", pos.y);
                    PlayerPrefs.SetFloat("PlayerZ", pos.z);
                }

                GameSession.returningFromSettings = true;
                PlayerPrefs.Save();
            }
        }
        catch (MissingReferenceException) { }
        catch (Exception) { }
    }

    public void StartNewGame()
    {
        if (this == null) return;

        if (LocationSaveManager.Instance != null)
            LocationSaveManager.Instance.ResetSave();

        PlayerPrefs.DeleteKey("PlayerX");
        PlayerPrefs.DeleteKey("PlayerY");
        PlayerPrefs.DeleteKey("PlayerZ");
        PlayerPrefs.DeleteKey("GameCompleted");
        PlayerPrefs.DeleteKey("HasKey");
        PlayerPrefs.DeleteKey("UnlockedPages");
        PlayerPrefs.DeleteKey("JournalReturnScene");
        PlayerPrefs.DeleteKey("SavedGameRound");
        PlayerPrefs.DeleteKey("PreviousScene");

        PlayerPrefs.DeleteKey("Game7KeyPicked");
        PlayerPrefs.DeleteKey("Game7Completed");
        PlayerPrefs.DeleteKey("HasKey7");
        PlayerPrefs.DeleteKey("Game7ReturnX");
        PlayerPrefs.DeleteKey("Game7ReturnY");
        PlayerPrefs.DeleteKey("Game7ReturnZ");
        PlayerPrefs.DeleteKey("Game7ReturnScene");

        PlayerPrefs.DeleteKey("Game8Completed");
        PlayerPrefs.DeleteKey("HasKey8");
        PlayerPrefs.DeleteKey("Game8ReturnX");
        PlayerPrefs.DeleteKey("Game8ReturnY");
        PlayerPrefs.DeleteKey("Game8ReturnZ");
        PlayerPrefs.DeleteKey("Game8ReturnScene");

        for (int i = 2; i <= 10; i++)
        {
            PlayerPrefs.DeleteKey("Game" + i + "Completed");
            PlayerPrefs.DeleteKey("HasKey" + i);
        }

        for (int i = 1; i <= 10; i++)
        {
            PlayerPrefs.DeleteKey("PhotoProgress_игра" + i);
        }

        PlayerPrefs.Save();

        GameSession.returningFromSettings = false;

        if (GameSession.savedBoxPositions != null)
            GameSession.savedBoxPositions.Clear();

        try
        {
            if (MusicManager.instance != null)
                MusicManager.instance.StopMusic();
        }
        catch (MissingReferenceException) { }
        catch (Exception) { }

        Time.timeScale = 1f;
        SceneManager.LoadScene("долок1");
    }

    public void LoadContinueScene()
    {
        if (this == null) return;

        Time.timeScale = 1f;
        GameSession.returningFromSettings = false;
        SceneManager.LoadScene("продолжить");
    }

    public void LoadLastSavedLocation()
    {
        if (this == null) return;

        Time.timeScale = 1f;
        GameSession.returningFromSettings = true;

        string target = LocationSaveManager.Instance != null
            ? LocationSaveManager.Instance.GetResumeScene()
            : "долок1";

        SceneManager.LoadScene(target);
    }

    public void LoadLocationByNumber(int locationNumber)
    {
        if (this == null) return;

        if (LocationSaveManager.Instance != null)
            LocationSaveManager.Instance.TryLoadLocation(locationNumber);
        else
            SceneManager.LoadScene("долок" + locationNumber);
    }

    public void LoadMenuScene()
    {
        if (this == null) return;

        Time.timeScale = 1f;

        if (GameSession.returningFromSettings)
        {
            string returnScene = PlayerPrefs.GetString("PreviousScene", "долок1");
            if (string.IsNullOrEmpty(returnScene))
                returnScene = "долок1";

            try { PauseMenu.IsGamePaused = false; }
            catch (MissingReferenceException) { }

            if (returnScene == "игра8" || returnScene == "долок8" ||
                returnScene == "игра6" || returnScene == "долок6" ||
                returnScene.StartsWith("игра") || returnScene.StartsWith("долок"))
            {
                SceneManager.LoadScene(returnScene);
                return;
            }

            SceneManager.LoadScene(returnScene);
        }
        else
        {
            try
            {
                if (MusicManager.instance != null)
                {
                    AudioSource audio = MusicManager.instance.GetComponent<AudioSource>();
                    if (audio != null && !audio.isPlaying) audio.Play();
                }
            }
            catch (MissingReferenceException) { }
            catch (Exception) { }

            SceneManager.LoadScene("меню");
        }
    }

    public void ReturnToGame6()
    {
        if (this == null) return;

        Time.timeScale = 1f;
        GameSession.returningFromSettings = true;
        PlayerPrefs.SetString("PreviousScene", "игра6");
        PlayerPrefs.Save();

        SceneManager.LoadScene("игра6");
    }

    public void ReturnToGame8()
    {
        if (this == null) return;

        Time.timeScale = 1f;
        GameSession.returningFromSettings = true;
        PlayerPrefs.SetString("PreviousScene", "игра8");
        PlayerPrefs.Save();

        SceneManager.LoadScene("игра8");
    }

    public void QuitGameAction()
    {
        if (this == null) return;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OpenJournalAfterLevel(string nextLevelSceneName, int completedLevelIndex)
    {
        if (this == null) return;

        if (completedLevelIndex + 1 > GameSession.unlockedPagesCount)
            GameSession.unlockedPagesCount = completedLevelIndex + 1;

        PlayerPrefs.SetString("JournalReturnScene", nextLevelSceneName);
        PlayerPrefs.Save();
        SceneManager.LoadScene("журнал");
    }

    public void LoadJournalFromMenu()
    {
        if (this == null) return;

        PlayerPrefs.SetString("JournalReturnScene", "меню");
        PlayerPrefs.Save();
        SceneManager.LoadScene("журнал");
    }

    public void CloseJournal()
    {
        if (this == null) return;

        string returnScene = PlayerPrefs.GetString("JournalReturnScene", "меню");
        if (string.IsNullOrEmpty(returnScene))
            returnScene = "меню";

        try
        {
            if (TaxiTransitionManager.Instance != null)
                TaxiTransitionManager.Instance.StartTransition(returnScene);
            else
                SceneManager.LoadScene(returnScene);
        }
        catch (MissingReferenceException)
        {
            SceneManager.LoadScene(returnScene);
        }
        catch (Exception)
        {
            SceneManager.LoadScene(returnScene);
        }
    }

    // ==================== ОТКРЫТИЕ ПЗ.docx ДЛЯ КНОПКИ "ОБ ИГРЕ" ====================
    public void OpenAboutDocumentation()
    {
        if (this == null) return;

        // Сначала ищем в StreamingAssets (правильное место для билда),
        // потом в Assets (на случай, если файл ещё там)
        string docPath = System.IO.Path.Combine(Application.streamingAssetsPath, "ПЗ.docx");

        if (!System.IO.File.Exists(docPath))
            docPath = System.IO.Path.Combine(Application.dataPath, "ПЗ.docx");

        Debug.Log("[OpenAboutDocumentation] Ищу файл: " + docPath);

        if (!System.IO.File.Exists(docPath))
        {
            Debug.LogError("[OpenAboutDocumentation] Файл НЕ найден: " + docPath);
            return;
        }

        try
        {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = docPath,
                UseShellExecute = true
            });
#else
        Application.OpenURL(new Uri(docPath).AbsoluteUri);
#endif
        }
        catch (Exception e)
        {
            Debug.LogError("[OpenAboutDocumentation] Ошибка открытия: " + e.Message);
        }
    }
}