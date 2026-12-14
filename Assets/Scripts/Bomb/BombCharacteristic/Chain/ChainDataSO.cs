using Skill.Constants;
using UnityEngine;

[CreateAssetMenu(fileName = "ChainDataSO", menuName = "BombCharacteristic/ChainDataSO")]
public class ChainDataSO : BombCharacteristicSO
{
    [SerializeField] MultiEffect multiEffect;

    [Header("連鎖範囲")]
    [SerializeField] float chainRadius = 1f;
    [SerializeField, Range(0f, 1f)] float chainRadiusGrothRate = 0.2f;
    [SerializeField] GameObject explosionEffectPrefab;

    public float ChainRadius(int level) => SkillUtils.GetValueByLevel(chainRadius, chainRadiusGrothRate, level);
    public GameObject ExplosionEffectPrefab => explosionEffectPrefab;
    public MultiEffect MultiEffect => multiEffect;

    public override bool IsMaxLevel(int level) => multiEffect.IsMax(level);
    public override int GetMaxLevel() => multiEffect.MaxMultiCount();
}