using UnityEngine;
using System.Collections;

public class LionTrap : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public GameObject alertMark;

    [Header("Позиция / Следование")]
    public float hideOffsetY = 3f;
    public float followDistanceX = 4f;
    public float followSpeedX = 3f;

    [Header("Тайминги (сек)")]
    public float hiddenDuration = 3f;
    public float warningDuration = 1f;
    public float visibleDuration = 2f;
    public float moveSpeed = 5f;

    private float homeX, homeY, downY;
    private bool isThreatening = false;

    private float lastPlayerX;
    private float playerDirX = 1f;

    private float alertOffsetX;
    private float alertHomeY;
    private bool hasAlertOffset = false;

    private PlayerMovement playerMovement;
    private Coroutine cycleRoutine;

    void Awake()
    {
        // Запоминаем исходные координаты льва из сцены ДО любых смещений
        homeX = transform.position.x;
        homeY = transform.position.y;
        downY = homeY - hideOffsetY;

        if (alertMark != null)
        {
            alertHomeY = alertMark.transform.position.y;
            alertOffsetX = alertMark.transform.position.x - homeX;
            hasAlertOffset = true;
        }
    }

    void Start()
    {
        ResetTrapToBeginning();
    }

    void OnDestroy()
    {
        if (cycleRoutine != null)
        {
            StopCoroutine(cycleRoutine);
            cycleRoutine = null;
        }
    }

    // Полный сброс льва в начальное состояние
    public void ResetTrapToBeginning()
    {
        if (cycleRoutine != null)
        {
            StopCoroutine(cycleRoutine);
            cycleRoutine = null;
        }

        // Сбрасываем статический счётчик укрытий, чтобы не «залип»
        CoverZone.ResetStatics();

        // Ищем игрока, если ссылка не назначена
        if (player == null)
        {
            GameObject p = GameObject.Find("игрок");
            if (p != null) player = p.transform;
        }

        if (player != null)
        {
            playerMovement = player.GetComponent<PlayerMovement>();
            lastPlayerX = player.position.x;
            playerDirX = player.position.x >= homeX ? 1f : -1f;
        }
        else
        {
            playerMovement = null;
            lastPlayerX = homeX;
            playerDirX = 1f;
        }

        // Ставим льва на исходную X и уводим вниз
        transform.position = new Vector3(homeX, downY, transform.position.z);

        // Сбрасываем AlertMark
        if (alertMark != null)
        {
            if (!hasAlertOffset)
            {
                alertHomeY = alertMark.transform.position.y;
                alertOffsetX = alertMark.transform.position.x - homeX;
                hasAlertOffset = true;
            }

            alertMark.transform.position = new Vector3(
                homeX + alertOffsetX,
                alertHomeY,
                alertMark.transform.position.z
            );
            alertMark.SetActive(false);
        }

        isThreatening = false;
        cycleRoutine = StartCoroutine(Cycle());
    }

    void Update()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("игрок");
            if (p != null) player = p.transform;
            else return;
        }

        if (playerMovement == null)
            playerMovement = player.GetComponent<PlayerMovement>();

        // Слежение по X строго позади игрока
        float dx = player.position.x - lastPlayerX;
        if (Mathf.Abs(dx) > 0.0001f)
            playerDirX = Mathf.Sign(dx);
        lastPlayerX = player.position.x;

        float targetX = player.position.x - playerDirX * followDistanceX;
        float newX = Mathf.MoveTowards(transform.position.x, targetX, followSpeedX * Time.deltaTime);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // AlertMark всегда над львом по X и на своей высоте
        if (alertMark != null)
        {
            float offsetX = hasAlertOffset ? alertOffsetX : 0f;
            alertMark.transform.position = new Vector3(
                transform.position.x + offsetX,
                alertHomeY,
                alertMark.transform.position.z
            );
        }

        if (isThreatening)
            CheckThreat();
    }

    IEnumerator Cycle()
    {
        while (true)
        {
            if (this == null) yield break;

            // 1. Лев внизу, тишина, "!" выключен
            isThreatening = false;
            if (alertMark != null) alertMark.SetActive(false);
            yield return new WaitForSeconds(hiddenDuration);

            if (this == null) yield break;

            // 2. Появляется "!" — предупреждение
            if (alertMark != null) alertMark.SetActive(true);
            yield return new WaitForSeconds(warningDuration);

            if (this == null) yield break;

            // 3. Лев поднимается на homeY (X уже следует за игроком)
            isThreatening = true;
            yield return MoveY(downY, homeY);

            if (this == null) yield break;

            // 4. Лев стоит сверху visibleDuration
            yield return new WaitForSeconds(visibleDuration);

            if (this == null) yield break;

            // 5. Лев уходит вниз, "!" пропадает
            isThreatening = false;
            if (alertMark != null) alertMark.SetActive(false);
            yield return MoveY(homeY, downY);
        }
    }

    IEnumerator MoveY(float fromY, float toY)
    {
        float t = 0f;
        while (t < 1f)
        {
            if (this == null) yield break;

            t += Time.deltaTime * moveSpeed;
            float y = Mathf.Lerp(fromY, toY, Mathf.Clamp01(t));
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
            yield return null;
        }

        if (this != null)
            transform.position = new Vector3(transform.position.x, toY, transform.position.z);
    }

    void CheckThreat()
    {
        if (player == null) return;
        if (CoverZone.IsPlayerHidden) return;

        if (playerMovement != null && !playerMovement.isCaught)
            playerMovement.CatchPlayer();
    }
}