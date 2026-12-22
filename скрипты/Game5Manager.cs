using UnityEngine;
using UnityEngine.SceneManagement;

public class Game5Manager : MonoBehaviour
{
    public static Game5Manager Instance;
    public string returnSceneName = "долок5";

    public int keysCollected = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddKey()
    {
        keysCollected++;
        PlayerPrefs.SetInt("HasKey5", 1);
        PlayerPrefs.Save();
        Debug.Log($"Ключей собрано: {keysCollected}");
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToPreviousLocation()
    {
        // Сохраняем, что игра 5 пройдена
        PlayerPrefs.SetInt("Game5Completed", 1);
        PlayerPrefs.SetString("PreviousScene", returnSceneName);
        PlayerPrefs.Save();

        // Включаем восстановление позиции в долок5
        GameSession.returningFromSettings = true;

        SceneManager.LoadScene(returnSceneName);
    }
}