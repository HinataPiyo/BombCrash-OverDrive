namespace Skill.GravityNova
{
    using System.Collections.Generic;
    using GlobalConstants;
    using UnityEngine;

    public class Effect : EffectBase, ICircleDamageable, IAdjustScaleable, ISubEffectable
    {
        [SerializeField] SubEffect subEffectPrefab;
        Data m_data;
        bool isActivate = false;
        List<Collider2D> m_targets = new List<Collider2D>();
        float elapsedTime = 0f;
        
        public Vector2 CenterPosition { get; private set;}

        public void Initialize(Data data, Level level, Vector2 center)
        {
            m_data = data;
            m_level = level;
            CenterPosition = center;
            transform.position = CenterPosition;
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
            elapsedTime += Time.deltaTime;
            if(elapsedTime >= m_data.Duration(m_level.Value))
            {
                if(isActivate) Deactivate();       // 一定時間経過で非アクティブ化
                return;
            }

            // アクティブな間、対象を吸い寄せる
            // もしAcrive中に他の敵が範囲内に入ってきた場合も吸い寄せる対象に加える
            if(isActivate)
            {
                Collider2D[] currentTargets = GetCircleAllColliders();
                // 新たに範囲内に入った対象をm_targetsに追加
                foreach (var target in currentTargets)
                {
                    if(target == null) continue;   // 破壊された敵がnullになる可能性があるため、nullチェックを行う
                    if(!m_targets.Contains(target)) m_targets.Add(target);
                }

                foreach (var target in m_targets)
                {
                    if(target == null) continue;   // 破壊された敵がnullになる可能性があるため、nullチェックを行う
                    // 吸い寄せる処理
                    // DataのPowerに従って吸い寄せる強さを調整する
                    target.transform.position = Vector2.MoveTowards(target.transform.position, CenterPosition, m_data.PullForce(m_level.Value) * Time.deltaTime);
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
            return Physics2D.OverlapCircleAll(CenterPosition, m_data.CircleTarget.ModifiedRadius(m_level.Value), m_data.CircleTarget.TargetLayer);
        }

        /// <summary>
        /// エフェクトのアクティブ化処理
        /// </summary>
        protected override void Activate()
        {
            isActivate = true;
        }

        /// <summary>
        /// エフェクトの非アクティブ化処理
        /// 対象への影響を解除し、エフェクトオブジェクトを破壊する
        /// </summary>
        protected override void Deactivate()
        {
            // 対象のプレイヤーへの影響を解除
            foreach (var target in m_targets)
            {
                if(target == null) continue;   // 破壊された敵がnullになる可能性があるため、nullチェックを行う
                target.GetComponent<IPlayerAffectable>().SetAffectedByPlayer(false);
            }

            isActivate = false;
            base_Anim.SetTrigger("Close");
            CreateSubEffect();
        }

        /// <summary>
        /// サブエフェクトの生成処理
        /// </summary>
        public void CreateSubEffect()
        {
            SubEffect subEffect = Instantiate(subEffectPrefab);
            subEffect.Initialize(m_level, CenterPosition, m_data.Explosion, GetBaseStrength());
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