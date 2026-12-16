using UnityEngine;
using GlobalConstants;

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
        [SerializeField] SkillBaseSO Data;
        float elapsedTime = 0f;
        public Level CurrentLevel { get; protected set; } = new Level(0, SkillBaseSO.MaxLevel);
        public T GetSkillData<T>() where T : SkillBaseSO => Data as T;

        void Awake()
        {
            elapsedTime = Data.cooldown;        // 初期化でクールダウン済みにする
        }

        // 派生クラスで実装しCooldown()を呼び出し、HnadlerでUpdateCooldown()を呼び出す形にする
        public bool UpdateCooldown() => Cooldown();
        protected float GetBaseStrength() => GameManager.Instance.RunCalculator.GetStrength();

        /// <summary>
        /// スキルのクールダウン処理
        /// </summary>
        protected virtual bool Cooldown()
        {
            if (GameManager.Instance.IsGamePaused) return false;

            elapsedTime += Time.deltaTime;
            if (elapsedTime >= Data.cooldown)
            {
                FireSkill();
                elapsedTime = 0f;
                return true;
            }
            
            return false;
        }

        public abstract void FireSkill();       // スキル発動の処理
        public void LevelUp()
        {
            if (CurrentLevel.IsMax()) return;
            CurrentLevel.LevelUp();
        }
    }
}