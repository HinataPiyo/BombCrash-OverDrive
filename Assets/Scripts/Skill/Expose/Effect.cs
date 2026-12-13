using GlobalConstants;
using UnityEngine;

namespace Skill.Expose
{
    public class Effect : EffectBase
    {
        Data m_data;
        float elapsedTime = 0f;
        float exposeTime = 0f;
        Transform target;
        IExposeEffect exposeEffect;

        bool isActive;

        public void Initialize(Data data, Level level, Transform target)
        {
            m_data = data;
            m_level = level;
            this.target = target;
            exposeTime = m_data.Duration(level.Value);

            transform.position = target.position;
            Activate();
        }

        protected override void OnTick()
        {
            if (!isActive) return;
            if (target == null)
            {
                Deactivate();
                return;
            }

            elapsedTime += Time.deltaTime;
            Tracking();

            if(elapsedTime >= exposeTime)
                Deactivate();
        }

        void Tracking()
        {
            if(target != null)
                transform.position = target.position;   // ターゲットの位置にエフェクトを追従させる
        }

        protected override void Activate()
        {
            exposeEffect = target.GetComponent<IExposeEffect>();
            if (exposeEffect == null)
            {
                Debug.LogError("対象に弱点露出コンポーネントがありません。", this);
                base_Anim.SetTrigger("close");
                return;
            }
            
            isActive = true;
            float percent = m_data.ExposeAmount(m_level.Value);
            exposeEffect.SetExposedEffect(percent, true);
            base_Anim.SetTrigger("popup");
        }

        protected override void Deactivate()
        {
            if (!isActive) return;
            ReleaseTarget();
            base_Anim.SetTrigger("close");
        }

        void OnDisable()
        {
            ReleaseTarget();
        }

        void ReleaseTarget()
        {
            if (!isActive) return;
            isActive = false;
            if (target != null && !(exposeEffect is Object component && component == null))
                exposeEffect.ResetExposeEffect();
        }
    }
}