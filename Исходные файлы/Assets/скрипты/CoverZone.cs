using UnityEngine;

public class CoverZone : MonoBehaviour
{
    private static int coverCount = 0;
    public static bool IsPlayerHidden => coverCount > 0;

    private bool playerInside = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticsOnDomainReload()
    {
        coverCount = 0;
    }

    // Вызывается при загрузке сцены (в том числе при возврате из настроек)
    public static void ResetStatics()
    {
        coverCount = 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || playerInside) return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            playerInside = true;
            coverCount++;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == null || !playerInside) return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            playerInside = false;
            coverCount = Mathf.Max(0, coverCount - 1);
        }
    }

    private void OnDisable()
    {
        if (playerInside)
        {
            playerInside = false;
            coverCount = Mathf.Max(0, coverCount - 1);
        }
    }

    private void OnDestroy()
    {
        if (playerInside)
        {
            playerInside = false;
            coverCount = Mathf.Max(0, coverCount - 1);
        }
    }
}