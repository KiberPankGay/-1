using UnityEngine;

[CreateAssetMenu(fileName = "RoundSettings", menuName = "Game/Round Settings")]
public class RoundSettings : ScriptableObject
{
    [Header("Длина последовательности")]
    public int sequenceLength = 3;

    [Header("Тайминги показа")]
    [Tooltip("Сколько щит горит")]
    public float flashDuration = 0.6f;
    [Tooltip("Пауза между вспышками")]
    public float gapBetweenFlashes = 0.4f;
    [Tooltip("Окно реакции игрока на каждый клик, сек")]
    public float playerReactionWindow = 1.5f;

    [Header("Финальный раунд — смена мест")]
    public bool swapsInFinalRound = false;
    [Tooltip("Сколько парных обменов сделать")]
    public int swapCount = 0;
    [Tooltip("Длительность одной анимации обмена")]
    public float swapDuration = 0.4f;
    [Tooltip("Пауза между обменами")]
    public float pauseBetweenSwaps = 0.1f;
}