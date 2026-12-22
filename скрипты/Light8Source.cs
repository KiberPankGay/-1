using System.Collections.Generic;
using UnityEngine;

public class Light8Source : MonoBehaviour
{
    [Header("Луч 8")]
    public Color8 beamColor8 = Color8.Red8;
    public Dir8 startDir8 = Dir8.Right8;
    public float maxDistance8 = 60f;
    public int maxBounces8 = 20;
    public float lineWidth8 = 0.18f;

    private LineRenderer lr8;
    private readonly List<Vector2> points8 = new List<Vector2>();

    private void Awake()
    {
        Physics2D.queriesStartInColliders = false;

        lr8 = GetComponent<LineRenderer>();
        if (lr8 == null)
            lr8 = gameObject.AddComponent<LineRenderer>();

        if (lr8 == null) return;

        lr8.useWorldSpace = true;
        lr8.startWidth = lineWidth8;
        lr8.endWidth = lineWidth8;
        lr8.numCapVertices = 4;
        lr8.sortingOrder = 50;

        Shader sh8 = Shader.Find("Sprites/Default");
        if (sh8 == null)
            sh8 = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (sh8 != null)
            lr8.material = new Material(sh8);
    }

    private void Update()
    {
        if (lr8 == null) return;
        CastBeam8();
    }

    private bool IsIgnoredCollider8(Collider2D c8)
    {
        if (c8 == null) return true;
        if (c8.isTrigger) return true;

        string n8 = c8.name;
        if (!string.IsNullOrEmpty(n8))
        {
            string low8 = n8.ToLower();
            if (low8.Contains("игрок") ||
                low8.Contains("ключ") ||
                low8.Contains("витраж") ||
                low8.Contains("триггер"))
                return true;
        }

        if (c8.CompareTag("Player")) return true;
        if (c8.GetComponent<Light8Source>() != null) return true;

        return false;
    }

    private void CastBeam8()
    {
        if (points8 == null || lr8 == null) return;

        points8.Clear();

        Vector2 pos8 = transform.position;
        Vector2 dir8 = startDir8.ToVector8().normalized;

        if (dir8 == Vector2.zero)
            dir8 = Vector2.right;

        Collider2D lastMirrorCol8 = null;

        points8.Add(pos8);

        for (int b8 = 0; b8 < maxBounces8; b8++)
        {
            RaycastHit2D[] hits8 = Physics2D.RaycastAll(pos8, dir8, maxDistance8);
            if (hits8 == null || hits8.Length == 0)
            {
                points8.Add(pos8 + dir8 * maxDistance8);
                break;
            }

            System.Array.Sort(hits8, (a8, b8Hit) =>
                (a8.collider == null ? float.MaxValue : a8.distance)
                .CompareTo(b8Hit.collider == null ? float.MaxValue : b8Hit.distance));

            RaycastHit2D chosen8 = default;
            bool found8 = false;

            for (int i8 = 0; i8 < hits8.Length; i8++)
            {
                Collider2D col8 = hits8[i8].collider;
                if (col8 == null) continue;
                if (IsIgnoredCollider8(col8)) continue;
                if (col8 == lastMirrorCol8) continue;

                chosen8 = hits8[i8];
                found8 = true;
                break;
            }

            if (!found8)
            {
                points8.Add(pos8 + dir8 * maxDistance8);
                break;
            }

            points8.Add(chosen8.point);

            Mirror8 mirror8 = chosen8.collider != null
                ? chosen8.collider.GetComponent<Mirror8>()
                : null;

            if (mirror8 != null)
            {
                lastMirrorCol8 = chosen8.collider;
                dir8 = mirror8.GetOutputVector8().normalized;

                if (dir8 == Vector2.zero)
                {
                    points8.Add(chosen8.point + Vector2.right * maxDistance8);
                    break;
                }

                pos8 = chosen8.point + dir8 * 0.15f;
                continue;
            }

            Altar8 altar8 = chosen8.collider != null
                ? chosen8.collider.GetComponent<Altar8>()
                : null;

            if (altar8 != null)
                altar8.ReceiveBeam8(beamColor8);

            break;
        }

        if (points8.Count == 0) return;

        lr8.positionCount = points8.Count;

        for (int i8 = 0; i8 < points8.Count; i8++)
            lr8.SetPosition(i8, points8[i8]);

        Color c8 = beamColor8.ToColor8();
        lr8.startColor = c8;
        lr8.endColor = c8;
    }
}