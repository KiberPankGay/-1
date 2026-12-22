using UnityEngine;

public class LevelEndTrigger : MonoBehaviour
{
    public Portal portal;

    void Start()
    {
        if (portal != null)
            portal.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || portal == null) return;

        portal.gameObject.SetActive(true);
        portal.StartPortalSequence(other.transform);
        gameObject.SetActive(false);
    }
}