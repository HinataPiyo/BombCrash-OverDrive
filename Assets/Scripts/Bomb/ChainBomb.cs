using UnityEngine;

public class ChainBomb : MonoBehaviour, IBomb
{
    [SerializeField] float chainRadius = 1f;
    [SerializeField] float chainDamage = 1f;
    [SerializeField] LayerMask enemyLayer;
    public static readonly int[] ChainMaxCount = { 1, 3, 5, 8, 12 };
    int currentChainCount = 0;
    public PlayerSkill SkillType { get; private set; } = PlayerSkill.Chain;
    public UpgradeCalculator Upgrader { get; private set; }

    public void Initialize(UpgradeCalculator upgrader)
    {
        Upgrader = upgrader;
        currentChainCount = 0;
    }

    public void Detonate(Vector3 position)
    {
        if(currentChainCount >= ChainMaxCount[Upgrader.CurrentPlayerSkillLevel]) return;

        Collider2D hit = Physics2D.OverlapCircle(position, chainRadius, enemyLayer);
        if (hit != null)
        {
            DamageHandler damageHandler = hit.GetComponent<DamageHandler>();

            if (damageHandler != null)
            {
                damageHandler.TakeDamage(chainDamage);
                Detonate(hit.transform.position); // 再帰的にチェーン爆発を発生させる
                Debug.DrawLine(position, hit.transform.position, Color.green, 1f); // デバッグ用の線を描画
                currentChainCount++;

                Debug.Log("ChainBomb detonated at: " + hit.transform.position + " | Current Chain Count: " + currentChainCount);
            }
        }
    }
}