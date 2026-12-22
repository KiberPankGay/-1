using UnityEngine;
using UnityEngine.UI; // Обязательно для использования типа Text
using TMPro;          // Если вы используете TextMeshProUGUI

public class HintController : MonoBehaviour
{
    public float displayDuration = 3f;
    private float timer = 0f;
    private TextMeshProUGUI textComponent;

    void Start()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        if (textComponent == null)
        {
            // Если компонент TextMeshProUGUI не найден,
            // пробуем получить обычный Text (он требует using UnityEngine.UI)
            var legacyText = GetComponent<Text>();
            if (legacyText != null)
            {
                // Если у вас используется обычный Text, можно работать с ним
                // Например, отключить его через 10 секунд:
                Invoke(nameof(HideLegacyText), displayDuration);
            }
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= displayDuration)
        {
            if (textComponent != null)
                textComponent.enabled = false; // или gameObject.SetActive(false)
        }
    }

    void HideLegacyText()
    {
        var legacyText = GetComponent<Text>();
        if (legacyText != null)
            legacyText.enabled = false;
    }
}