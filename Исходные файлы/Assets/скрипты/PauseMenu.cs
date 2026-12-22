using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    private bool isPaused = false;

    public static bool IsGamePaused { get; set; } = false;

    void Start()
    {
        if (this == null) return;

        Time.timeScale = 1f;
        isPaused = false;
        IsGamePaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        EnsureEventSystem6();
        AutoBindPauseButtons6();
        NotifyPuzzle8Pause8(false);
    }

    void EnsureEventSystem6()
    {
        try
        {
            EventSystem es = FindAnyObjectByType<EventSystem>();
            if (es == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                es = esObj.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
                esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                esObj.AddComponent<StandaloneInputModule>();
#endif
                Debug.Log("PauseMenu: создан EventSystem автоматически.");
            }
            else
            {
#if ENABLE_INPUT_SYSTEM
                StandaloneInputModule oldModule = es.GetComponent<StandaloneInputModule>();
                if (oldModule != null && es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() == null)
                {
                    Destroy(oldModule);
                    es.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
                    Debug.Log("PauseMenu: StandaloneInputModule заменён на InputSystemUIInputModule.");
                }
#endif
            }
        }
        catch (MissingReferenceException) { }
        catch (Exception e)
        {
            Debug.LogWarning("PauseMenu.EnsureEventSystem6: " + e.Message);
        }
    }

    void AutoBindPauseButtons6()
    {
        if (pausePanel == null) return;

        try
        {
            Button[] buttons = pausePanel.GetComponentsInChildren<Button>(true);
            foreach (Button btn in buttons)
            {
                if (btn == null) continue;

                string n = btn.name.ToLowerInvariant();

                if (n.Contains("продолж"))
                {
                    btn.onClick.RemoveListener(ResumeGame);
                    btn.onClick.AddListener(ResumeGame);
                }
                else if (n.Contains("настройк"))
                {
                    btn.onClick.RemoveListener(GoToSettings);
                    btn.onClick.AddListener(GoToSettings);
                }
                else if (n.Contains("выход"))
                {
                    btn.onClick.RemoveListener(ExitToMenu);
                    btn.onClick.AddListener(ExitToMenu);
                }
            }
        }
        catch (MissingReferenceException) { }
    }

    private void NotifyPuzzle8Pause8(bool paused8)
    {
        try
        {
            Puzzle8Manager puzzle8 = FindAnyObjectByType<Puzzle8Manager>();
            if (puzzle8 != null)
                puzzle8.SetPaused8(paused8);
        }
        catch (MissingReferenceException) { }
        catch (Exception) { }
    }

    private void NotifyPuzzle8Save8()
    {
        try
        {
            Puzzle8Manager puzzle8 = FindAnyObjectByType<Puzzle8Manager>();
            if (puzzle8 != null)
                puzzle8.SaveState8();
        }
        catch (MissingReferenceException) { }
        catch (Exception) { }
    }

    void Update()
    {
        if (this == null) return;

        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "меню" || currentScene == "настройки")
            return;

        bool escPressed = false;

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            escPressed = true;
#endif

#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
            escPressed = true;
#endif

        if (escPressed)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        if (this == null) return;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            pausePanel.transform.SetAsLastSibling();

            try
            {
                Canvas pCanvas = pausePanel.GetComponent<Canvas>();
                if (pCanvas == null)
                    pCanvas = pausePanel.AddComponent<Canvas>();

                pCanvas.overrideSorting = true;
                pCanvas.sortingOrder = 9999;

                if (pausePanel.GetComponent<GraphicRaycaster>() == null)
                    pausePanel.AddComponent<GraphicRaycaster>();
            }
            catch (MissingReferenceException) { }

            try
            {
                CanvasGroup cg = pausePanel.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                }
            }
            catch (MissingReferenceException) { }
        }

        Time.timeScale = 0f;
        isPaused = true;
        IsGamePaused = true;
        NotifyPuzzle8Pause8(true);
    }

    public void ResumeGame()
    {
        if (this == null) return;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
        IsGamePaused = false;
        NotifyPuzzle8Pause8(false);
    }

    public void GoToSettings()
    {
        if (this == null) return;

        GameSession.returningFromSettings = true;

        string currentScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("PreviousScene", currentScene);

        NotifyPuzzle8Save8();

        try
        {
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

                GameSession.savedPlayerPos = pos;
            }
        }
        catch (MissingReferenceException) { }

        if (!string.IsNullOrEmpty(currentScene) && currentScene.StartsWith("игра"))
        {
            try
            {
                GameManager gm = FindAnyObjectByType<GameManager>();
                if (gm != null)
                    PlayerPrefs.SetInt("SavedGameRound", gm.CurrentRoundIndex);
            }
            catch (MissingReferenceException) { }
        }

        try
        {
            SavableBox[] boxes = FindObjectsByType<SavableBox>(FindObjectsInactive.Exclude);
            foreach (var box in boxes)
            {
                if (box != null)
                    box.SavePosition();
            }
        }
        catch (MissingReferenceException) { }

        PlayerPrefs.Save();

        isPaused = false;
        IsGamePaused = false;
        Time.timeScale = 1f;
        NotifyPuzzle8Pause8(false);
        SceneManager.LoadScene("настройки");
    }

    public void ExitToMenu()
    {
        if (this == null) return;

        string currentScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("PreviousScene", currentScene);
        NotifyPuzzle8Save8();

        Time.timeScale = 1f;
        isPaused = false;
        IsGamePaused = false;
        GameSession.returningFromSettings = false;

        PlayerPrefs.SetInt(Level7Quest.KeySavePref, 0);
        PlayerPrefs.DeleteKey("SavedGameRound");
        PlayerPrefs.Save();

        SceneManager.LoadScene("меню");
    }

    void OnDestroy()
    {
        IsGamePaused = false;
    }
}