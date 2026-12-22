using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossClock9 : MonoBehaviour
{
    [Header("Фазы боя")]
    public float survivalDuration = 60f;
    public float initialShootDelay = 3f;

    // Публичные свойства для UI-таймера
    public float SurvivedTime => Mathf.Clamp(survivalDuration - phaseTimer, 0f, survivalDuration);
    public float RemainingTime => Mathf.Clamp(phaseTimer, 0f, survivalDuration);
    public bool IsTired => isTired;
    public bool IsDefeated => isDefeated;

    [Header("Покачивание")]
    public float swayAngle = 3f;
    public float swaySpeed = 1.8f;

    [Header("Стрельба")]
    public Transform firePoint;
    public BossProjectile9 slowProjectilePrefab;
    public BossProjectile9 fastProjectilePrefab;
    public float slowProjectileSpeed = 4f;
    public float fastProjectileSpeed = 8f;

    [Header("Ритм в разнобой")]
    public float minShootInterval = 1.35f;
    public float maxShootInterval = 2.1f;
    [Range(0f, 1f)] public float fastProbability = 0.5f;
    [Range(0f, 0.5f)] public float speedJitter = 0.15f;

    [Header("Разброс по Y (случайно, но с разносом)")]
    public float minYOffset = -3f;
    public float maxYOffset = 3f;
    public float minVerticalGap = 1.6f;
    public int historySize = 3;

    [Header("QTE и финал")]
    public BossQte9 qteUI;
    public FinalProjectile9 finalProjectilePrefab;
    public Transform finalShotSpawnPoint;
    public Transform playerTransform;

    private Quaternion startRotation;
    private float phaseTimer;
    private float shootTimer;
    private bool isTired = false;
    private bool isDefeated = false;
    private int shotCounter = 0;

    private readonly List<float> recentWorldY = new List<float>();

    void Start()
    {
        startRotation = transform.rotation;
        phaseTimer = survivalDuration;
        shootTimer = initialShootDelay;

        if (firePoint == null)
        {
            GameObject fp = new GameObject("FirePoint");
            fp.transform.SetParent(transform, false);
            fp.transform.localPosition = new Vector3(-1.5f, 0f, 0f);
            firePoint = fp.transform;
        }

        if (playerTransform == null)
        {
            Player9Controller p = FindAnyObjectByType<Player9Controller>();
            if (p != null) playerTransform = p.transform;
        }

        if (qteUI == null) qteUI = FindAnyObjectByType<BossQte9>();
        if (qteUI == null) qteUI = gameObject.AddComponent<BossQte9>();

        qteUI.bossClock = this;
        qteUI.HideQte();
    }

    void Update()
    {
        if (isDefeated) return;

        float sway = isTired ? swayAngle * 0.3f : swayAngle;
        float swSpd = isTired ? swaySpeed * 0.4f : swaySpeed;
        float angle = Mathf.Sin(Time.time * swSpd) * sway;
        transform.rotation = startRotation * Quaternion.Euler(0f, 0f, angle);

        if (isTired) return;

        phaseTimer -= Time.deltaTime;
        if (phaseTimer <= 0f)
        {
            phaseTimer = 0f;
            EnterTiredState();
            return;
        }

        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = Random.Range(minShootInterval, maxShootInterval);
        }
    }

    void Shoot()
    {
        if (firePoint == null || isTired || isDefeated) return;

        bool useFast = Random.value < fastProbability;
        BossProjectile9 prefab = useFast ? fastProjectilePrefab : slowProjectilePrefab;
        if (prefab == null) prefab = slowProjectilePrefab != null ? slowProjectilePrefab : fastProjectilePrefab;
        if (prefab == null) return;

        float baseSpeed = useFast ? fastProjectileSpeed : slowProjectileSpeed;
        float spd = baseSpeed * Random.Range(1f - speedJitter, 1f + speedJitter);

        float z = Camera.main != null ? Camera.main.transform.position.z + 10f : 0f;
        Vector3 fp = firePoint.position;

        float chosenWorldY = PickRandomWorldY(fp.y);
        Vector3 spawnPos = new Vector3(fp.x, chosenWorldY, z);

        BossProjectile9 proj = Instantiate(prefab, spawnPos, Quaternion.identity);
        proj.Init(Vector2.left, spd);

        RememberY(chosenWorldY);
        shotCounter++;
    }

    float PickRandomWorldY(float baseY)
    {
        if (Mathf.Approximately(minYOffset, maxYOffset))
            return baseY + minYOffset;

        for (int i = 0; i < 25; i++)
        {
            float y = baseY + Random.Range(minYOffset, maxYOffset);
            if (IsFarEnough(y))
                return y;
        }

        float bestY = baseY + Random.Range(minYOffset, maxYOffset);
        float bestDist = MinDistanceToHistory(bestY);

        for (int i = 0; i < 15; i++)
        {
            float y = baseY + Random.Range(minYOffset, maxYOffset);
            float d = MinDistanceToHistory(y);
            if (d > bestDist)
            {
                bestDist = d;
                bestY = y;
            }
        }
        return bestY;
    }

    bool IsFarEnough(float worldY)
    {
        if (recentWorldY.Count == 0) return true;
        foreach (float prev in recentWorldY)
        {
            if (Mathf.Abs(worldY - prev) < minVerticalGap)
                return false;
        }
        return true;
    }

    float MinDistanceToHistory(float worldY)
    {
        if (recentWorldY.Count == 0) return 999f;
        float min = 999f;
        foreach (float prev in recentWorldY)
        {
            float d = Mathf.Abs(worldY - prev);
            if (d < min) min = d;
        }
        return min;
    }

    void RememberY(float worldY)
    {
        recentWorldY.Add(worldY);
        while (recentWorldY.Count > Mathf.Max(1, historySize))
            recentWorldY.RemoveAt(0);
    }

    void EnterTiredState()
    {
        isTired = true;

        BossProjectile9.DestroyAllActive();
        LockPlayer(true);

        if (qteUI == null) qteUI = FindAnyObjectByType<BossQte9>();
        if (qteUI == null) qteUI = gameObject.AddComponent<BossQte9>();

        qteUI.bossClock = this;
        qteUI.StartQte(this);
    }

    public void OnQteCompleted()
    {
        if (isDefeated) return;

        BossProjectile9.DestroyAllActive();
        LockPlayer(true);

        SpawnFinalProjectile();
    }

    void SpawnFinalProjectile()
    {
        float z = Camera.main != null ? Camera.main.transform.position.z + 10f : 0f;
        Vector3 spawnPos;

        if (finalShotSpawnPoint != null)
            spawnPos = finalShotSpawnPoint.position;
        else if (playerTransform != null)
            spawnPos = playerTransform.position + new Vector3(1f, 0f, 0f);
        else
            spawnPos = transform.position;

        spawnPos.z = z;

        FinalProjectile9 shot;
        if (finalProjectilePrefab != null)
        {
            shot = Instantiate(finalProjectilePrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            GameObject go = new GameObject("FinalProjectile9_Auto");
            go.transform.position = spawnPos;
            shot = go.AddComponent<FinalProjectile9>();
        }

        shot.transform.position = spawnPos;
        shot.targetBoss = transform;
    }

    public void OnDefeatedByFinalShot()
    {
        if (isDefeated) return;
        isDefeated = true;

        BossProjectile9.DestroyAllActive();

        if (BossManager9.Instance != null)
            BossManager9.Instance.OnBossDefeated();

        gameObject.SetActive(false);
    }

    void LockPlayer(bool locked)
    {
        if (playerTransform == null)
        {
            Player9Controller p = FindAnyObjectByType<Player9Controller>();
            if (p != null) playerTransform = p.transform;
        }

        if (playerTransform != null)
        {
            Player9Controller player = playerTransform.GetComponent<Player9Controller>();
            if (player == null) player = playerTransform.GetComponentInParent<Player9Controller>();
            if (player != null) player.SetCutsceneLock(locked);
        }
    }
}