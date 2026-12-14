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
            float amount = MultiEffect.GetMultiCount(skillLevel);
            float time = Duration(skillLevel);
            return $"敵のカウントを<color=yellow>{time}</color>秒、<color=red>{amount}</color>体止める。";
        }
    }
}