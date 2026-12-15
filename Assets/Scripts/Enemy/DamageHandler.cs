using GlobalConstants;
using UnityEngine;

public class DamageHandler : MonoBehaviour, IAssinShield, IExposeEffect
{
    [SerializeField] GameObject shieldEffect;
    [SerializeField, Min(0f)] float recentDamageDuration = 0.5f;

    float maxDurability;
    float currentDurability;
    // 最後にダメージを受けた時間
    double lastDamageTime = double.NegativeInfinity;
    // 最近ダメージを受けたかどうか
    bool hasTakenDamage => Time.timeAsDouble - lastDamageTime < recentDamageDuration;

    public event System.Action m_hitAnim;
    public event System.Action<Vector2, float, bool> m_onDamage;
    public event System.Action m_dieAction;
    public event System.Action<Vector2> OnShieldBreak;

    public bool HasShield { get; private set; } = false;
    public bool IsChained { get; private set; } = false;
    public bool IsDead { get; private set; }

    // --- 弱点露出 ---
    float percent_exposedEffect;
    public bool IsExposed { get; private set; } = false;
    public void SetExposedEffect(float percent, bool exposed)
    {
        IsExposed = exposed;
        percent_exposedEffect = percent;
    }
    public void ResetExposeEffect()
    {
        percent_exposedEffect = 0;
        IsExposed = false;
    }

    // ---

    public void Initialize(float _maxDurability)
    {
        maxDurability = _maxDurability;
        currentDurability = maxDurability;
        lastDamageTime = double.NegativeInfinity;
        IsDead = false;
    }

    /// <summary>
    /// ダメージの受け取り処理
    /// </summary>
    /// <param name="damage">ダメージ量</param>
    public void TakeDamage(float damage)
    {
        if (IsDead || GameManager.Instance.IsGamePaused) return;

        // シールドがある場合は消費してダメージ無効
        if (HasShield)
        {
            SetShield(false);
            return;
        }

        // 詳細なダメージ情報

        float finalDamage = damage * (1f + percent_exposedEffect);
        currentDurability = Enemy.GetDurabilityAfterDamage(maxDurability, currentDurability, finalDamage, percent_exposedEffect);

        Debug.Log($"final damage: {finalDamage}, before damage {damage}, exposed {percent_exposedEffect}"
                + $" / Dur current{currentDurability}/ max {maxDurability}");
        bool killedByThisHit = currentDurability <= 0f;
        if (killedByThisHit) IsDead = true;

        // 最近ダメージを受けたかどうか確認
        bool wasRecentlyDamaged = hasTakenDamage;
        lastDamageTime = Time.timeAsDouble;
        m_onDamage?.Invoke(transform.position, finalDamage, wasRecentlyDamaged);

        if (killedByThisHit)
        {
            m_dieAction?.Invoke();
            return;
        }

        if (!IsDead) m_hitAnim?.Invoke();
    }

    public void SetShield(bool active)
    {
        HasShield = active;
        shieldEffect.SetActive(active);
        if (!active) OnShieldBreak?.Invoke(transform.position);
    }
}