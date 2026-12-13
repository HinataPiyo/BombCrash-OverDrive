using Skill.Constants;
using UnityEngine;

[CreateAssetMenu(fileName = "ChainDataSO", menuName = "BombCharacteristic/ChainDataSO")]
public class ChainDataSO : BombCharacteristicSO
{
    [SerializeField] int[] chainMaxCount = { 1, 3, 5, 10, 16, 24 };

    [Header("連鎖範囲")]
    [SerializeField] float chainRadius = 1f;
    [SerializeField, Range(0f, 1f)] float chainRadiusGrothRate = 0.2f;
    [SerializeField] GameObject explosionEffectPrefab;

    public float ChainRadius(int level) => SkillUtils.GetValueByLevel(chainRadius, chainRadiusGrothRate, level);
    public int ChainCount(int level) => chainMaxCount[level];
    public GameObject ExplosionEffectPrefab => explosionEffectPrefab;

    public override int GetMaxLevel() => chainMaxCount.Length - 1;
}