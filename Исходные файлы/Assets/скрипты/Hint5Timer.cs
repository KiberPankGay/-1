using System.Collections;
using UnityEngine;

public class Hint5Timer : MonoBehaviour
{
    [Header("Тайминг")]
    public float showSeconds = 8f;   // сколько висит до начала затухания
    public float fadeSeconds = 1.5f; // сколько плавно гаснет

    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        // Ждём, пока текст висит
        yield return new WaitForSeconds(showSeconds);

        // Плавно гасим только этот объект (текст)
        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeSeconds);
            yield return null;
        }

        canvasGroup.alpha = 0f;

        // Выключаем ТОЛЬКО объект текста, не Canvas и не сердечки
        gameObject.SetActive(false);
    }
}