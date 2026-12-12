using System.Collections.Generic;
using UnityEngine;

namespace Skill.DeadlineSniper
{
    public class Logic : LogicBase
    {
        [SerializeField] Effect effectPrefab;
        [SerializeField] Data data;

        public override SkillBaseSO GetSkillData() => data;
        void Start() => data.SetUp();  // データの初期化

        /// <summary>
        /// クールダウンの更新処理
        /// </summary>
        public override void UpdateCooldown() => Cooldown(data);

        /// <summary>
        /// スキルを発動する処理
        /// </summary>
        public override void FireSkill()
        {
            int targetCount = data.MultiEffect.GetMultiCount();   // 現在のレベルに応じた狙う敵の数を取得
            List<EnemyController> targets = EnemySpawnController.Instance.GetLowerDurabilityEnemies(targetCount);   // カウントが低い敵を取得
            int count = 0;
            foreach (var target in targets)
            {
                // ここでtargetに対してダメージを与える処理を実装する
                // ダメージ量は、targetのカウントが低いほど増加するようにdataから計算して取得する
                if(target != null)
                {
                    float damage = CalculateDamage(target);
                    Effect effect = Instantiate(effectPrefab, target.transform.position, Quaternion.identity);
                    effect.Inicialize(data, target.transform, damage);     // データとダメージを渡して初期化
                }
                count++;
            }
            Debug.Log($"Fired {data.SkillType} at {count} targets.");
        }

        /// <summary>
        /// ダメージの計算ロジック。
        /// 例えば、data.Powerの基本ダメージに、
        /// targetのカウントの逆数を掛けるなどして、
        /// カウントが低いほどダメージが増加するようにする。
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        float CalculateDamage(EnemyController target)
        {
            float baseDamage = data.Explosion.ModifiedStrength(GetBaseStrength());   // 基本ダメージを取得
            float damageMultiplier = 1f / (target.Durability + 1);   // カウントが低いほどダメージが増加するように逆数を計算
            Debug.Log($"<color=green>Base: {baseDamage} / Multiplier: {damageMultiplier} /Damage: {baseDamage * damageMultiplier}</color>");
            return baseDamage * (1f + damageMultiplier);       // 最終的なダメージを計算して返す
        }

        public override void LevelUp()
        {
            if(Level >= SkillBaseSO.MaxLevel) return;   // 既に最大レベルの場合はこれ以上レベルアップできないようにする
            Level++;
            data.SetUp(Level);  // レベルアップに伴うデータの成長を反映させるため、再度SetUp()を呼び出す
        }
    }
}