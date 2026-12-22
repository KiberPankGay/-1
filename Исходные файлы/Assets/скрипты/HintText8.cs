using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class HintText8 : MonoBehaviour
{
    [Header("Ссылка на текст 8")]
    public TMP_Text hintText8;

    [Header("Стартовая подсказка на 5 секунд 8")]
    public float introDuration8 = 5f;
    public string introMessage8 = "Сопоставь все лучи с алтарем\nЕ - двигать лучи у зеркала";

    [Header("Сообщения 8")]
    public string timeoutMessage8 = "Время вышло";
    public string pickupMessage8 = "Е - взять";

    private float introLeft8 = 0f;
    private bool introActive8 = false;
    private bool timeoutActive8 = false;
    private bool pickupActive8 = false;

    private void Awake()
    {
        if (hintText8 == null)
            hintText8 = GetComponent<TMP_Text>();

        if (hintText8 == null)
        {
            Transform t8 = FindTransform8("Text (TMP)");
            if (t8 == null) t8 = FindTransform8("текст");
            if (t8 == null) t8 = FindTransform8("результат8");
            if (t8 != null) hintText8 = t8.GetComponent<TMP_Text>();
        }

        FixCanvas8();
    }

    private void Start()
    {
        if (hintText8 == null) return;

        string scene8 = SceneManager.GetActiveScene().name;
        bool restored8 = scene8 == "игра8" && PlayerPrefs.GetInt("Game8StateSaved", 0) == 1;

        if (restored8)
            return;

        ShowIntro8();
    }

    private void FixCanvas8()
    {
        if (hintText8 == null) return;

        Canvas canvas8 = Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
        if (canvas8 == null) return;

        canvas8.gameObject.SetActive(true);

        Transform p8 = hintText8.transform.parent;
        while (p8 != null)
        {
            string n8 = p8.name;
            if (!string.IsNullOrEmpty(n8) && n8.ToLower().Contains("pausemenu"))
            {
                hintText8.transform.SetParent(canvas8.transform, false);
                break;
            }
            p8 = p8.parent;
        }
    }

    private Transform FindTransform8(string name8)
    {
        if (string.IsNullOrEmpty(name8)) return null;

        string lower8 = name8.ToLower();
        Transform[] all8 = Resources.FindObjectsOfTypeAll<Transform>();

        if (all8 == null) return null;

        foreach (Transform t8 in all8)
        {
            if (t8 == null) continue;
            if (!t8.gameObject.scene.IsValid()) continue;

            string tn8 = t8.name;
            if (!string.IsNullOrEmpty(tn8) && tn8.ToLower() == lower8)
                return t8;
        }
        return null;
    }

    public void ShowIntro8()
    {
        if (hintText8 == null) return;

        timeoutActive8 = false;
        pickupActive8 = false;
        introActive8 = true;
        introLeft8 = introDuration8;

        hintText8.text = introMessage8;
        hintText8.gameObject.SetActive(true);
        hintText8.transform.SetAsLastSibling();
    }

    public void ShowTimeout8()
    {
        if (hintText8 == null) return;

        introActive8 = false;
        pickupActive8 = false;
        timeoutActive8 = true;

        hintText8.text = timeoutMessage8;
        hintText8.gameObject.SetActive(true);
        hintText8.transform.SetAsLastSibling();
    }

    public void ShowTakeKey8()
    {
        if (hintText8 == null || timeoutActive8) return;

        introActive8 = false;
        pickupActive8 = true;

        hintText8.text = pickupMessage8;
        hintText8.gameObject.SetActive(true);
        hintText8.transform.SetAsLastSibling();
    }

    public void HideTakeKey8()
    {
        if (hintText8 == null) return;

        pickupActive8 = false;

        if (!timeoutActive8)
        {
            hintText8.text = "";
            hintText8.gameObject.SetActive(false);
        }
    }

    public void Hide8()
    {
        if (hintText8 == null) return;

        introActive8 = false;
        pickupActive8 = false;
        timeoutActive8 = false;

        hintText8.text = "";
        hintText8.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!introActive8) return;
        if (hintText8 == null) return;

        introLeft8 -= Time.unscaledDeltaTime;
        if (introLeft8 <= 0f)
        {
            introActive8 = false;
            if (!timeoutActive8 && !pickupActive8)
            {
                hintText8.text = "";
                hintText8.gameObject.SetActive(false);
            }
        }
    }
}