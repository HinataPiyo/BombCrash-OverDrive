using GlobalConstants;
using UnityEngine;

namespace Skill.GravityNova
{
    /// <summary>
    /// GameObject_Prefabにアタッチ
    /// メインスキルと分離させるため
    /// </summary>
    public class SubEffect : MonoBehaviour
    {
        public Vector2 CenterPosition { get; private set;}
        float elapsedTime = 0;
        int detonateCount = 0;
        Constants.Explosion m_explosion;
        Level level;
        float damage;

        public void Initialize(Level level, Vector2 center, Constants.Explosion explosion, float damage)
        {
            CenterPosition = center;
            m_explosion = explosion;
            this.level = level;
            this.damage = damage;
        }

        void Update()
        {
            elapsedTime += Time.deltaTime;
            if(elapsedTime >= m_explosion.ExplosionDelay)
            {
                Detonate();
                elapsedTime = 0f;   // 爆発の遅延時間ごとに爆発させるため、経過時間をリセット
                if(detonateCount >= m_explosion.ModifiedDetonateCount(level.Value))
                {
                    Destroy(gameObject);   // 一定回数爆発させたらオブジェクトを破壊
                }
            }
        }

        /// <summary>
        /// 爆発させる処理
        /// </summary>
        void Detonate()
        {
            detonateCount++;
            Bomb.ExplosionEffect explosion = Instantiate(m_explosion.Prefab, CenterPosition, Quaternion.identity);
            explosion.Initialize(m_explosion.ModifiedRadius(level.Value), damage);
            CameraShake.I.Shake(0.1f, 0.5f);
        }
    }
}