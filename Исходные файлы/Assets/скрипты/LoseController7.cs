using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class LoseController7 : MonoBehaviour
{
    public static LoseController7 Instance;

    [Header("UI элементы")]
    public GameObject losePanel;
    public GameObject loseTextObject;
    public GameObject restartButton;

    [Header("Текст")]
    public TMP_Text loseText;
    public Text legacyLoseText;
    public string loseMessage = "Вы проиграли";

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        HideLose();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ShowLose()
    {
        if (loseText != null)
            loseText.text = loseMessage;

        if (legacyLoseText != null)
            legacyLoseText.text = loseMessage;

        if (losePanel != null)
            losePanel.SetActive(true);

        if (loseTextObject != null)
            loseTextObject.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);
    }

    public void HideLose()
    {
        if (losePanel != null)
            losePanel.SetActive(false);

        if (loseTextObject != null)
            loseTextObject.SetActive(false);

        if (restartButton != null)
            restartButton.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Рестарт уровня — ключ снова на месте
        PlayerPrefs.SetInt(Level7Quest.KeySavePref, 0);
        PlayerPrefs.Save();

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.IsValid() && activeScene.buildIndex >= 0)
            SceneManager.LoadScene(activeScene.buildIndex);
    }
}