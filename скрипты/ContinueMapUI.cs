using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ContinueMapUI : MonoBehaviour
{
    [Header("Кнопки уровней 1..9 (по порядку)")]
    public Button[] levelButtons = new Button[9];

    [Header("Кнопка Назад")]
    public Button backButton;
    public string menuSceneName = "меню";

    [Header("Кнопки слотов 0..2")]
    public Button[] slotButtons = new Button[3];
    public Text activeSlotText;

    private bool isTransitioning = false;

    private void Start()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("[ContinueMapUI] На сцене нет SaveManager!");
            return;
        }

        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                int levelNumber = i + 1;
                Button btn = levelButtons[i];
                if (btn == null || btn.gameObject == null) continue;

                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnLevelClicked(levelNumber));
            }
        }

        if (slotButtons != null)
        {
            for (int i = 0; i < slotButtons.Length; i++)
            {
                int slot = i;
                Button btn = slotButtons[i];
                if (btn == null || btn.gameObject == null) continue;

                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnSlotClicked(slot));
            }
        }

        if (backButton != null && backButton.gameObject != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackClicked);
        }

        RefreshUI();
    }

    private void OnSlotClicked(int slot)
    {
        if (isTransitioning || this == null || !gameObject.activeInHierarchy) return;
        if (SaveManager.Instance == null) return;

        SaveManager.Instance.LoadSlot(slot);
        RefreshUI();
    }

    private void OnLevelClicked(int levelNumber)
    {
        if (isTransitioning || this == null || !gameObject.activeInHierarchy) return;
        if (SaveManager.Instance == null) return;
        if (!SaveManager.Instance.IsLevelUnlocked(levelNumber)) return;

        isTransitioning = true;
        SaveManager.Instance.StartLevel(levelNumber);
    }

    private void OnBackClicked()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    public void RefreshUI()
    {
        if (this == null || gameObject == null || !gameObject.activeInHierarchy) return;
        var sm = SaveManager.Instance;
        if (sm == null) return;

        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                int levelNumber = i + 1;
                Button btn = levelButtons[i];
                if (btn == null || btn.gameObject == null) continue;

                bool unlocked = sm.IsLevelUnlocked(levelNumber);
                btn.interactable = unlocked;

                Image img = btn.GetComponent<Image>();
                if (img != null && img.gameObject != null)
                    img.color = unlocked ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            }
        }

        if (activeSlotText != null && activeSlotText.gameObject != null)
            activeSlotText.text = $"Слот: {sm.activeSlot + 1}";
    }
}