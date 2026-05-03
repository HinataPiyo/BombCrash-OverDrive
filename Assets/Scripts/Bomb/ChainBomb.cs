using UnityEngine;

public class ChainBomb : MonoBehaviour, IBomb
{
    [SerializeField] float chainRadius = 1f;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] ChainLine chainLine;
    [SerializeField] GameObject explosionEffectPrefab;
    public static readonly int[] ChainMaxCount = { 1, 3, 5, 8, 12 };
    int currentChainCount = 0;
    ChainLine line;
    public PlayerSkill SkillType { get; private set; } = PlayerSkill.Chain;
    public UpgradeCalculator Upgrader { get; private set; }

    public void Initialize(UpgradeCalculator upgrader)
    {
        Upgrader = upgrader;
        currentChainCount = 0;
        line = null;
    }

    public void Detonate(Vector3 position)
    {
        // チェーン爆発の最大回数を超えていないか確認
        if (currentChainCount >= ChainMaxCount[Upgrader.CurrentPlayerSkillLevel]) return;

        Collider2D hit = Physics2D.OverlapCircle(position, chainRadius, enemyLayer);
        if (hit != null)
        {
            DamageHandler damageHandler = hit.GetComponent<DamageHandler>();
            if (line == null)
            {
                line = Instantiate(chainLine, transform.position, Quaternion.identity);
                line.Initialize(ChainMaxCount[Upgrader.CurrentPlayerSkillLevel], position);
            }

            if (damageHandler != null)
            {
                damageHandler.TakeDamage(Upgrader.GetStrength() * 0.75f);       // チェーン爆発のダメージは通常の75%とする例
                currentChainCount++;
                line.SetLinePosition(currentChainCount, hit.transform.position);
                Detonate(hit.transform.position); // 再帰的にチェーン爆発を発生させる
                ExplosionEffect effect = Instantiate(explosionEffectPrefab, hit.transform.position, Quaternion.identity).GetComponent<ExplosionEffect>();
                effect.Initialize(chainRadius * 0.25f, false); // チェーン爆発のエフェクトを生成（攻撃判定なし）

                Debug.DrawLine(position, hit.transform.position, Color.green, 1f); // デバッグ用の線を描画
                Debug.Log("ChainBomb detonated at: " + hit.transform.position + " | Current Chain Count: " + currentChainCount);
            }
        }
    }
}