using Skill.Constants;
using UnityEngine;

namespace Skill.SlowField
{
    /// <summary>
    /// SlowFieldの概要
    /// 移動速度を低下するフィールドを展開する
    /// </summary>
    [CreateAssetMenu(fileName = "SlowField", menuName = "SkillData/SlowField")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.SlowField;

        [Header("移動速度低下の設定")]
        [SerializeField] float slowAmount;
        [SerializeField, Range(0f, 1f)] float slowGrowthRate;
        [Header("継続ダメージ設定")]
        [SerializeField] Explosion explosion;
        [SerializeField] CircleTarget circleTarget;

        public CircleTarget CircleTarget => circleTarget;
        public Explosion Explosion => explosion;

        /// <summary>
        /// 範囲内に入った敵の移動速度を下げる
        /// </summary>
        public float SlowAmount(int level) => SkillUtils.GetValueByLevel(slowAmount, slowGrowthRate, level);
        public override string GetDescriptionByLevel(int skillLevel)
        {
            float amountPercent = SlowAmount(skillLevel) * 100;
            float diameter = circleTarget.ModifiedRadius(skillLevel) * 2f;
            return $"範囲<color=yellow>{diameter:0.##}m</color>内の敵を<color=red>{amountPercent:0.##}%</color>減速し、継続ダメージ。";
        }

    }
}