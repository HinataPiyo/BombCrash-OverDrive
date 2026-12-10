using UnityEngine;

// チェーン爆弾の処理
public class ChainBomb : MonoBehaviour, IBomb
{
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] ChainLine chainLine;
    [SerializeField] ChainDataSO chainData;
    int currentChainCount = 0;
    ChainLine line;
    public BombCharacteristic SkillType { get; private set; } = BombCharacteristic.Chain;
    public UpgradeRunCalculator Upgrader { get; private set; }

    void Start()
    {
        Upgrader = GameManager.Instance.RunCalculator;
        currentChainCount = 0;
        line = null;
    }

    public void IsEnabled(bool enabled) { this.enabled = enabled; }
    
    public void Detonate(Vector3 position)
    {
        // チェーン爆発の最大回数を超えていないか確認
        if (currentChainCount >= chainData.chainMaxCount[Upgrader.Bomb.BombCharacteristicLevel]) return;

        Collider2D hit = Physics2D.OverlapCircle(position, chainData.chainRadius, enemyLayer);
        if (hit != null)
        {
            DamageHandler damageHandler = hit.GetComponent<DamageHandler>();
            if (line == null)
            {
                line = Instantiate(chainLine, position, Quaternion.identity);
                line.Initialize(chainData.chainMaxCount[Upgrader.Bomb.BombCharacteristicLevel], position);
            }

            if (damageHandler != null)
            {
                damageHandler.TakeDamage(Upgrader.GetStrength() * 0.5f);       // チェーン爆発のダメージは通常の75%とする例
                currentChainCount++;
                line.SetLinePosition(currentChainCount, hit.transform.position);
                Detonate(hit.transform.position); // 再帰的にチェーン爆発を発生させる
                Bomb.ExplosionEffect effect = Instantiate(chainData.explosionEffectPrefab, hit.transform.position, Quaternion.identity).GetComponent<Bomb.ExplosionEffect>();
                effect.Initialize(chainData.chainRadius * 0.25f, false); // チェーン爆発のエフェクトを生成（攻撃判定なし）

                Debug.DrawLine(position, hit.transform.position, Color.green, 1f); // デバッグ用の線を描画
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chainData.chainRadius);
    }
}