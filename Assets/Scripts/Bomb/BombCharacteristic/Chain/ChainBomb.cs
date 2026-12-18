using System.Collections.Generic;
using UnityEngine;

// チェーン爆弾の処理
public class ChainBomb : MonoBehaviour, IBomb
{
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] ChainLine chainLine;
    [SerializeField] ChainDataSO chainData;
    int currentChainCount = 0;
    ChainLine line;
    // ヒット済みの敵を管理
    readonly HashSet<Collider2D> hitEnemies = new HashSet<Collider2D>();
    public BombCharacteristic SkillType { get; } = BombCharacteristic.Chain;
    public UpgradeRunCalculator Upgrader { get; private set; }

    void Start()
    {
        Upgrader = GameManager.Instance.RunCalculator;
        currentChainCount = 0;
        line = null;
        hitEnemies.Clear();
    }

    public void IsEnabled(bool enabled) => this.enabled = enabled;
    
    public void Detonate(Transform firstHit)
    {
        if (firstHit == null) return;

        currentChainCount = 0;
        line = null;
        hitEnemies.Clear();

        Collider2D firstHitCollider = firstHit.GetComponent<Collider2D>();
        if (firstHitCollider != null)
        {
            hitEnemies.Add(firstHitCollider);
        }

        DetonateFrom(firstHit);
    }

    void DetonateFrom(Transform firstHit)
    {
        int level = Upgrader.Bomb.BombCharacteristicLevel;
        // チェーン爆発の最大回数を超えていないか確認
        if (currentChainCount >= chainData.MultiEffect.GetMultiCount(level)) return;

        Collider2D hit = FindNearestUnhitEnemy(firstHit.position);
        if (hit != null)
        {
            // この爆弾では同じ敵を再度攻撃しない
            hitEnemies.Add(hit);
            DamageHandler damageHandler = hit.GetComponent<DamageHandler>();
            if (line == null)
            {
                line = Instantiate(chainLine, firstHit.position, Quaternion.identity);
                line.Initialize(chainData.MultiEffect.GetMultiCount(level), firstHit.position);
            }

            if (damageHandler != null)
            {
                damageHandler.TakeDamage(Upgrader.GetStrength() * 0.5f);       // チェーン爆発のダメージは通常の75%とする例
                currentChainCount++;
                line.SetLinePosition(currentChainCount, hit.transform.position);
                DetonateFrom(hit.transform); // 再帰的にチェーン爆発を発生させる
                Bomb.ExplosionEffect effect = Instantiate(chainData.ExplosionEffectPrefab, hit.transform.position, Quaternion.identity).GetComponent<Bomb.ExplosionEffect>();
                effect.Initialize(chainData.ChainRadius(Upgrader.Bomb.BombCharacteristicLevel) * 0.25f, false); // チェーン爆発のエフェクトを生成（攻撃判定なし）

                Debug.DrawLine(firstHit.position, hit.transform.position, Color.green, 1f); // デバッグ用の線を描画
            }
        }
    }

    /// <summary>
    /// 指定位置から最も近い未ヒットの敵を探す
    /// </summary>
    /// <param name="position">探索開始位置</param>
    /// <returns>最も近い敵のコライダー</returns>
    Collider2D FindNearestUnhitEnemy(Vector3 position)
    {
        Collider2D nearest = null;
        float nearestSqr = float.MaxValue;
        foreach (var c in Physics2D.OverlapCircleAll(position, chainData.ChainRadius(Upgrader.Bomb.BombCharacteristicLevel), enemyLayer))
        {
            if (c == null || hitEnemies.Contains(c)) continue;
            float sqr = ((Vector2)c.transform.position - (Vector2)position).sqrMagnitude;
            if (sqr < nearestSqr)
            {
                nearestSqr = sqr;
                nearest = c;
            }
        }
        return nearest;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        float radius;
        if(Upgrader == null || Upgrader.Bomb == null) radius = 1f;
        else radius = chainData.ChainRadius(Upgrader.Bomb.BombCharacteristicLevel);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}