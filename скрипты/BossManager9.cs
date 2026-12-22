using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossManager9 : MonoBehaviour
{
    public static BossManager9 Instance { get; private set; }

    [Header("Проход / Дверь / Портал")]
    public GameObject passageObject;
    public GameObject[] disableOnVictory;
    public GameObject winUI;

    [Header("Задержка разблокировки игрока после победы")]
    public float unlockDelay = 0.8f;

    [Header("Для теста: показать дверь сразу при старте")]
    public bool debugShowDoorAtStart = false;

    private bool bossDefeated = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Если поле passageObject не назначено — ищем дверь автоматически
        if (passageObject == null)
        {
            BossDoor9 door = FindAnyObjectByType<BossDoor9>(FindObjectsInactive.Include);
            if (door != null) passageObject = door.gameObject;
        }

        if (passageObject != null)
        {
            passageObject.SetActive(debugShowDoorAtStart);
            if (debugShowDoorAtStart)
                ForceDoorVisible();
        }

        if (winUI != null)
            winUI.SetActive(false);
    }

    public void OnBossDefeated()
    {
        if (bossDefeated) return;
        bossDefeated = true;

        if (passageObject == null)
        {
            BossDoor9 door = FindAnyObjectByType<BossDoor9>(FindObjectsInactive.Include);
            if (door != null) passageObject = door.gameObject;
        }

        if (passageObject != null)
        {
            passageObject.SetActive(true);
            ForceDoorVisible();
        }

        if (disableOnVictory != null)
        {
            foreach (GameObject obj in disableOnVictory)
                if (obj != null) obj.SetActive(false);
        }

        if (winUI != null)
            winUI.SetActive(true);

        StartCoroutine(UnlockPlayerDelayed());
    }

    void ForceDoorVisible()
    {
        if (passageObject == null) return;
        BossDoor9 door = passageObject.GetComponentInChildren<BossDoor9>(true);
        if (door != null)
            door.EnsureVisibleAndSetup();
    }

    IEnumerator UnlockPlayerDelayed()
    {
        yield return new WaitForSeconds(unlockDelay);

        Player9Controller player = FindAnyObjectByType<Player9Controller>();
        if (player != null)
            player.SetCutsceneLock(false);
    }

    public void OnPlayerDied()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}