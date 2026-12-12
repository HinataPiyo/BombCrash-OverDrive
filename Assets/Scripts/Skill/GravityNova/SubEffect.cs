using UnityEngine;

namespace Skill.GravityNova
{
    /// <summary>
    /// GameObject_Prefabにアタッチ
    /// メインスキルと分離させるため
    /// </summary>
    public class SubEffect : MonoBehaviour
    {
        Data m_data;
        public Vector2 CenterPosition { get; private set;}
        float elapsedTime = 0;
        int detonateCount = 0;
        float baseStrength;

        public void Initialize(Data data, Vector2 center, float baseStrength)
        {
            m_data = data;
            CenterPosition = center;
            this.baseStrength = baseStrength;
        }

        void Update()
        {
            elapsedTime += Time.deltaTime;
            if(elapsedTime >= m_data.Explosion.ExplosionDelay)
            {
                Detonate();
                elapsedTime = 0f;   // 爆発の遅延時間ごとに爆発させるため、経過時間をリセット
                if(detonateCount >= m_data.Explosion.ModifiedDetonateCount())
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
            Bomb.ExplosionEffect explosion = Instantiate(m_data.Explosion.Prefab, CenterPosition, Quaternion.identity);
            explosion.Initialize(m_data.Explosion.ModifiedRadius(), m_data.Explosion.ModifiedStrength(baseStrength));
            CameraShake.I.Shake(0.1f, 0.5f);
        }
    }
}