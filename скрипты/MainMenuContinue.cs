using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuContinue : MonoBehaviour
{
    public string continueMapScene = "продолжить";

    public void OpenContinueMap()
    {
        if (!Application.CanStreamedLevelBeLoaded(continueMapScene))
        {
            Debug.LogError($"[MainMenuContinue] Сцена '{continueMapScene}' не в Build Settings!");
            return;
        }

        PlayerPrefs.SetString("PreviousScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(continueMapScene);
    }
}