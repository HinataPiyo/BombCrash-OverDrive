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
        public static readonly float ReleaseDelay = 0.25f;      // 解除アニメーション後

        public override string GetDescriptionByLevel(int skillLevel)
        {
            int amount = MultiEffect.GetMultiCount(skillLevel);
            float lockTime = Duration(skillLevel) + ReleaseDelay;
            return $"敵<color=red>最大{amount}体</color>のカウントを<color=yellow>{lockTime}秒</color>停止。";
        }
    }
}