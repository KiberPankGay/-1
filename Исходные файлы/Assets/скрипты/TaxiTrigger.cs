using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class TaxiTrigger : MonoBehaviour
{
    public TextMeshProUGUI hintText;

    [Header("Название новой сцены (Куда едем ПОСЛЕ журнала)")]
    public string nextSceneName = "долок2";

    private bool isPlayerInside = false;
    private int currentLevelIndex = 0;

    void Start()
    {
        if (hintText != null) hintText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isPlayerInside)
        {
            string currentScene = SceneManager.GetActiveScene().name; // например "долок1"

            // Вытаскиваем цифру из названия сцены (долок1 -> 1)
            string numberStr = System.Text.RegularExpressions.Regex.Replace(currentScene, "[^0-9]", "");
            int levelNum = 1;
            if (!string.IsNullOrEmpty(numberStr)) int.TryParse(numberStr, out levelNum);

            currentLevelIndex = levelNum - 1; // Индекс для журнала (0 - долок1, 1 - долок2)

            // Проверяем, пройдена ли игра. (Для 1 уровня ключ "GameCompleted", для остальных "Game2Completed", "Game3Completed"...)
            string saveKey = (levelNum == 1) ? "GameCompleted" : "Game" + levelNum + "Completed";
            bool canLeave = PlayerPrefs.GetInt(saveKey, 0) == 1;

            if (canLeave)
            {
                if (hintText != null)
                {
                    hintText.text = "Нажмите E чтобы уехать";
                    hintText.gameObject.SetActive(true);
                }

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    // Обновляем прогресс журнала
                    if (currentLevelIndex + 1 > GameSession.unlockedPagesCount)
                        GameSession.unlockedPagesCount = currentLevelIndex + 1;

                    // Сохраняем данные для возврата
                    PlayerPrefs.SetString("JournalReturnScene", nextSceneName);
                    PlayerPrefs.Save();

                    // Запускаем ТАКСИ
                    if (TaxiTransitionManager.Instance != null)
                        TaxiTransitionManager.Instance.StartTransition("журнал");
                    else
                        SceneManager.LoadScene("журнал");
                }
            }
            else
            {
                if (hintText != null)
                {
                    hintText.text = "нажмите Tab чтобы узнать задание";
                    hintText.gameObject.SetActive(true);
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            if (hintText != null) hintText.gameObject.SetActive(false);
        }
    }
}