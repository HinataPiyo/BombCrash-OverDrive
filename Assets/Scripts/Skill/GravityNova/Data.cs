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
            float diameter = circleTarget.ModifiedRadius(skillLevel) * 2f;
            float force = PullForce(skillLevel);
            return $"範囲<color=yellow>{diameter:0.##}m</color>の渦を発生させ敵を引き寄せて爆発。吸引力<color=red>{force:0.##}m/s</color>。";
        }
    }
}