using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class UpgradeRunCalculator
{
    public int CurrentLevel { get; private set; } = 0;
    public int CurrentPlayerSkillLevel { get; private set; } = 0;
    static readonly int PlayerSkillLevelUpInterval = 5;    // プレイヤースキルのレベルアップ間隔
    float m_currentStrength;
    float m_moveSpeed;
    public PlayerSkill m_playerSkill { get; private set; }

    // 爆弾設定
    float m_throwPower = 10f;          // 着弾速度
    float m_throwDuration = 1f;        // 次が投擲できるまでの時間
    float m_explosionRadius = 1f;      // 爆発範囲

    // その他の係数があれば追加

    public UpgradeRunCalculator(
        float currentStrength,
        float moveSpeed,
        float throwPower,
        float throwDuration,
        float explosionRadius,
        PlayerSkill playerSkill
    )
    {
        m_currentStrength = currentStrength;
        m_moveSpeed = moveSpeed;
        m_throwPower = throwPower;
        m_throwDuration = throwDuration;
        m_explosionRadius = explosionRadius;
        m_playerSkill = playerSkill;
    }

    public float GetMoveSpeed()
    {
        return m_moveSpeed;
    }

    public float GetStrength()
    {
        return m_currentStrength;
    }

    public float GetThrowPower()
    {
        return m_throwPower;
    }

    public float GetThrowDuration()
    {
        return m_throwDuration;
    }

    public float GetExplosionRadius()
    {
        return m_explosionRadius;
    }

    /// <summary>
    /// レベルアップ処理
    /// </summary>
    public void LevelUp()
    {
        CurrentLevel++;
        PlayerSkillLevelUp();
        Debug.Log("Level Up! Current Level: " + CurrentLevel + " | Player Skill Level: " + CurrentPlayerSkillLevel);
    }

    /// <summary>
    /// プレイヤースキルのレベルアップ処理
    /// </summary>
    public void PlayerSkillLevelUp()
    {
        // プレイヤースキルのレベルアップは、CurrentLevelがPlayerSkillLevelUpIntervalの倍数になるたびに行う
        if(CurrentLevel % PlayerSkillLevelUpInterval == 0)
        {
            // プレイヤースキルのレベルを上げる
            CurrentPlayerSkillLevel++;
        }
    }
}