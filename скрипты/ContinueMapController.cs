using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContinueMapController : MonoBehaviour
{
    [Header("Кнопки локаций (необязательно — можно оставить пустым)")]
    [SerializeField] private Button[] locationButtons;

    [Header("Настройки")]
    [SerializeField] private bool autoFindChildrenByName = true;
    [SerializeField] private bool overrideExistingOnClick = true;
    [SerializeField] private float lockedAlpha = 0.45f;

    private readonly Dictionary<int, Button> buttonByNumber = new Dictionary<int, Button>();

    private void Start()
    {
        BindButtons();
        RefreshButtons();
    }

    private void OnEnable()
    {
        RefreshButtons();
    }

    private void BindButtons()
    {
        buttonByNumber.Clear();

        if (locationButtons != null && locationButtons.Length > 0)
        {
            for (int i = 0; i < locationButtons.Length; i++)
            {
                Button btn = locationButtons[i];
                if (btn == null) continue;

                if (int.TryParse(btn.name.Trim(), out int num))
                    RegisterButton(num, btn);
            }
        }

        if (autoFindChildrenByName)
        {
            Transform[] all = GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                Transform child = all[i];
                if (child == null || child == transform) continue;

                string childName = child.name.Trim();
                if (!int.TryParse(childName, out int num)) continue;

                Button btn = child.GetComponent<Button>();
                if (btn == null)
                    btn = child.gameObject.AddComponent<Button>();

                RegisterButton(num, btn);
            }
        }
    }

    private void RegisterButton(int num, Button btn)
    {
        if (num <= 0 || btn == null) return;

        buttonByNumber[num] = btn;

        if (overrideExistingOnClick)
            btn.onClick.RemoveAllListeners();

        int captured = num;
        btn.onClick.AddListener(() =>
        {
            if (LocationSaveManager.Instance != null)
                LocationSaveManager.Instance.TryLoadLocation(captured);
            else
                Debug.LogWarning("LocationSaveManager не найден!");
        });
    }

    public void RefreshButtons()
    {
        foreach (var kv in buttonByNumber)
        {
            int num = kv.Key;
            Button btn = kv.Value;
            if (btn == null) continue;

            bool unlocked = LocationSaveManager.Instance != null &&
                            LocationSaveManager.Instance.IsLocationUnlocked(num);

            btn.interactable = unlocked;

            CanvasGroup cg = btn.GetComponent<CanvasGroup>();
            if (cg == null && lockedAlpha < 0.99f)
                cg = btn.gameObject.AddComponent<CanvasGroup>();

            if (cg != null)
                cg.alpha = unlocked ? 1f : lockedAlpha;
        }
    }
}