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
        [SerializeField] CircleTarget circleTarget;
        public CircleTarget CircleTarget => circleTarget;

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return "";
        }

    }
}