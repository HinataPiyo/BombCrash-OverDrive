namespace Skill.ChainVoltex
{
    using UnityEngine;

    public class Effect : EffectBase, ICircleDamageable, ISAdjustScaleable
    {
        Data m_data;
        bool isActivate = false;
        Collider2D[] m_targets;
        float elapsedTime = 0f;

        public Vector2 CenterPosition { get; private set;}

        public void Initialize(Data data, Vector2 center)
        {
            m_data = data;
            CenterPosition = center;
            transform.position = CenterPosition;
            AdjustScale(m_data.Radius * 2f);   // 円の直径に合わせてスケールを調整
            Activate();
        }

        /// <summary>
        /// 効果範囲とSpriteのサイズを合わせるためにスケールを調整する
        /// </summary>
        public void AdjustScale(float scale)
        {
            base_Sprite.localScale = new Vector3(scale, scale, 1f);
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
                    // DataのPowerに従って吸い寄せる強さを調整する
                    target.transform.position = Vector2.MoveTowards(target.transform.position, CenterPosition, m_data.Power * Time.deltaTime);
                    target.GetComponent<IPlayerAffectable>().SetAffectedByPlayer(true);   // 対象がプレイヤーに影響を受ける場合はフラグを立てる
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
            return Physics2D.OverlapCircleAll(CenterPosition, m_data.Radius, m_data.TargetLayer);
        }

        /// <summary>
        /// エフェクトのアクティブ化処理
        /// </summary>
        protected override void Activate()
        {
            Collider2D[] targets = GetCircleAllColliders();
            isActivate = true;
            m_targets = targets;
        }

        /// <summary>
        /// エフェクトの非アクティブ化処理
        /// 対象への影響を解除し、エフェクトオブジェクトを破壊する
        /// </summary>
        protected override void Deactivate()
        {
            // 対象のプレイヤーへの影響を解除
            // 敵が途中で破壊された場合など、m_targetsがnullの可能性があるため、nullチェックを行う
            if(m_targets != null)
                foreach (var target in m_targets) target?.GetComponent<IPlayerAffectable>().SetAffectedByPlayer(false);

            isActivate = false;
            m_targets = null;
            base_Anim.SetTrigger("Close");
        }

        void OnDrawGizmos()
        {
            if(m_data != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(CenterPosition, m_data.Radius);
            }
        }
    }
}