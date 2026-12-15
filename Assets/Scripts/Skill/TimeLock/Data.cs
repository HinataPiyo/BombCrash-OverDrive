using Skill.Constants;
using UnityEngine;

namespace Skill.TimeLock
{
    /// <summary>
    /// TimeLockの概要
    /// 敵の時間を止めるスキル
    /// </summary>
    [CreateAssetMenu(fileName = "TimeLock", menuName = "SkillData/TimeLock")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.TimeLock;

        [SerializeField] MultiEffect multiEffect;
        public MultiEffect MultiEffect => multiEffect;

        public override string GetDescriptionByLevel(int skillLevel)
        {
            int amount = MultiEffect.GetMultiCount(skillLevel);
            return $"敵<color=red>最大{amount}体</color>のカウントを一時停止。";
        }
    }
}