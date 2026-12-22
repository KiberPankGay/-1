using UnityEngine;

public class PageFlipReceiver : MonoBehaviour
{
    private BookController bookController;

    void Awake()
    {
        // Ищем главный скрипт книги на родительском объекте
        bookController = GetComponentInParent<BookController>();
    }

    // Этот метод выберешь в Animation Event для листа ВПЕРЕД
    public void Event_FlipForwardMidpoint()
    {
        if (bookController != null) bookController.Event_FlipForwardMidpoint();
    }

    // Этот метод выберешь в Animation Event для листа НАЗАД
    public void Event_FlipBackwardMidpoint()
    {
        if (bookController != null) bookController.Event_FlipBackwardMidpoint();
    }

    // Этот метод выберешь в конце любой анимации
    public void Event_FlipEnd()
    {
        if (bookController != null) bookController.Event_FlipEnd();
    }
}