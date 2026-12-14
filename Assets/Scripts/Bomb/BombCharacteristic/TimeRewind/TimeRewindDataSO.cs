using System.Collections.Generic;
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
    [SerializeField, Range(0f, 0.5f)] float[] rewindRate = { 0.05f, 0.08f, 0.11f, 0.14f, 0.17f };

    public override bool IsMaxLevel(int level) => multiEffect.IsMax(level);
    public override int GetMaxLevel() => multiEffect.MaxLevel;

    public float RewindTime(int level) => SkillUtils.GetValueByLevel(rewindTime, rewindGrowthRate, level);
    // 配列より高いレベルでは最後の値を使う
    public float RewindRate(int level) => rewindRate[Mathf.Clamp(level, 0, rewindRate.Length - 1)];

    public override string GetDescription()
    {
        List<float> rate = new List<float>();
        List<float> time = new List<float>();
        for (int i = 0; i < multiEffect.LevelCount; i++)
        {
            rate.Add(RewindRate(i) * 100);
            time.Add(RewindTime(i));
        }
        return $"最初にヒットした敵の時間を確率で巻き戻す。"
         + $"レベルごとに<color=red>({string.Join("/", time)})秒</color>。"
         + $"確率は<color=red>({string.Join("/", rate)})%</color>。";
    }
}