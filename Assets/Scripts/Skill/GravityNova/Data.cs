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
            float forcePercent = PullForce(skillLevel) * 100;
            switch (skillLevel)
            {
                case 0: return "ランダムな位置に渦を発生させ敵を引き寄せる。その後爆発する。";
                case 1: case 2: case 3: case 4:
                    return $"引き寄せる力を<color=red>計{forcePercent}%</color>増加。効果範囲・威力強化。";
                default: return "";
            }
        }
    }
}