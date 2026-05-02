using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    float maxDurability;
    float currentDurability;
    System.Action m_hitAnim;
    System.Action m_dieAction;


    public void Initialize(float _maxDurability, System.Action hitAnim, System.Action dieAction)
    {
        maxDurability = _maxDurability;
        currentDurability = maxDurability;
        m_hitAnim = hitAnim;
        m_dieAction = dieAction;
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
            m_dieAction.Invoke();
            return;
        }

        m_hitAnim.Invoke();
    }
}