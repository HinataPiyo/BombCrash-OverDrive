using UnityEngine;

namespace Skill.Constants
{
    public interface IMultiable {
        public MultiEffect MultiEffect { get; }
    }

    [System.Serializable]
    public class MultiEffect : SkillInterfaceBase
    {
        [Header("複数回発動の設定")]
        [Tooltip("レベルに応じて、スキルの発動回数を増やすための配列。")]
        [field: SerializeField, Range(1, 10)] public int[] MultiCount { get; private set; } = new int[6] { 1, 3, 4, 6, 8, 10};
        public int GetMultiCount()
        {
            // 範囲外はエラー表示
            if(Level < 0 || Level >= MultiCount.Length) {
                Debug.LogError($"Invalid skill level: {Level}. MultiCount array length: {MultiCount.Length}");
                return 1;   // デフォルトは1回発動
            }

            return MultiCount[Level];
        }
    }
}