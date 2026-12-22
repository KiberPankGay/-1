using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Altar8 : MonoBehaviour
{
    public float hitWindow8 = 0.5f;
    public UnityEvent onSolved8;

    private Dictionary<Color8, float> lastHit8 = new Dictionary<Color8, float>();
    private bool solved8 = false;

    public void ReceiveBeam8(Color8 c8)
    {
        if (this == null || !gameObject.activeInHierarchy) return;

        if (lastHit8 == null)
            lastHit8 = new Dictionary<Color8, float>();

        lastHit8[c8] = Time.time;
    }

    public bool IsColorActive8(Color8 c8)
    {
        if (lastHit8 == null) return false;
        if (!lastHit8.ContainsKey(c8)) return false;
        return (Time.time - lastHit8[c8]) <= hitWindow8;
    }

    private void Update()
    {
        if (solved8) return;
        if (lastHit8 == null) return;

        if (IsColorActive8(Color8.Red8) &&
            IsColorActive8(Color8.Green8) &&
            IsColorActive8(Color8.Blue8))
        {
            solved8 = true;
            if (onSolved8 != null)
                onSolved8.Invoke();
        }
    }
}