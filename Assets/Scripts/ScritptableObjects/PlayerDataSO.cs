using UnityEngine;

public enum PlayerSkill { Chain, }
    
[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Config/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    public static readonly int PlayerSKillUpgradeLevelInterval = 5;
    
    [Header("プレイヤー自身の設定")]
    [SerializeField] float moveSpeed = 5f;
    public float aimVerticalSpeed = 8f;
    [SerializeField] float strength = 5f;
    public PlayerSkill skill;
    

    [Header("爆弾設定")]
    [SerializeField] float throwPower = 10f;
    [SerializeField] float throwDuration = 1f;
    public GameObject bombPrefab;
    public GameObject explosionPrefab;
    [SerializeField] float explosionRadius = 1f;

    public UpgradeRunCalculator InitializeUpgrader()
    {
        return new UpgradeRunCalculator(
            strength,
            moveSpeed,
            throwPower,
            throwDuration,
            explosionRadius,
            skill
        );
    }
}