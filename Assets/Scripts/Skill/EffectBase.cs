using UnityEngine;


// 効果範囲とSpriteのサイズを合わせるためにスケールを調整する
public interface ISAdjustScaleable {
    void AdjustScale(float scale);
}

namespace Skill
{
    /// <summary>
    /// Animator使用時はAnimatorコンポーネントがアタッチされているオブジェクトに
    /// 必ずAnimationEndDestroy.csをアタッチすること
    /// </summary>
    public class EffectBase : MonoBehaviour
    {
        [SerializeField] protected Animator base_Anim;
        [SerializeField] protected Transform base_Sprite;
        protected virtual void Activate() { }
        protected virtual void Deactivate() { }
    }
}