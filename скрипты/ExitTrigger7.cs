using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTrigger7 : MonoBehaviour
{
    [Header("Настройки перехода")]
    public string sceneToLoad = "долок7";
    public bool requireKey = true;

    [Header("Если без триггера (по расстоянию)")]
    public bool useDistanceInsteadOfTrigger = false;
    public Transform player;
    public float triggerDistance = 1.2f;

    private bool loaded = false;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("игрок");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (!useDistanceInsteadOfTrigger || loaded || player == null) return;

        if (Vector2.Distance(transform.position, player.position) <= triggerDistance)
            TryExit();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (useDistanceInsteadOfTrigger || loaded || other == null) return;

        PlayerMovement pm = other.GetComponentInParent<PlayerMovement>();
        if (pm != null && !pm.isCaught)
            TryExit();
    }

    private bool HasKey()
    {
        if (Level7Quest.Instance != null && Level7Quest.Instance.keyPicked)
            return true;

        return PlayerPrefs.GetInt(Level7Quest.KeySavePref, 0) == 1 ||
               PlayerPrefs.GetInt("HasKey7", 0) == 1;
    }

    private void RestoreGame7ReturnPoint()
    {
        // Берём точку, сохранённую перед входом в игра7 из долок7
        if (PlayerPrefs.HasKey("Game7ReturnX") && PlayerPrefs.HasKey("Game7ReturnY"))
        {
            PlayerPrefs.SetFloat("PlayerX", PlayerPrefs.GetFloat("Game7ReturnX"));
            PlayerPrefs.SetFloat("PlayerY", PlayerPrefs.GetFloat("Game7ReturnY"));
            PlayerPrefs.SetFloat("PlayerZ", PlayerPrefs.GetFloat("Game7ReturnZ", 0f));
        }
    }

    private void TryExit()
    {
        if (loaded) return;

        if (requireKey && !HasKey())
        {
            Debug.Log("Сначала забери ключ!");
            return;
        }

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogError("ExitTrigger7: не указано имя сцены!");
            return;
        }

        loaded = true;

        PlayerPrefs.SetInt("Game7Completed", 1);
        PlayerPrefs.DeleteKey(Level7Quest.KeySavePref);
        PlayerPrefs.DeleteKey("HasKey7");

        // Возвращаем сохранённую точку входа в долок7
        RestoreGame7ReturnPoint();

        // Говорим PlayerMovement в долок7 телепортироваться в PlayerX/Y/Z
        GameSession.returningFromSettings = true;
        PlayerPrefs.SetString("PreviousScene", sceneToLoad);
        PlayerPrefs.Save();

        PauseMenu.IsGamePaused = false;
        Time.timeScale = 1f;

        Debug.Log("Уровень 7 пройден! Возврат в точку входа: " + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);
    }
}