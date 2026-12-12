using Skill.Constants;
using UnityEngine;

namespace Skill.Mine
{
    /// <summary>
    /// Mineの概要
    /// 爆発する地雷を設置する
    /// </summary>
    [CreateAssetMenu(fileName = "Mine", menuName = "SkillData/Mine")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.Mine;

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return "";
        }

    }
}