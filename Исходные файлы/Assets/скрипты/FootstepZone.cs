using UnityEngine;

public class FootstepZone : MonoBehaviour
{
    [Header("Настройки этой поверхности")]
    public AudioClip zoneFootstepSound; // Звук шагов по этой поверхности (например, шагитрапинка)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.SetFootstepZone(zoneFootstepSound);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.ResetFootstepZone();
            }
        }
    }
}