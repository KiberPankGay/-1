using UnityEngine;
using DG.Tweening;

public class WordListController : MonoBehaviour
{
    public RectTransform panel;
    public float hiddenX = -300f;
    public float shownX = 200f;
    public float animationDuration = 0.3f;
    public MouseCameraFollow mouseFollow;

    private bool isOpen = false;

    void Start()
    {
        if (panel != null)
            panel.anchoredPosition = new Vector2(hiddenX, panel.anchoredPosition.y);
    }

    void Update()
    {
        // На паузе Tab не открывает и не закрывает список
        if (PauseMenu.IsGamePaused || Time.timeScale <= 0f)
            return;

        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleList();
    }

    public void ToggleList()
    {
        if (PauseMenu.IsGamePaused || Time.timeScale <= 0f)
            return;

        isOpen = !isOpen;
        if (panel != null)
        {
            float targetX = isOpen ? shownX : hiddenX;
            panel.DOAnchorPosX(targetX, animationDuration).SetEase(Ease.OutBack);
        }
        if (mouseFollow != null)
            mouseFollow.SetListOpen(isOpen);
    }
}