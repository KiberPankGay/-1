using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class BookController : MonoBehaviour
{
    [Header("Страницы UI")]
    public Image leftPageImage;
    public Image rightPageImage;

    [Header("Пустые страницы (Заглушки)")]
    public Sprite emptyLeftPage;
    public Sprite emptyRightPage;

    [Header("Перелистывающиеся листы (Картинки)")]
    public Image flipPageForward;
    public Image flipPageBackward;

    [Header("Аниматоры листов")]
    public Animator animatorForward;
    public Animator animatorBackward;

    [Header("Время ОДНОЙ половины переворота (в секундах)")]
    [Tooltip("Например, если анимация 0-15 кадров длится 0.5 сек, впиши сюда 0.5")]
    public float halfFlipDuration = 0.5f;

    [Header("Кнопки управления")]
    public Button nextButton;
    public Button prevButton;

    [Header("Звук перелистывания")]
    public AudioSource audioSource;
    public AudioClip pageFlipSound;

    [Header("Страницы (Спрайты)")]
    public List<Sprite> leftPages;
    public List<Sprite> rightPages;

    private int currentIndex = 0;
    private bool isFlipping = false;

    void Start()
    {
        if (leftPageImage == null) { this.enabled = false; return; }

        if (nextButton != null) nextButton.onClick.AddListener(StartFlipForward);
        if (prevButton != null) prevButton.onClick.AddListener(StartFlipBackward);

        if (flipPageForward != null) flipPageForward.gameObject.SetActive(false);
        if (flipPageBackward != null) flipPageBackward.gameObject.SetActive(false);

        string returnScene = PlayerPrefs.GetString("JournalReturnScene", "меню");
        if (returnScene == "меню") currentIndex = 0;
        else currentIndex = Mathf.Max(0, GameSession.unlockedPagesCount - 1);

        UpdatePageVisuals();
    }

    private void UpdatePageVisuals()
    {
        if (leftPageImage == null || rightPageImage == null) return;
        leftPageImage.sprite = GetLeftPage(currentIndex);
        rightPageImage.sprite = GetRightPage(currentIndex);
    }

    private Sprite GetLeftPage(int index)
    {
        if (leftPages == null || index < 0 || index >= leftPages.Count) return emptyLeftPage;
        return index < GameSession.unlockedPagesCount ? leftPages[index] : emptyLeftPage;
    }

    private Sprite GetRightPage(int index)
    {
        if (rightPages == null || index < 0 || index >= rightPages.Count) return emptyRightPage;
        return index < GameSession.unlockedPagesCount ? rightPages[index] : emptyRightPage;
    }

    public void StartFlipForward()
    {
        if (isFlipping || currentIndex >= leftPages.Count - 1) return;
        isFlipping = true;
        PlaySound();

        // 1. Анимируемый лист берет ТЕКУЩУЮ правую страницу
        if (flipPageForward != null)
        {
            flipPageForward.gameObject.SetActive(true);
            flipPageForward.sprite = GetRightPage(currentIndex);
        }
        if (flipPageBackward != null) flipPageBackward.gameObject.SetActive(false);

        // 2. Меняем ТОЛЬКО правую страницу на следующую (под первым объектом анимации)
        if (rightPageImage != null) rightPageImage.sprite = GetRightPage(currentIndex + 1);

        // 3. Запускаем первую половину
        if (animatorForward != null) animatorForward.Play("Flip_Forward", 0, 0f);

        StartCoroutine(FlipSequence(true));
    }

    public void StartFlipBackward()
    {
        if (isFlipping || currentIndex <= 0) return;
        isFlipping = true;
        PlaySound();

        // 1. Анимируемый лист берет ТЕКУЩУЮ левую страницу
        if (flipPageBackward != null)
        {
            flipPageBackward.gameObject.SetActive(true);
            flipPageBackward.sprite = GetLeftPage(currentIndex);
        }
        if (flipPageForward != null) flipPageForward.gameObject.SetActive(false);

        // 2. Меняем ТОЛЬКО левую страницу на предыдущую (под первым объектом анимации)
        if (leftPageImage != null) leftPageImage.sprite = GetLeftPage(currentIndex - 1);

        // 3. Запускаем первую половину
        if (animatorBackward != null) animatorBackward.Play("Flip_Backward", 0, 0f);

        StartCoroutine(FlipSequence(false));
    }

    private IEnumerator FlipSequence(bool isNext)
    {
        // Ждем первую половину (0 -> 15)
        yield return new WaitForSeconds(halfFlipDuration);

        // СЕРЕДИНА (15 кадр)
        if (isNext)
        {
            if (flipPageForward != null) flipPageForward.gameObject.SetActive(false);
            if (flipPageBackward != null)
            {
                flipPageBackward.gameObject.SetActive(true);
                // Лист-задняя часть несет НОВУЮ левую страницу
                flipPageBackward.sprite = GetLeftPage(currentIndex + 1);
            }

            if (animatorBackward != null) animatorBackward.Play("Flip_Backward", 0, 0.5f);
        }
        else
        {
            if (flipPageBackward != null) flipPageBackward.gameObject.SetActive(false);
            if (flipPageForward != null)
            {
                flipPageForward.gameObject.SetActive(true);
                // Лист-задняя часть несет НОВУЮ правую страницу
                flipPageForward.sprite = GetRightPage(currentIndex - 1);
            }

            if (animatorForward != null) animatorForward.Play("Flip_Forward", 0, 0.5f);
        }

        // Ждем вторую половину (15 -> 30)
        yield return new WaitForSeconds(halfFlipDuration);

        if (flipPageForward != null) flipPageForward.gameObject.SetActive(false);
        if (flipPageBackward != null) flipPageBackward.gameObject.SetActive(false);

        // КОНЕЦ: меняем вторую страницу и обновляем индекс
        if (isNext)
        {
            currentIndex++;
            if (leftPageImage != null) leftPageImage.sprite = GetLeftPage(currentIndex); // Левая меняется в конце
        }
        else
        {
            currentIndex--;
            if (rightPageImage != null) rightPageImage.sprite = GetRightPage(currentIndex); // Правая меняется в конце
        }

        isFlipping = false;
    }

    private void PlaySound()
    {
        if (audioSource != null && pageFlipSound != null)
        {
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100f) / 100f;
            audioSource.PlayOneShot(pageFlipSound, sfxVolume);
        }
    }

    // ЗАГЛУШКИ (Для совместимости со старыми событиями)
    public void Event_FlipForwardMidpoint() { }
    public void Event_FlipBackwardMidpoint() { }
    public void Event_FlipEnd() { }
}