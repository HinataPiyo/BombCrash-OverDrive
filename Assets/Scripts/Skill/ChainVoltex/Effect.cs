namespace Skill.ChainVoltex
{
    using UnityEngine;

    public class Effect : EffectBase, ICircleDamageable
    {
        Data m_data;

        bool isActivate = false;
        Collider2D[] m_targets;
        float elapsedTime = 0f;

        public void Initialize(Data data)
        {
            m_data = data;
            Activate();
        }

        void Update()
        {
            elapsedTime += Time.deltaTime;
            if(elapsedTime >= m_data.Duration)
            {
                Deactivate();       // 一定時間経過で非アクティブ化
                return;
            }

            // アクティブな間、対象を吸い寄せる
            if(isActivate)
            {
                foreach (Collider2D target in m_targets)
                {
                    // 吸い寄せる処理
                    target.transform.position = Vector2.MoveTowards(target.transform.position, m_data.Center, 0.1f);
                }
            }
        }

        public Collider2D GetCircleCollider()
        {
            return null;
        }

        public Collider2D[] GetCircleAllColliders()
        {
            return Physics2D.OverlapCircleAll(m_data.Center, m_data.Radius, m_data.TargetLayer);
        }

        protected override void Activate()
        {
            Collider2D[] targets = GetCircleAllColliders();
            isActivate = true;
            m_targets = targets;
        }

        protected override void Deactivate()
        {
            isActivate = false;
            m_targets = null;
        }
    }
}