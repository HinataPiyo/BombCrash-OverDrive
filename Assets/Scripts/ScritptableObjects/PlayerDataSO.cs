using UnityEngine;
using System.Collections.Generic;


    
[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Config/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    public static readonly int PlayerSKillUpgradeLevelInterval = 5;
    
    [Header("プレイヤー自身の設定")]
    [SerializeField] float moveSpeed = 5f;
    public float aimVerticalSpeed = 8f;
    

    [Header("爆弾設定")]
    public GameObject bombPrefab;
    public GameObject explosionPrefab;
    [Header("爆弾特性一覧")]
    [SerializeField] BombCharacteristicSO[] bombCharacteristics;
    public IReadOnlyList<BombCharacteristicSO> BombCharacteristics => bombCharacteristics;

    public UpgradeRunCalculator InitializeUpgrader()
    {
        return new UpgradeRunCalculator(moveSpeed);
    }
}