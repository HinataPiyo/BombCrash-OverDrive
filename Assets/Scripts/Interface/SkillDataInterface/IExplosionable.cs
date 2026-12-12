using UnityEditor.EditorTools;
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
        [field: SerializeField] public float ExplosionDelay { get; private set; }   // 爆発までの遅延時間
        [field: SerializeField, Range(0f, 2f)] public float RadiusGrowthRate { get; private set; }
        [Header("爆弾の攻撃力参照をどれくらい使用するかの使用率(1なら100%使用)")]
        [field: SerializeField, Range(0f, 1f)] public float UseBombStrengthPercent { get; private set; } = 0.5f;
        [Tooltip("レベルアップ後の増加率")]
        [field: SerializeField, Range(0f, 1f)] public float StrengthGrowthRate { get; private set; } = 0.1f;

        public float ModifiedRadius() {
            return Radius * (1f + RadiusGrowthRate * Level);
        }

        // 使用率はレベルごとに上昇
        public float ModifiedStrength(float bombStrength) {
            return bombStrength * (1f + Level * StrengthGrowthRate) * UseBombStrengthPercent;
        }

        public int ModifiedDetonateCount() {
            if(Level < SkillBaseSO.MaxLevel) return 1;
            return DetonateCount;
        }
    }
}