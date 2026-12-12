using UnityEngine;
using Skill.Constants;

namespace Skill.GravityNova
{
    [CreateAssetMenu(fileName = "GravityNova", menuName = "SkillData/GravityNova")]
    public class Data : SkillBaseSO, ICircleTargetable, IDurationable, IPowerable, IEffectSpawnMarginable, IExplosionable
    {
        // ベースとなる値
        [SerializeField] Explosion explosion;
        [SerializeField] CircleTarget circleTarget;
        [SerializeField] Duration duration;
        [SerializeField] Power power;
        [SerializeField] float base_SpawnMargin;    // エフェクトのスポーン位置にマージンを設ける

        // ISkillTypeableの実装
        public override SkillType SkillType => SkillType.GravityNova;

        // インターフェースの実装
        public CircleTarget CircleTarget => circleTarget;
        public Duration Duration => duration;
        public Power Power => power;
        public Explosion Explosion => explosion;

        /// <summary>
        /// スキルのレベルに応じて、各種パラメータを成長させるためのセットアップ関数。
        /// </summary>
        public override void SetUp(int skillLevel = 0)
        {
            SkillInterfaceBase[] skillDataArray = { circleTarget, duration, power, explosion };
            foreach (var skillData in skillDataArray)
            {
                skillData.SetLevel(skillLevel);
            }
        }

        public float SpawnMargin => base_SpawnMargin;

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