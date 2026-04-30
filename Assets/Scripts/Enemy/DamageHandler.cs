using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    float maxDurability;
    float currentDurability;
    System.Action m_hitAnim;

    public void Initialize(float _maxDurability, System.Action hitAnim)
    {
        maxDurability = _maxDurability;
        currentDurability = maxDurability;
        m_hitAnim = hitAnim;
    }

    /// <summary>
    /// ダメージの受け取り処理
    /// </summary>
    /// <param name="damage">ダメージ量</param>
    public void TakeDamage(float damage)
    {
        currentDurability = Mathf.Clamp(currentDurability - damage, 0f, maxDurability);

        Debug.Log("Durability: " + currentDurability);

        if(currentDurability <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        m_hitAnim.Invoke();
    }
}