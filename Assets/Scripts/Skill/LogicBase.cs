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
        bool isStopped = false;
        public int Level { get; protected set; } = 0;

        public abstract SkillBaseSO GetSkillData();
        // 派生クラスで実装しCooldown()を呼び出し、HnadlerでUpdateCooldown()を呼び出す形にする
        public abstract void UpdateCooldown();

        /// <summary>
        /// スキルのクールダウン処理
        /// </summary>
        protected virtual void Cooldown(SkillBaseSO baseSO)
        {
            isStopped = GameManager.Instance.State != GameState.Playing;
            if(!isStopped) isStopped = true;

            elapsedTime += Time.deltaTime;
            if(elapsedTime >= baseSO.cooldown)
            {
                if(isStopped) return;

                FireSkill();
                elapsedTime = 0f;
            }
        }
        
        public abstract void FireSkill();       // スキル発動の処理
        public abstract void LevelUp();         // スキルレベルアップの処理
    }

}