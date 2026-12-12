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
    public abstract class EffectBase : MonoBehaviour
    {
        [SerializeField] protected Animator base_Anim;
        [SerializeField] protected Transform base_Sprite;
        protected Level m_level;

        protected float GetBaseStrength() => GameManager.Instance.RunCalculator.GetStrength();

        void Update()
        {
            if(GameManager.Instance.IsGamePaused) return;
                OnTick();
        }

        protected abstract void OnTick();

        protected virtual void Activate() { }
        protected virtual void Deactivate() { }
    }
}