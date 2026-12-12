using GlobalConstants;
using UnityEngine;

namespace Skill.CountSnipe
{
    public class Effect : EffectBase, IAdjustScaleable
    {
        Data m_data;
        bool isActivate = false;
        float elapsedTime = 0f;

        Level level;
        float damage;
        Transform target;

        public void Inicialize(Data data,Level level, Transform target, float power)
        {
            m_data = data;
            this.level = level;
            this.target = target;

            transform.position = target.position;
            damage = power;
            AdjustScale(m_data.Explosion.ModifiedRadius(level.Value));   // 円の直径に合わせてスケールを調整
            Activate();
        }
        
        protected override void OnTick()
        {
            elapsedTime += Time.deltaTime;
            Tracking();   // ターゲットにエフェクトを追従させる

            if(elapsedTime >= m_data.Duration(level.Value))
            {
                if(isActivate)
                {
                    // ダメージを与える処理
                    Bomb.ExplosionEffect explosion = Instantiate(m_data.Explosion.Prefab, transform.position, Quaternion.identity);
                    explosion.Initialize(m_data.Explosion.ModifiedRadius(level.Value), damage);
                    Deactivate();       // 一定時間経過で非アクティブ化
                }
            }
        }

        void Tracking()
        {
            if(target != null)
                transform.position = target.position;   // ターゲットの位置にエフェクトを追従させる
        }

        /// <summary>
        /// 効果範囲とSpriteのサイズを合わせるためにスケールを調整する
        /// </summary>
        public void AdjustScale(float scale)
        {
            base_Sprite.localScale = new Vector3(scale, scale, 1f);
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
            isActivate = false;
            base_Anim.SetTrigger("Close");
        }
    }
}