using GlobalConstants;
using UnityEngine;

public class DamageHandler : MonoBehaviour, IAssinShield, IExposeEffect
{
    [SerializeField] GameObject shieldObj;

    float maxDurability;
    float currentDurability;

    public event System.Action m_hitAnim;
    public event System.Action<Vector2, float> m_onDamage;
    public event System.Action m_dieAction;
    public event System.Action<Vector2> OnShieldBreak;

    public bool HasShield { get; private set; } = false;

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
    }

    /// <summary>
    /// ダメージの受け取り処理
    /// </summary>
    /// <param name="damage">ダメージ量</param>
    public void TakeDamage(float damage)
    {
        if (GameManager.Instance.IsGamePaused) return;

        // シールドがある場合は消費してダメージ無効
        if (HasShield)
        {
            SetShield(false);
            return;
        }

        Debug.Log($"<color=red>Damage: {damage} / Expose: {percent_exposedEffect} / ApplyExpose: {damage * (1 + percent_exposedEffect)} </color>");
        currentDurability = Enemy.GetApplyDamage(maxDurability, currentDurability, damage, percent_exposedEffect);
        m_onDamage?.Invoke(transform.position, damage);

        if (currentDurability <= 0f)
        {
            m_dieAction?.Invoke();
            return;
        }

        m_hitAnim?.Invoke();
    }

    public void SetShield(bool active)
    {
        HasShield = active;
        shieldObj.SetActive(active);
        if (!active) OnShieldBreak?.Invoke(transform.position);
    }
}