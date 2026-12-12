using Skill.Constants;
using UnityEngine;

namespace Skill.CountStop
{
    /// <summary>
    /// CountStopの概要
    /// 敵のカウントを止めるスキル
    /// </summary>
    [CreateAssetMenu(fileName = "CountStop", menuName = "SkillData/CountStop")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.CountStop;

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return "";
        }

    }
}