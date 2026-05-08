using UnityEngine;

public interface ICircleDamageable
{
    Vector2 CenterPosition { get; }
    Collider2D GetCircleCollider();
    Collider2D[] GetCircleAllColliders();
}

public interface IActivatable
{
    void Activate();
    void Deactivate();
}

namespace Skill
{    
    /// <summary>
    /// スキルの基底クラス
    /// </summary>
    public abstract class LogicBase : MonoBehaviour
    {
        public abstract void FireSkill();
    }

}