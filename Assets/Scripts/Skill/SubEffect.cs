using GlobalConstants;
using UnityEngine;
using Skill.Constants;
using UnityEngine.AI;

/// <summary>
/// GameObject_Prefabにアタッチ
/// メインスキルと分離させるため
/// </summary>
public class SubEffect : MonoBehaviour
{
    public Vector2 CenterPosition { get; private set; }
    float elapsedTime = 0;
    int detonateCount = 0;
    int maxDetonateCount;
    Explosion m_explosion;
    Level level;
    float damage;

    public void Initialize(Level level, Vector2 center, Explosion explosion, float damage)
    {
        CenterPosition = center;
        m_explosion = explosion;
        this.level = level;
        this.damage = damage;
        if (!m_explosion.IsInitialDelay) elapsedTime = m_explosion.ExplosionDelay;
        maxDetonateCount = m_explosion.ModifiedDetonateCount(level.Value);
        if (maxDetonateCount == 0) Destroy(gameObject);
    }

    void Update()
    {
        if (GameManager.Instance.IsGamePaused) return;

        elapsedTime += Time.deltaTime;
        if (elapsedTime >= m_explosion.ExplosionDelay)
        {
            Detonate();
            elapsedTime = 0f;
            if (detonateCount >= maxDetonateCount) Destroy(gameObject);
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