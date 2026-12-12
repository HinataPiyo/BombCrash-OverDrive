using UnityEngine;
using Skill.Constants;

namespace Skill.GravityNova
{
    [CreateAssetMenu(fileName = "GravityNova", menuName = "SkillData/GravityNova")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.GravityNova;
        [Header("引っ張る力")]
        [SerializeField] float pullForce = 1f;
        [SerializeField, Range(0f, 1f)] float pullGrowthRate = 0.2f;

        [SerializeField] Explosion explosion;
        [SerializeField] CircleTarget circleTarget;
        [SerializeField] float base_SpawnMargin;    // エフェクトのスポーン位置にマージンを設ける

        public CircleTarget CircleTarget => circleTarget;
        public Explosion Explosion => explosion;

        public float PullForce(int level) => SkillUtils.GetValueByLevel(pullForce, pullGrowthRate, level);

        public override string GetDescriptionByLevel(int skillLevel)
        {
            switch (skillLevel)
            {
                case 0:
                    return $"ランダムな位置に極小規模な渦を発生させ敵を引き寄せる。渦が消滅後に極小爆発を起こす。";
                case 1:
                    return $"ランダムな位置に小規模な渦を発生させ敵を引き寄せる。渦が消滅後に小爆発を起こす。";
                case 2:
                    return $"ランダムな位置に中規模な渦を発生させ敵を引き寄せる。渦が消滅後に中爆発を起こす。";
                case 3:
                    return $"ランダムな位置に大規模な渦を発生させ敵を引き寄せる。渦が消滅後に大爆発を起こす。";
                case 4:
                    return $"ランダムな位置に大規模な渦を発生させ敵を引き寄せる。渦が消滅後に数回大爆発起こす。";
                default:
                    return null;
            }
        }
    }
}