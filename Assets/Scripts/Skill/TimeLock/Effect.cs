using UnityEngine;
using GlobalConstants;

namespace Skill.TimeLock
{
    public class Effect : EffectBase
    {
        Data m_data;
        float lockTime = 0f;
        Transform target;
        ICountStopEffect countStop;
        bool isReleaseAnimation = false;
        static readonly float releaseDelay = 0.25f;      // 解除アニメーション後
        
        public void Initialize(Data data, Level level, Transform target)
        {
            m_data = data;
            m_level = level;
            this.target = target;
            lockTime = m_data.Duration(level.Value);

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

            if(elapsedTime >= lockTime + releaseDelay)
            {
                Deactivate();
            }
            else if(elapsedTime >= lockTime)
            {
                if(!isReleaseAnimation)
                {
                    base_Anim.SetTrigger("close");
                    isReleaseAnimation = true;
                }
            }
        }

        void Tracking()
        {
            if(target != null)
                transform.position = target.position;   // ターゲットの位置にエフェクトを追従させる
        }

        protected override void Activate()
        {
            countStop = target.GetComponent<ICountStopEffect>();
            if (countStop == null)
            {
                Debug.LogError("対象にカウント停止コンポーネントがありません。", this);
                base_Anim.SetTrigger("close");
                return;
            }

            isActive = true;
            countStop.SetCountStop(true);
            base_Anim.SetTrigger("popup");
        }

        protected override void Deactivate()
        {
            if (!isActive) return;
            ReleaseTarget();
        }

        void OnDisable()
        {
            ReleaseTarget();
        }

        void ReleaseTarget()
        {
            if (!isActive) return;
            isActive = false;
            if (target != null && !(countStop is Object component && component == null))
                countStop.SetCountStop(false);
        }
    }
}