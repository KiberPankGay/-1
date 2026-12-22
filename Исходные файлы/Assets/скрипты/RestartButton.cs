using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    public void RestartLevel()
    {
        // Включаем время (если были на паузе)
        Time.timeScale = 1f;

        // Сбрасываем флаги и ключи
        GameSession.returningFromSettings = false;
        PlayerPrefs.DeleteKey("HasKey");
        PlayerPrefs.Save();

        // ВЫЗЫВАЕМ ПЕРЕЗАГРУЗКУ С ЗАДЕРЖКОЙ (0.1 сек), ЧТОБЫ КНОПКА УСПЕЛА ОТПУСТИТЬСЯ
        Invoke("LoadSceneDelayed", 0.1f);
    }

    private void LoadSceneDelayed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}