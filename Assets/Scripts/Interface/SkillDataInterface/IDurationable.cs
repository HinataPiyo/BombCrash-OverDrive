using UnityEngine;

namespace Skill.Constants
{
    public interface IDurationable {
        Duration Duration { get; }
    }

    [System.Serializable]
    public class Duration : SkillInterfaceBase
    {
        [Header("持続時間の設定")]
        [field: SerializeField, Range(0.01f, 5f)] public float BaseDuration { get; private set; }       // 基本持続時間
        [field: SerializeField, Range(0f, 2f)] public float DurationGrowthRate { get; private set; }        // 例えば0.1ならレベル1ごとに10%増加する
        public float ModifiedDuration() {
            return BaseDuration * (1f + DurationGrowthRate * Level);
        }
    }

}