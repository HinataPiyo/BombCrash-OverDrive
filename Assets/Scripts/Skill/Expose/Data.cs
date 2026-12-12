using Skill.Constants;
using UnityEngine;

namespace Skill.Expose
{
    /// <summary>
    /// Exposeの概要
    /// 敵の弱点を露出させるスキル
    /// </summary>
    [CreateAssetMenu(fileName = "Expose", menuName = "SkillData/Expose")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.Expose;

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return "";
        }

    }
}