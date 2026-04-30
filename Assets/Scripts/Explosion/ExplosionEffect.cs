using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    List<ParticleSystem> particles = new List<ParticleSystem>();
    float explosionRadius = 1f;


    void Awake()
    {
        particles = GetComponentsInChildren<ParticleSystem>().ToList();
    }

    public void Initialize(float _explosionRadius)
    {
        explosionRadius = _explosionRadius;

        // 爆発範囲の大きさを調整
        foreach(ParticleSystem p in particles)
        {
            p.transform.localScale = new Vector3(explosionRadius, explosionRadius, 1f);
        }
    }

    void Update()
    {
        // 全てのパーティクルが停止しているか確認する
        particles.RemoveAll(particle => particle.isStopped);

        if(particles.Count == 0) Destroy(gameObject);
    }

    /// <summary>
    /// ターゲットにヒットした情報を取得する
    /// </summary>
    Collider2D[] GetHitTarget()
    {
        Collider2D[] col = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        return col;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}