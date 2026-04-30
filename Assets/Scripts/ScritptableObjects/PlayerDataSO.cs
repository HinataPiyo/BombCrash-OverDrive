using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Config/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    // プレイヤー自身の設定
    public float moveSpeed = 5f;
    public float aimVerticalSpeed = 8f;

    // 爆弾設定
    public float throwPower = 10f;
    public float throwDuration = 1f;
    public GameObject bombPrefab;
    public GameObject explosionPrefab;
    public float explosionRadius = 1f;
}