using System.Collections.Generic;
using UnityEngine;

public class MirrorTrigger8 : MonoBehaviour
{
    public Mirror8 mirror8;
    public float triggerRadius8 = 0.9f;
    public KeyCode rotateKey8 = KeyCode.E;

    private readonly HashSet<Collider2D> playerColliders8 = new HashSet<Collider2D>();
    private Transform playerTransform8;

    private static readonly List<MirrorTrigger8> activeTriggers8 = new List<MirrorTrigger8>();

    private void Awake()
    {
        if (mirror8 == null)
            mirror8 = GetComponentInParent<Mirror8>();

        ApplySettings8();
    }

    private void OnDisable()
    {
        activeTriggers8.Remove(this);
        if (playerColliders8 != null)
            playerColliders8.Clear();
        playerTransform8 = null;
    }

    public void ApplySettings8()
    {
        CircleCollider2D c8 = GetComponent<CircleCollider2D>();
        if (c8 != null)
        {
            c8.isTrigger = true;
            c8.radius = triggerRadius8;
        }

        Transform parent8 = transform.parent;
        if (parent8 != null)
        {
            Vector3 ls8 = parent8.lossyScale;
            float sx8 = Mathf.Abs(ls8.x) < 0.0001f ? 1f : Mathf.Abs(ls8.x);
            float sy8 = Mathf.Abs(ls8.y) < 0.0001f ? 1f : Mathf.Abs(ls8.y);
            transform.localScale = new Vector3(1f / sx8, 1f / sy8, 1f);
        }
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

        playerColliders8.Add(other8);
        playerTransform8 = other8.transform.root;

        if (!activeTriggers8.Contains(this))
            activeTriggers8.Add(this);
    }

    private void OnTriggerExit2D(Collider2D other8)
    {
        if (!IsPlayer8(other8)) return;

        playerColliders8.Remove(other8);

        if (playerColliders8.Count == 0)
        {
            activeTriggers8.Remove(this);
            playerTransform8 = null;
        }
    }

    private static MirrorTrigger8 GetClosestActive8()
    {
        activeTriggers8.RemoveAll(t8 =>
            t8 == null ||
            t8.playerColliders8 == null ||
            t8.playerColliders8.Count == 0);

        MirrorTrigger8 best8 = null;
        float bestDist8 = float.MaxValue;

        foreach (MirrorTrigger8 t8 in activeTriggers8)
        {
            if (t8 == null || t8.playerTransform8 == null || t8.mirror8 == null)
                continue;

            float d8 = Vector2.Distance(
                t8.playerTransform8.position,
                t8.mirror8.transform.position
            );

            if (d8 < bestDist8)
            {
                bestDist8 = d8;
                best8 = t8;
            }
        }

        return best8;
    }

    private void Update()
    {
        if (playerColliders8 == null || playerColliders8.Count == 0) return;

        if (Input.GetKeyDown(rotateKey8))
        {
            MirrorTrigger8 closest8 = GetClosestActive8();

            if (closest8 == this && mirror8 != null)
                mirror8.NextDirection8();
        }
    }
}