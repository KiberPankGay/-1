using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)] // запускается после Start() у Barrel и других скриптов
public class OffScreenCull5 : MonoBehaviour
{
    [Header("Камера и производительность")]
    public Camera targetCamera;
    public float checkInterval = 0.1f;

    [Header("Позади камеры (слева) — удаление")]
    public bool destroyBehind = true;
    public float marginBehind = 6f;

    [Header("Впереди камеры (справа) — сон до приближения")]
    public bool sleepAhead = true;
    public float wakeAheadDistance = 12f;   // за сколько юнитов до правого края камеры включить (~2 сек при скорости 5–6)
    public float sleepAheadDistance = 16f;  // если объект дальше этого — усыпить (гистерезис, чтобы не мигал)

    private bool isSleeping = false;
    private float timer;

    private Rigidbody2D rb;
    private Collider2D[] colliders;
    private Animator[] animators;
    private List<MonoBehaviour> scripts = new List<MonoBehaviour>();

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        colliders = GetComponentsInChildren<Collider2D>(true);
        animators = GetComponentsInChildren<Animator>(true);

        scripts.Clear();
        foreach (MonoBehaviour mb in GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null || mb == this) continue;
            if (mb is OffScreenCull5) continue;
            scripts.Add(mb);
        }
    }

    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        timer = Random.Range(0f, checkInterval);
        CheckState(force: true);
    }

    void Update()
    {
        if (targetCamera == null) return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        timer = 0f;

        CheckState(force: false);
    }

    void CheckState(bool force)
    {
        Vector3 pos = transform.position;
        float camZ = Mathf.Abs(targetCamera.transform.position.z - pos.z);

        Vector3 bottomLeft = targetCamera.ViewportToWorldPoint(new Vector3(0f, 0f, camZ));
        Vector3 topRight = targetCamera.ViewportToWorldPoint(new Vector3(1f, 1f, camZ));

        float leftEdge = bottomLeft.x - marginBehind;
        float rightEdge = topRight.x;

        // 1. Позади камеры — удаляем
        if (destroyBehind && pos.x < leftEdge)
        {
            Destroy(gameObject);
            return;
        }

        // 2. Впереди камеры — усыпляем / будим
        if (sleepAhead)
        {
            float distAhead = pos.x - rightEdge;

            if (!isSleeping && distAhead > sleepAheadDistance)
                SetSleep(true);
            else if (isSleeping && distAhead <= wakeAheadDistance)
                SetSleep(false);
            else if (force && distAhead > wakeAheadDistance)
                SetSleep(true);
        }
    }

    void SetSleep(bool sleep)
    {
        if (isSleeping == sleep) return;
        isSleeping = sleep;

        if (rb != null)
            rb.simulated = !sleep;

        foreach (Collider2D col in colliders)
        {
            if (col != null) col.enabled = !sleep;
        }

        foreach (Animator anim in animators)
        {
            if (anim != null) anim.enabled = !sleep;
        }

        foreach (MonoBehaviour mb in scripts)
        {
            if (mb != null) mb.enabled = !sleep;
        }
    }

    public bool IsSleeping => isSleeping;
}