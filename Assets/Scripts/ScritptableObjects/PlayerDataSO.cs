using UnityEngine;

public enum PlayerSkill { Chain, }
    
[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Config/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    public static readonly int PlayerSKillUpgradeLevelInterval = 5;
    
    [Header("プレイヤー自身の設定")]
    [SerializeField] float moveSpeed = 5f;
    public float aimVerticalSpeed = 8f;
    public PlayerSkill skill;
    

    [Header("爆弾設定")]
    public GameObject bombPrefab;
    public GameObject explosionPrefab;

    public UpgradeRunCalculator InitializeUpgrader()
    {
        return new UpgradeRunCalculator(
            moveSpeed,
            skill
        );
    }
}