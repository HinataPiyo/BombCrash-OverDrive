using UnityEngine;

namespace Skill.Constants
{
    public  interface IExplosionable {
        Explosion Explosion { get; }
    }

    [System.Serializable]
    public class Explosion : SkillInterfaceBase
    {
        [Header("爆発の設定")]
        [field: SerializeField] public int DetonateCount { get; private set; }   // 爆発の回数
        [field: SerializeField] public Bomb.ExplosionEffect Prefab { get; private set; }
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public float Strength { get; private set; }
        [field: SerializeField] public float ExplosionDelay { get; private set; }   // 爆発までの遅延時間
        [field: SerializeField, Range(0f, 2f)] public float RadiusGrowthRate { get; private set; }
        [field: SerializeField, Range(0f, 2f)] public float StrengthGrowthRate { get; private set; }

        public float ModifiedRadius() {
            return Radius * (1f + RadiusGrowthRate * Level);
        }

        public float ModifiedStrength() {
            return Strength * (1f + StrengthGrowthRate * Level);
        }

        public int ModifiedDetonateCount() {
            if(Level < SkillBaseSO.MaxLevel) return 1;
            return DetonateCount;
        }
    }
}