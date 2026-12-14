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
        [SerializeField] float slowAmount;
        [SerializeField, Range(0f, 1f)] float slowGrowthRate;
        [SerializeField] CircleTarget circleTarget;
        public CircleTarget CircleTarget => circleTarget;

        /// <summary>
        /// 範囲内に入った敵の移動速度を下げる
        /// </summary>
        public float SlowAmount(int level) => SkillUtils.GetValueByLevel(slowAmount, slowGrowthRate, level);
        public override string GetDescriptionByLevel(int skillLevel)
        {
            float amountPercent = SlowAmount(skillLevel) * 100;
            float rangePercent = circleTarget.ModifiedRadius(skillLevel) * 100;
            switch (skillLevel)
            {
                case 0: return $"ランダムな位置に移動速度を下げる小さなフィールドを展開する。";
                case 1: case 2: case 3: case 4:
                    return $"移動速度を下げるフィールドの範囲を<color=yellow>計{rangePercent}%</color>。効果を<color=red>計{amountPercent}%</color>強化。";
                default:
                    return null;
            }
        }

    }
}