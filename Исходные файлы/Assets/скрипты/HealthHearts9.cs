using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthHearts9 : MonoBehaviour
{
    [Header("Сердечки (слева направо)")]
    public Image[] hearts;

    [Header("Спрайты")]
    public Sprite fullHeart;
    public Sprite emptyHeart; // Если пусто — сердце полностью исчезнет

    [Header("Анимация потери сердца")]
    public float blinkDuration = 0.8f;   // Сколько секунд мигает
    public float blinkInterval = 0.1f;   // Интервал между вспышками

    private int currentHearts;
    private Coroutine[] blinkCoroutines;

    void Awake()
    {
        if (hearts != null)
        {
            blinkCoroutines = new Coroutine[hearts.Length];
            currentHearts = hearts.Length;
        }
    }

    public void ResetHearts()
    {
        if (hearts == null) return;

        currentHearts = hearts.Length;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;

            if (blinkCoroutines != null && blinkCoroutines[i] != null)
            {
                StopCoroutine(blinkCoroutines[i]);
                blinkCoroutines[i] = null;
            }

            hearts[i].sprite = fullHeart;
            hearts[i].enabled = true;

            Color c = hearts[i].color;
            c.a = 1f;
            hearts[i].color = c;
        }
    }

    public void OnDamage(int hits)
    {
        if (hearts == null) return;

        // Сколько сердец должно остаться
        int targetHearts = Mathf.Max(0, hearts.Length - hits);

        // Сколько сердец теряется за этот вызов
        int toRemove = currentHearts - targetHearts;

        for (int i = 0; i < toRemove; i++)
        {
            int index = currentHearts - 1 - i;
            if (index < 0 || index >= hearts.Length) break;
            if (hearts[index] == null) continue;

            if (blinkCoroutines != null)
            {
                if (blinkCoroutines[index] != null)
                    StopCoroutine(blinkCoroutines[index]);

                blinkCoroutines[index] = StartCoroutine(BlinkAndDisappear(hearts[index]));
            }
            else
            {
                // Если массив корутин ещё не создан — на всякий случай
                StartCoroutine(BlinkAndDisappear(hearts[index]));
            }
        }

        currentHearts = targetHearts;
    }

    IEnumerator BlinkAndDisappear(Image heart)
    {
        float elapsed = 0f;
        bool visible = true;

        // Мигание
        while (elapsed < blinkDuration)
        {
            visible = !visible;
            heart.enabled = visible;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // После мигания — исчезает
        if (emptyHeart != null)
        {
            heart.enabled = true;
            heart.sprite = emptyHeart;
            Color c = heart.color;
            c.a = 1f;
            heart.color = c;
        }
        else
        {
            heart.enabled = false;
        }
    }
}