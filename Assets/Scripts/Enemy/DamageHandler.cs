using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    float maxDurability;
    float currentDurability;

    public event System.Action m_hitAnim;
    public event System.Action<Vector2, float> m_onDamage;
    public event System.Action m_dieAction;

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
        if(GameManager.Instance.State != GameState.Playing) return;
        
        currentDurability = Mathf.Clamp(currentDurability - damage, 0f, maxDurability);
        m_onDamage?.Invoke(transform.position, damage);

        if(currentDurability <= 0f)
        {
            m_dieAction?.Invoke();
            return;
        }

        m_hitAnim?.Invoke();
    }
}