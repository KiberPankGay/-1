using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class RestartButton8 : MonoBehaviour
{
    private Button button8;

    private void Awake()
    {
        button8 = GetComponent<Button>();
        if (button8 == null) return;

        button8.onClick.RemoveListener(RestartScene8);
        button8.onClick.AddListener(RestartScene8);
    }

    public void RestartScene8()
    {
        Time.timeScale = 1f;

        Scene scene8 = SceneManager.GetActiveScene();
        if (scene8.buildIndex < 0) return;

        SceneManager.LoadScene(scene8.buildIndex);
    }
}