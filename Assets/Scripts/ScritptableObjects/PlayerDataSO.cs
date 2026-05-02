using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Config/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    [Header("プレイヤー自身の設定")]
    [SerializeField] float moveSpeed = 5f;
    public float aimVerticalSpeed = 8f;
    [SerializeField] float strength = 5f;


    [Header("爆弾設定")]
    [SerializeField] float throwPower = 10f;
    [SerializeField] float throwDuration = 1f;
    public GameObject bombPrefab;
    public GameObject explosionPrefab;
    [SerializeField] float explosionRadius = 1f;

    public UpgradeCalculator InitializeUpgrader()
    {
        return new UpgradeCalculator(
            strength,
            moveSpeed,
            throwPower,
            throwDuration,
            explosionRadius
        );
    }
}