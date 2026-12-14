using Skill.Constants;
using UnityEngine;

/// <summary>
/// 爆弾が着弾し初めにヒットした敵の時間を巻き戻す
/// 
/// </summary>
[CreateAssetMenu(fileName = "TimeRewindDataSO", menuName = "BombCharacteristic/TimeRewindDataSO", order = 0)]
public class TimeRewindDataSO : BombCharacteristicSO
{
    [SerializeField] GameObject rewindEffect;
    public GameObject RewindEffect => rewindEffect;
    [SerializeField] MultiEffect multiEffect;
    public MultiEffect MultiEffect => multiEffect;

    [Header("時間巻き戻しの効果設定")]
    [SerializeField] float rewindTime = 1f;
    [SerializeField, Range(0f, 1f)] float rewindGrowthRate = 0.1f;
    [SerializeField, Range(0f, 0.5f)] float[] rewindRate = { 0.05f, 0.08f, 0.11f, 0.14f, 0.17f, 0.2f };

    public override bool IsMaxLevel(int level) => multiEffect.IsMax(level);
    public override int GetMaxLevel() => multiEffect.MaxMultiCount();

    public float RewindTime(int level) => SkillUtils.GetValueByLevel(rewindTime, rewindGrowthRate, level);
    public float RewindRate(int level) => rewindRate[level];
}