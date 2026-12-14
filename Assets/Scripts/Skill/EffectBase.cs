using GlobalConstants;
using UnityEngine;


// 効果範囲とSpriteのサイズを合わせるためにスケールを調整する
public interface IAdjustScaleable {
    void AdjustScale(float scale);
}

public interface ISubEffectable {
    void CreateSubEffect();
}

namespace Skill
{
    /// <summary>
    /// Animator使用時はAnimatorコンポーネントがアタッチされているオブジェクトに
    /// 必ずAnimationEndDestroy.csをアタッチすること
    /// </summary>
    public abstract class EffectBase : MonoBehaviour, IResultable
    {
        [SerializeField] protected Animator base_Anim;
        [SerializeField] protected Transform base_Sprite;
        protected Level m_level;
        protected float elapsedTime = 0f;
        protected bool isActive;

        protected float GetBaseStrength() => GameManager.Instance.RunCalculator.GetStrength();

        void Start()
        {
            ResultManager.Instance.OnTotalingResultData += OnResult;
        }

        void Update()
        {
            if(GameManager.Instance.IsGamePaused) return;

            elapsedTime += Time.deltaTime;
            OnTick();
        }

        protected abstract void OnTick();

        protected virtual void Activate() { }
        protected virtual void Deactivate() { }

        void OnDestroy()
        {
            if(ResultManager.Instance != null)
                ResultManager.Instance.OnTotalingResultData -= OnResult;
        }

        public virtual void OnResult()
        {
            Destroy(gameObject);
        }
    }
}