using UnityEngine;

namespace Skill.Constants
{
    public static class SkillUtils
    {
        /// <summary>
        /// レベルに応じた値を返す
        /// </summary>
        /// <param name="baseValue">基礎値</param>
        /// <param name="growthRate">成長率</param>
        /// <param name="level">スキルレベル</param>
        /// <param name="baseMultiplier">基本倍率</param>
        /// <returns>成長後の値</returns>
        public static float GetValueByLevel(float baseValue, float growthRate, int level, float baseMultiplier = 1f)
        {
            return baseValue * (baseMultiplier + growthRate * level);
        }
    }



    [System.Serializable]
    public class MultiEffect
    {
        [field: Header("複数回発動の設定")]
        [field: Tooltip("レベルに応じて、スキルの発動回数を増やすための配列。")]
        [field: SerializeField, Range(1, 10)] public int[] MultiCount { get; private set; } = new int[6] { 1, 3, 4, 6, 8, 10 };
        public int GetMultiCount(int level)
        {
            if (level < 0 || level >= MultiCount.Length) return 1;
            return MultiCount[level];
        }

        // レベルは0始まり。レベル数は配列の長さ、最大レベルは最後の添字
        public int LevelCount => MultiCount.Length;
        public int MaxLevel => MultiCount.Length - 1;
        public bool IsMax(int level) => level >= MaxLevel;

        // 説明文用。例: "1/3/4/6/8/10"
        public string ToLevelText() => string.Join("/", MultiCount);
    }

    [System.Serializable]
    public class Explosion
    {
        [field: Header("爆発の設定")]
        [field: SerializeField] public Bomb.ExplosionEffect Prefab { get; private set; }
        [field: SerializeField] public int[] DetonateCount { get; private set; } = new int[1] { 1 };   // 爆発の回数
        [field: SerializeField] public bool IsInitialDelay { get; private set; } = true;        // 初回遅延するか
        [field: SerializeField] public float ExplosionDelay { get; private set; }   // 爆発までの遅延時間
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField, Range(0f, 2f)] public float RadiusGrowthRate { get; private set; }
        [field: Header("爆弾の攻撃力参照をどれくらい使用するかの使用率(1なら100%使用)")]
        [field: SerializeField, Range(0f, 1f)] public float UseBombStrengthPercent { get; private set; } = 0.5f;
        [field: Tooltip("レベルアップ後の増加率")]
        [field: SerializeField, Range(0f, 1f)] public float StrengthGrowthRate { get; private set; } = 0.1f;

        public float ModifiedRadius(int level)
        {
            return SkillUtils.GetValueByLevel(Radius, RadiusGrowthRate, level);
        }

        // 使用率はレベルごとに上昇
        public float ModifiedStrength(float bombStrength, int level)
        {
            return SkillUtils.GetValueByLevel(bombStrength, StrengthGrowthRate, level, UseBombStrengthPercent);
        }

        public int ModifiedDetonateCount(int level)
        {
            int count = DetonateCount[DetonateCount.Length == 1 ? 0 : level];
            return count; // 1回以上は保証されている
        }
    }

    [System.Serializable]
    public class CircleTarget
    {
        [field: Header("円形の範囲指定")]
        [field: SerializeField] public LayerMask TargetLayer { get; private set; }
        [field: SerializeField, Range(0.1f, 5f)] public float BaseRadius { get; private set; }
        [field: SerializeField, Range(0f, 2f)] public float RadiusGrowthRate { get; private set; }     // 成長率は基本値に対しての割合で表す。例えば基本半径の10%成長するなら0.1f
        public float ModifiedRadius(int level)
        {
            return SkillUtils.GetValueByLevel(BaseRadius, RadiusGrowthRate, level);
        }
    }
}