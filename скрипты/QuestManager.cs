using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // ОБЯЗАТЕЛЬНО для определения текущей сцены

public class QuestManager : MonoBehaviour
{
    [Header("UI Элементы")]
    public GameObject questPanel;
    public TextMeshProUGUI questListText;

    private bool isQuestOpen = false;

    void Start()
    {
        if (questPanel != null) questPanel.SetActive(false);
        UpdateQuestUI();
    }

    void Update()
    {
        // Открытие на клавишу Tab
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleQuestPanel();
        }

        // Постоянно обновляем текст, чтобы квесты менялись в реальном времени
        UpdateQuestUI();
    }

    public void ToggleQuestPanel()
    {
        isQuestOpen = !isQuestOpen;
        questPanel.SetActive(isQuestOpen);
    }

    void UpdateQuestUI()
    {
        if (questListText == null) return;

        string text = "";

        // Узнаем, в какой сцене мы сейчас находимся
        string currentScene = SceneManager.GetActiveScene().name;

        // ==========================================
        // ЛОКАЦИЯ 1: ДОЛОК 1
        // ==========================================
        if (currentScene == "долок1")
        {
            // Если первая игра пройдена (ключ получен)
            if (PlayerPrefs.GetInt("GameCompleted", 0) == 1)
            {
                text += "<color=green><s>1. Войти в Старый лямус и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси к следующей цели</color>\n"; // Появляется второе задание
            }
            else
            {
                text += "<color=white>1. Войти в Старый лямус и найти ключ</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 2: ДОЛОК 2
        // ==========================================
        else if (currentScene == "долок2")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game2Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в дом купца Крейцера и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в дом купца Крейцера и найти ключ</color>\n\n";
            }
        }

        // ==========================================
        // ЛОКАЦИЯ 3: ДОЛОК 3
        // ==========================================
        else if (currentScene == "долок3")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game3Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в дом Муравьева и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в дом Муравьева и найти ключ</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 4: ДОЛОК 4
        // ==========================================
        else if (currentScene == "долок4")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game4Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в большую хоральную синагогу и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в большую хоральную синагогу и найти ключ</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 5: ДОЛОК 5
        // ==========================================
        else if (currentScene == "долок5")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game5Completed", 0) == 1)
            {
                text += "<color=green><s>1. изучите табличку на памятнике Фара витовта</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. изучите табличку на памятнике Фара витовта</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 6: ДОЛОК 6
        // ==========================================
        else if (currentScene == "долок6")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game6Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в доходный дом романа и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в доходный дом романа и найти ключ</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 7: ДОЛОК 7
        // ==========================================
        else if (currentScene == "долок7")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game7Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в \"дом со львами\" и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в \"дом со львами\" и найти ключ</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 8: ДОЛОК 8
        // ==========================================
        else if (currentScene == "долок8")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game8Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в лютеранскую кирху и найти ключ</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в лютеранскую кирху и найти ключ</color>\n\n";
            }
        }
        // ==========================================
        // ЛОКАЦИЯ 9: ДОЛОК 9
        // ==========================================
        else if (currentScene == "долок9")
        {
            // Если вторая игра пройдена
            if (PlayerPrefs.GetInt("Game9Completed", 0) == 1)
            {
                text += "<color=green><s>1. Войти в парк жилибера и закончить путешествие</s> [Выполнено]</color>\n\n";
                text += "<color=yellow>2. Уехать на такси</color>\n";
            }
            else
            {
                text += "<color=white>1. Войти в парк жилибера и закончить путешествие</color>\n\n";
            }
        }
        questListText.text = text;
    }
}