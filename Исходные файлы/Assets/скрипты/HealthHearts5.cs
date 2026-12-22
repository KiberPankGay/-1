using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthHearts5 : MonoBehaviour
{
    [Header("Сердечки (слева направо)")]
    public Image[] hearts;

    [Header("Мерцание при уроне")]
    public float flickerDuration = 0.6f;   // сколько мерцает перед исчезновением
    public float flickerInterval = 0.08f;  // скорость мигания

    private int currentHits = 0;

    void Start()
    {
        ResetHearts();
    }

    public void ResetHearts()
    {
        currentHits = 0;
        StopAllCoroutines();

        if (hearts == null) return;
        foreach (Image heart in hearts)
        {
            if (heart != null)
            {
                heart.enabled = true;
                Color c = heart.color;
                c.a = 1f;
                heart.color = c;
            }
        }
    }

    // Вызывается игроком при получении урона
    public void OnDamage(int totalHits)
    {
        currentHits = totalHits;
        if (hearts == null || hearts.Length == 0) return;

        // Определяем, какое сердечко пропадает (справа налево)
        int index = hearts.Length - currentHits;
        if (index < 0 || index >= hearts.Length) return;

        Image heart = hearts[index];
        if (heart != null && heart.enabled)
            StartCoroutine(FlickerAndDisable(heart));
    }

    IEnumerator FlickerAndDisable(Image heart)
    {
        float elapsed = 0f;
        bool visible = true;

        while (elapsed < flickerDuration)
        {
            heart.enabled = visible;
            visible = !visible;

            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;
        }

        heart.enabled = false;
    }
}