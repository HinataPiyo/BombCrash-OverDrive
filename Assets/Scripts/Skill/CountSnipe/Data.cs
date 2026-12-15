using UnityEngine;
using Skill.Constants;

namespace Skill.CountSnipe
{
    /// <summary>
    /// 敵の残りカウントが低いほどダメージが増加するスキル。
    /// 残りカウントが低い敵を狙う
    /// レベルが上がるにつれ狙える数が増える
    /// </summary>
    [CreateAssetMenu(fileName = "CountSnipe", menuName = "SkillData/CountSnipe")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.CountSnipe;
        [SerializeField] MultiEffect multiEffect;       // 複数回発動するため
        [SerializeField] Explosion explosion;           // 爆発エフェクト
        public MultiEffect MultiEffect => multiEffect;
        public Explosion Explosion => explosion;

        public override string GetDescriptionByLevel(int skillLevel)
        {
            int count = multiEffect.GetMultiCount(skillLevel);
            return $"カウントの低い敵を<color=red>最大{count}体</color>狙う。カウントが低いほど威力上昇。";
        }
    }
}