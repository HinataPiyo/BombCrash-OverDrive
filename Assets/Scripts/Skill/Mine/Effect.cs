using GlobalConstants;
using UnityEngine;

namespace Skill.Mine
{
    public class Effect : EffectBase, IAdjustScaleable, ICircleDamageable
    {
        public Vector2 CenterPosition { get => transform.position; }
        Data m_data;
        float damage;

        public void Initialize(Data data, Level level, float dmg)
        {
            m_data = data;
            m_level = level;
            damage = dmg;

            AdjustScale(m_data.CircleTarget.BaseRadius);
        }
        
        protected override void OnTick()
        {
            Collider2D target = GetCircleCollider();

            if(target != null)
            {
                Activate();
            }
        }

        /// <summary>
        /// 効果範囲とSpriteのサイズを合わせるためにスケールを調整する
        /// </summary>
        public void AdjustScale(float scale)
        {
            base_Sprite.localScale = new Vector3(scale, scale, 1f);
        }

        public Collider2D GetCircleCollider()
        {
            return Physics2D.OverlapCircle(CenterPosition, m_data.CircleTarget.BaseRadius, m_data.CircleTarget.TargetLayer);;
        }

        /// <summary>
        /// 中心点を基準とした円形の範囲内にある全てのCollider2Dを取得する
        /// </summary>
        public Collider2D[] GetCircleAllColliders()
        {
            return null;
        }

        protected override void Activate()
        {
            Bomb.ExplosionEffect effect = Instantiate(m_data.Explosion.Prefab, transform.position, Quaternion.identity);
            effect.Initialize(m_data.Explosion.ModifiedRadius(m_level.Value), damage);
            isActive = true;

            Deactivate();
        }

        protected override void Deactivate()
        {
            Destroy(gameObject);
            isActive = false;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, m_data.CircleTarget.BaseRadius);
        }
    }
}