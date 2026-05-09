using UnityEngine;

namespace Skill.Constants
{
    public interface ICircleTargetable {
        CircleTarget CircleTarget { get; }
    }

    [System.Serializable]
    public class CircleTarget : SkillInterfaceBase
    {
        [Header("円形の範囲指定")]
        [field: SerializeField] public LayerMask TargetLayer { get; private set; }
        [field: SerializeField, Range(0.1f, 5f)] public float BaseRadius { get; private set; }
        [field: SerializeField, Range(0f, 2f)] public float RadiusGrowthRate { get; private set; }     // 成長率は基本値に対しての割合で表す。例えば基本半径の10%成長するなら0.1f
        public float ModifiedRadius() {
            return BaseRadius * (1f + RadiusGrowthRate * Level);     // 計算: 基本半径 * (1 + 半径の成長率 * スキルレベル)
        }
    }
}