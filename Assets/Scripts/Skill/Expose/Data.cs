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

        [Header("弱点露出率")]
        [SerializeField, Range(0, 1f)] float exposeAmount = 0.05f;
        [SerializeField, Range(0, 1f)] float exposeGrowthRate = 0.5f;

        public float ExposeAmount(int level) => SkillUtils.GetValueByLevel(exposeAmount, exposeGrowthRate, level);

        public override string GetDescriptionByLevel(int skillLevel)
        {
            float amountPercent = ExposeAmount(skillLevel) * 100;
            switch(skillLevel)
            {
                case 0: return $"敵の弱点を露出させ凍結しやすくする。露出率<color=red>{amountPercent}%</color>。";
                case 1: case 2: case 3: case 4: return $"敵の弱点を露出する。露出率<color=red>計{amountPercent}%</color>。";
                default: return "";
            }
        }

    }
}