using System.Net.Security;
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
        float elapsedTime = 0f;
        // 派生クラスで実装しCooldown()を呼び出し、HnadlerでUpdateCooldown()を呼び出す形にする
        public abstract void UpdateCooldown();
        protected virtual void Cooldown(SkillBaseSO baseSO)
        {
            elapsedTime += Time.deltaTime;
            if(elapsedTime >= baseSO.cooldown)
            {
                FireSkill();
                elapsedTime = 0f;
            }
        }
        
        public abstract void FireSkill();
    }

}