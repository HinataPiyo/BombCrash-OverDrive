using System.Collections.Generic;
using GlobalConstants;
using UnityEngine;

namespace Skill.SlowField
{
    public class Effect : EffectBase, ICircleDamageable, IAdjustScaleable
    {
        Data m_data;
        float elapsedTime = 0f;
        readonly HashSet<Collider2D> m_targets = new HashSet<Collider2D>();
        readonly HashSet<IMoveSpeedEffect> slowedTargets = new HashSet<IMoveSpeedEffect>();
        float appliedSlowAmount;
        bool isActive;
        
        public Vector2 CenterPosition { get; private set;}

        public void Initialize(Data d, Level level, Vector2 center)
        {
            m_data = d;
            m_level = level;
            appliedSlowAmount = m_data.SlowAmount(level.Value);

            CenterPosition = center;
            transform.position = center;
            AdjustScale(m_data.CircleTarget.ModifiedRadius(level.Value) * 2f);   // 円の直径に合わせてスケールを調整
            Activate();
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
            elapsedTime += Time.deltaTime;
            if(elapsedTime > m_data.Duration(m_level.Value)) Deactivate();
            else
            {
                float slowAmount = m_data.SlowAmount(m_level.Value);
                if (slowAmount != appliedSlowAmount)
                {
                    foreach (var effect in slowedTargets)
                    {
                        if (Enemy.IsDestroyed(effect)) continue;
                        effect.ResetMoveSpeedEffect(appliedSlowAmount, true);
                        effect.SetMoveSpeedEffect(slowAmount, true);
                    }
                    appliedSlowAmount = slowAmount;
                }

                Collider2D[] currentTargets = GetCircleAllColliders();
                foreach (var target in currentTargets)
                {
                    if (target == null || !m_targets.Add(target)) continue;
                    foreach (var effect in target.GetComponents<IMoveSpeedEffect>())
                    {
                        if (slowedTargets.Add(effect))
                            effect.SetMoveSpeedEffect(appliedSlowAmount, true);
                    }
                }
            }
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

        void ClearSlowEffects()
        {
            foreach (var effect in slowedTargets)
            {
                if (!Enemy.IsDestroyed(effect))
                    effect.ResetMoveSpeedEffect(appliedSlowAmount, true);
            }
            slowedTargets.Clear();
            m_targets.Clear();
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