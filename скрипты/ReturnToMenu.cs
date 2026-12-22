using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    // Точное имя сцены из вашего списка Build Profiles
    public string menuSceneName = "сцены/меню";

    public void GoToMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}