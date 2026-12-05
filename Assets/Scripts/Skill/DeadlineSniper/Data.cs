using UnityEngine;
using Skill.Constants;

namespace Skill.DeadlineSniper
{
    /// <summary>
    /// 敵のカウントが低いほどダメージが増加するスキル。
    /// カウントが低い敵を狙う
    /// レベルが上がるにつれ狙える数が増える
    /// </summary>
    [CreateAssetMenu(fileName = "DeadlineSniper", menuName = "SkillData/DeadlineSniper")]
    public class Data : SkillBaseSO, IMultiable, IDurationable, IExplosionable
    {
        [SerializeField] MultiEffect multiEffect;       // 複数回発動するため
        [SerializeField] Duration duration;             // 効果の持続時間
        [SerializeField] Explosion explosion;           // 爆発エフェクト
        public MultiEffect MultiEffect => multiEffect;
        public Duration Duration => duration;
        public Explosion Explosion => explosion;

        public override SkillType SkillType => SkillType.DeadlineSniper;
        public override void SetUp(int skillLevel = 0)
        {
            SkillInterfaceBase[] interfaces = { multiEffect, duration, explosion };
            foreach (var i in interfaces) {
                i.SetLevel(skillLevel);
            }
        }

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return $"カウントが低い敵を{multiEffect.MultiCount[skillLevel]}体狙い、カウントが低いほどダメージが増加する。";
        }
    }
}