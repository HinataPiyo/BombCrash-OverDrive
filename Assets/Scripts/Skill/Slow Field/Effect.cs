using System.Collections.Generic;
using GlobalConstants;
using UnityEngine;

namespace Skill.SlowField
{
    public class Effect : EffectBase, ICircleDamageable, IAdjustScaleable
    {
        Data m_data;
        readonly HashSet<Collider2D> m_targets = new HashSet<Collider2D>();
        readonly HashSet<IMoveSpeedEffect> slowedTargets = new HashSet<IMoveSpeedEffect>();
        readonly Dictionary<EnemyController, float> nextDamageTimes = new Dictionary<EnemyController, float>();
        readonly HashSet<EnemyController> enemiesInRange = new HashSet<EnemyController>();
        readonly List<EnemyController> enemiesToRemove = new List<EnemyController>();
        float appliedSlowAmount;        // 適用中の減速量
        float damageInterval;
        bool damageEnabled;
        
        public Vector2 CenterPosition { get; private set;}

        public void Initialize(Data d, Level level, Vector2 center)
        {
            m_data = d;
            m_level = level;

            damageEnabled = true;
            damageInterval = m_data.Explosion.ExplosionDelay;       // 爆発間隔

            appliedSlowAmount = m_data.SlowAmount(level.Value);     // 初期減速量

            CenterPosition = center;
            transform.position = center;
            AdjustScale(m_data.CircleTarget.ModifiedRadius(level.Value) * 2f);   // 円の直径に合わせてスケールを調整
            Activate();

            if (damageEnabled)
            {
                float duration = m_data.Duration(level.Value);
                float damage = m_data.Explosion.ModifiedStrength(GetBaseStrength(), level.Value);
                int hitCount = Mathf.CeilToInt(duration / damageInterval);
                Debug.Log($"SlowField: single-target theoretical damage {damage * hitCount} ({damage} x {hitCount} hits over {duration}s), excluding splash, shields and other modifiers; assumes constant level and bomb strength.", this);
            }
            UpdateTargets();
        }

        /// <summary>
        /// 効果範囲とSpriteのサイズを合わせるためにスケールを調整する
        /// </summary>
        public void AdjustScale(float scale)
        {
            base_Sprite.localScale = new Vector3(scale, scale, 1f);
        }

        protected override void OnTick()
        {
            if (!isActive) return;
            if(elapsedTime >= m_data.Duration(m_level.Value))
            {
                UpdateTargets(true);
                Deactivate();
            }
            else
            {
                float slowAmount = m_data.SlowAmount(m_level.Value);

                // 減速量が変わった場合は更新
                if (slowAmount != appliedSlowAmount)
                {
                    // 更新前にリセットしてから再適用
                    foreach (var effect in slowedTargets)
                    {
                        if (Enemy.IsDestroyed(effect)) continue;
                        effect.ResetMoveSpeedEffect(appliedSlowAmount, true);
                        effect.SetMoveSpeedEffect(slowAmount, true);
                    }
                    appliedSlowAmount = slowAmount;
                }

                UpdateTargets();
            }
        }

        /// <summary>
        /// 範囲内の敵を更新する
        /// </summary>
        /// <param name="ending">終了時かどうか</param>
        void UpdateTargets(bool ending = false)
        {
            enemiesInRange.Clear();

            // 範囲内の敵を取得
            float duration = m_data.Duration(m_level.Value);

            // ここで範囲内の敵をチェック
            foreach (var target in GetCircleAllColliders())
            {
                if (target == null) continue;

                if (!ending && m_targets.Add(target))       // 新しいターゲットなら追加
                {
                    foreach (var effect in target.GetComponents<IMoveSpeedEffect>())
                    {
                        if (slowedTargets.Add(effect))
                            effect.SetMoveSpeedEffect(appliedSlowAmount, true);     // Slow適用
                    }
                }

                if (!damageEnabled) continue;

                EnemyController enemy = target.GetComponentInParent<EnemyController>();
                if (enemy == null || !enemiesInRange.Add(enemy)) continue;      // 新規なら追加

                DamageHandler damageHandler = enemy.GetComponent<DamageHandler>();
                if (damageHandler.IsDead) continue;     // 死亡してたらスキップ

                // 次のダメージ時間を取得
                if (!nextDamageTimes.TryGetValue(enemy, out float nextDamageTime))
                {
                    if (ending) continue;
                    nextDamageTime = elapsedTime;
                }

                // ダメージを与えるループ
                while (enemy != null && elapsedTime >= nextDamageTime && nextDamageTime < duration)
                {
                    DamageOverTime(enemy);
                    nextDamageTime += damageInterval;
                    if (enemy == null || damageHandler.IsDead) break;
                }

                if (enemy != null)      // 次のダメージ時間を更新
                    nextDamageTimes[enemy] = nextDamageTime;
            }

            enemiesToRemove.Clear();

            // 範囲外の敵を削除
            foreach (var enemy in nextDamageTimes.Keys)
            {
                if (enemy == null || !enemiesInRange.Contains(enemy))       // 範囲外なら追加
                    enemiesToRemove.Add(enemy);
            }

            // 削除対象の敵を処理
            foreach (var enemy in enemiesToRemove)
                nextDamageTimes.Remove(enemy);      // 削除
        }

        public Collider2D GetCircleCollider()
        {
            return null;
        }

        /// <summary>
        /// 中心点を基準とした円形の範囲内にある全てのCollider2Dを取得する
        /// </summary>
        public Collider2D[] GetCircleAllColliders()
        {
            return Physics2D.OverlapCircleAll(CenterPosition, m_data.CircleTarget.ModifiedRadius(m_level.Value), m_data.CircleTarget.TargetLayer);
        }

        protected override void Activate()
        {
            isActive = true;
            base_Anim.SetTrigger("popup");
        }

        protected override void Deactivate()
        {
            isActive = false;
            ClearSlowEffects();
            base_Anim.SetTrigger("close");
        }

        void OnDisable()
        {
            isActive = false;
            ClearSlowEffects();
        }

        /// <summary>
        /// 適用中の減速効果をクリアする処理
        /// </summary>
        void ClearSlowEffects()
        {
            foreach (var effect in slowedTargets)
            {
                if (!Enemy.IsDestroyed(effect))
                    effect.ResetMoveSpeedEffect(appliedSlowAmount, true);
            }
            slowedTargets.Clear();
            m_targets.Clear();
            nextDamageTimes.Clear();
            enemiesInRange.Clear();
            enemiesToRemove.Clear();
        }

        /// <summary>
        /// 範囲内に入っている敵を継続ダメージを与える・抜けたら止める
        /// 継続ダメージ量は、Explosion.ModifiedStrengthを使用。
        /// インターバルはExplosion.ExplosionDelayを使用し、固定。
        /// </summary>
        void DamageOverTime(EnemyController enemy)
        {
            Bomb.ExplosionEffect explosion = Instantiate(m_data.Explosion.Prefab, enemy.transform.position, Quaternion.identity);
            explosion.Initialize(m_data.Explosion.ModifiedRadius(m_level.Value),
                m_data.Explosion.ModifiedStrength(GetBaseStrength(), m_level.Value));
        }

        void OnDrawGizmos()
        {
            if(m_data != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(CenterPosition, m_data.CircleTarget.ModifiedRadius(m_level.Value));   // スキルレベル0の半径を表示
            }
        }
    }
}