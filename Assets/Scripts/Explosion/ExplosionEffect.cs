namespace Bomb
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class ExplosionEffect : MonoBehaviour
    {
        [SerializeField] LayerMask targetLayer;
        List<ParticleSystem> particles = new List<ParticleSystem>();
        float m_explosionRadius = 1f;
        float m_strength = 1f;
        bool m_isAttakable = true;
        Collider2D[] hits;


        void Awake()
        {
            particles = GetComponentsInChildren<ParticleSystem>().ToList();
        }

        public void Initialize(float _explosionRadius, float strength)
        {
            m_explosionRadius = _explosionRadius;
            m_strength = strength;

            // 爆発範囲の大きさを調整
            foreach (ParticleSystem p in particles)
            {
                p.transform.localScale = new Vector3(m_explosionRadius, m_explosionRadius, 1f);
            }

            ApplyDamage(GetHitTarget());
        }


        public void Initialize(float _explosionRadius, bool isAttakable = true, float strength = 0f)
        {
            m_explosionRadius = _explosionRadius;
            m_strength = strength;
            m_isAttakable = isAttakable;

            // 爆発範囲の大きさを調整
            foreach (ParticleSystem p in particles)
            {
                p.transform.localScale = new Vector3(m_explosionRadius, m_explosionRadius, 1f);
            }

            // 攻撃可能フラグが経っていればターゲットにダメージを与える
            if (m_isAttakable) ApplyDamage(GetHitTarget());
        }

        void Update()
        {
            // 全てのパーティクルが停止しているか確認する
            particles.RemoveAll(particle => particle.isStopped);

            if (particles.Count == 0) Destroy(gameObject);
        }

        public Collider2D GetFirstHitTarget()
        {
            if (hits != null && hits.Length > 0)
            {
                return hits[0];
            }
            return null;
        }

        /// <summary>
        /// ターゲットにヒットした情報を取得する
        /// </summary>
        Collider2D[] GetHitTarget()
        {
            hits = Physics2D.OverlapCircleAll(transform.position, m_explosionRadius, targetLayer);
            return hits;
        }

        void ApplyDamage(Collider2D[] col)
        {
            foreach (Collider2D c in col)
            {
                c.GetComponent<DamageHandler>().TakeDamage(m_strength);
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, m_explosionRadius);
        }
    }
}