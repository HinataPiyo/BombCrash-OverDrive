using Skill.Constants;
using UnityEngine;

namespace Skill.Mine
{
    /// <summary>
    /// Mineの概要
    /// 爆発する地雷を設置する
    /// </summary>
    [CreateAssetMenu(fileName = "Mine", menuName = "SkillData/Mine")]
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.Mine;

        [SerializeField] MultiEffect multiEffect;
        [SerializeField] Explosion explosion;

        [Header("地雷の設定")]
        [SerializeField, Tooltip("地雷設置後の範囲")] CircleTarget circleTarget;

        [Header("爆発後の設定")]
        [SerializeField] MultiEffect activated_MultiEffect;

        public CircleTarget CircleTarget => circleTarget;
        public MultiEffect MultiEffect => multiEffect;
        public Explosion Explosion => explosion;        
        public override string GetDescriptionByLevel(int skillLevel)
        {
            int count = MultiEffect.GetMultiCount(skillLevel);
            float radius = explosion.ModifiedRadius(skillLevel);
            switch(count)
            {
                case 1: return $"地雷を<color=red>{count}</color>設置し<color=red>{explosion.ModifiedDetonateCount(skillLevel)}回</color>爆発する。";
                default: return $"地雷を<color=red>{count}個</color>設置し範囲を<color=yellow>{radius * 100}%</color>上昇、<color=red>{explosion.ModifiedDetonateCount(skillLevel)}回</color>爆発する。";
            }
        }
    }
}