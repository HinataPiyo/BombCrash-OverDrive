using System.Collections.Generic;
using UnityEngine;

namespace Skill.CountSnipe
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        /// <summary>
        /// スキルを発動する処理
        /// </summary>
        public override void FireSkill()
        {
            int targetCount = data.MultiEffect.GetMultiCount(CurrentLevel.Value);   // 現在のレベルに応じた狙う敵の数を取得
            List<EnemyController> targets = EnemySpawnController.Instance.GetLowerCountEnemies(targetCount);
            int count = 0;
            foreach (var target in targets)
            {
                if (target != null)
                {
                    float damage = CalculateDamage(target);
                    Effect effect = Instantiate(data.GetEffect<Effect>(), target.transform.position, Quaternion.identity);
                    effect.Inicialize(data, CurrentLevel, target.transform, damage);     // データとダメージを渡して初期化
                }
                count++;
            }
            Debug.Log($"Fired {data.SkillType} at {count} targets.");
        }

        /// <summary>
        /// 残りカウントが低いほどダメージが増加する。
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        float CalculateDamage(EnemyController target)
        {
            float baseDamage = data.Explosion.ModifiedStrength(GetBaseStrength(), CurrentLevel.Value);   // 基本ダメージを取得
            float damageMultiplier = 1f / (Mathf.Max(0f, target.ElapsedTime) + 1f);
            return baseDamage * (1f + damageMultiplier);       // 最終的なダメージを計算して返す
        }
    }
}