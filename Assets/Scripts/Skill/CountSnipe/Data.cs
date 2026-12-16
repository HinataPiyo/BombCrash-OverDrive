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
        [SerializeField, Min(0f), Tooltip("カウント0でのダメージ倍率の増加量。2なら3倍。")]
        float maxDamageBonus = 2f;
        public MultiEffect MultiEffect => multiEffect;
        public Explosion Explosion => explosion;

        public float DamageMultiplier(float remainingCount) =>
            1f + maxDamageBonus / (Mathf.Max(0f, remainingCount) + 1f);

        public override string GetDescriptionByLevel(int skillLevel)
        {
            int count = multiEffect.GetMultiCount(skillLevel);
            return $"カウントの低い敵を<color=red>最大{count}体</color>狙う。カウントが低いほど威力が<color=red>最大{DamageMultiplier(0f):0.##}倍</color>に上昇。";
        }
    }
}