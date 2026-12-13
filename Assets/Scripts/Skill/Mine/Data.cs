using System;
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

        public CircleTarget CircleTarget => circleTarget;
        public MultiEffect MultiEffect => multiEffect;
        public Explosion Explosion => explosion;
        

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return "";
        }
    }
}