using UnityEngine;
using TMPro;

public class BossTimerUI9 : MonoBehaviour
{
    [Header("UI текст таймера")]
    public TMP_Text timerText;

    [Header("Босс (если пусто — найдётся сам)")]
    public BossClock9 boss;

    [Header("Настройки отображения")]
    public bool countUp = true;          // true = сколько продержались (0 -> 60), false = сколько осталось (60 -> 0)
    public bool showTotal = true;        // показывать "15 / 60" вместо просто "15"
    public string format = "{0:0} / {1:0}";

    private float localElapsed = 0f;
    private float localTotal = 60f;

    void Awake()
    {
        if (timerText == null)
            timerText = GetComponent<TMP_Text>();

        if (timerText == null)
        {
            GameObject obj = GameObject.Find("таймер");
            if (obj != null) timerText = obj.GetComponent<TMP_Text>();
        }
    }

    void Start()
    {
        if (boss == null)
            boss = FindAnyObjectByType<BossClock9>();

        if (boss != null)
            localTotal = boss.survivalDuration;

        UpdateText();
    }

    void Update()
    {
        if (boss == null)
            boss = FindAnyObjectByType<BossClock9>();

        float elapsed;
        float total;

        if (boss != null)
        {
            total = boss.survivalDuration;
            elapsed = boss.SurvivedTime; // уже ограничено от 0 до survivalDuration
        }
        else
        {
            total = localTotal;
            // Свой таймер, если босса на сцене нет
            if (Time.timeScale > 0f && localElapsed < localTotal)
                localElapsed += Time.deltaTime;
            elapsed = Mathf.Clamp(localElapsed, 0f, localTotal);
        }

        float value = countUp ? elapsed : Mathf.Max(0f, total - elapsed);
        Display(value, total);
    }

    void UpdateText()
    {
        float total = boss != null ? boss.survivalDuration : localTotal;
        float elapsed = boss != null ? boss.SurvivedTime : 0f;
        float value = countUp ? elapsed : Mathf.Max(0f, total - elapsed);
        Display(value, total);
    }

    void Display(float value, float total)
    {
        if (timerText == null) return;

        if (showTotal)
            timerText.text = string.Format(format, value, total);
        else
            timerText.text = Mathf.CeilToInt(value).ToString();
    }
}