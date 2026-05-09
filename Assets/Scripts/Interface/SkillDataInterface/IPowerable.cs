using UnityEngine;

namespace Skill.Constants
{
    public interface IPowerable {
        Power Power { get; }
    }
    
    [System.Serializable]
    public class Power : SkillInterfaceBase
    {
        [Header("威力の設定")]
        [field: SerializeField, Range(0.01f, 10f)] public float BasePower { get; private set; }
        [field: SerializeField, Range(0f, 2f)] public float PowerGrowthRate { get; private set; }
        public float ModifiedPower() {
            return BasePower * (1f + PowerGrowthRate * Level);
        }
    }
}