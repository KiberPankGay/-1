using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KeyTrigger8 : MonoBehaviour
{
    public HintText8 hintScript8;

    public bool PlayerInside8 { get; private set; }

    private void Awake()
    {
        Collider2D col8 = GetComponent<Collider2D>();
        if (col8 != null)
            col8.isTrigger = true;

        if (hintScript8 == null)
            hintScript8 = Object.FindFirstObjectByType<HintText8>(FindObjectsInactive.Include);
    }

    private bool IsPlayer8(Collider2D other8)
    {
        if (other8 == null) return false;
        if (other8.CompareTag("Player")) return true;

        string n8 = other8.name;
        if (!string.IsNullOrEmpty(n8) && n8.ToLower().Contains("игрок")) return true;

        Transform root8 = other8.transform.root;
        if (root8 != null)
        {
            string rn8 = root8.name;
            if (!string.IsNullOrEmpty(rn8) && rn8.ToLower().Contains("игрок"))
                return true;
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D other8)
    {
        if (!IsPlayer8(other8)) return;

        PlayerInside8 = true;
        if (hintScript8 != null)
            hintScript8.ShowTakeKey8();
    }

    private void OnTriggerExit2D(Collider2D other8)
    {
        if (!IsPlayer8(other8)) return;

        PlayerInside8 = false;
        if (hintScript8 != null)
            hintScript8.HideTakeKey8();
    }
}