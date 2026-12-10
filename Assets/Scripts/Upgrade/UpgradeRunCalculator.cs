public class UpgradeRunCalculator
{
    public int CurrentLevel { get; private set; } = 0;
    public UpgradeBombCalculator Bomb { get; private set; }
    public event System.Action OnLevelUp;


    // 爆弾設定
    float m_currentStrength;
    float m_throwPower;             // 着弾速度
    float m_throwDuration;          // 次が投擲できるまでの時間
    float m_explosionRadius;        // 爆発範囲

    float m_moveSpeed;

    public UpgradeRunCalculator(float moveSpeed)
    {
        Bomb = new UpgradeBombCalculator();
        m_currentStrength = Bomb.GetStrengthByLevel();
        m_throwPower = Bomb.GetThrowPowerByLevel();
        m_throwDuration = Bomb.GetThrowDurationByLevel();
        m_explosionRadius = Bomb.GetExplosionRadiusByLevel();

        m_moveSpeed = moveSpeed;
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
        OnLevelUp?.Invoke();

        if(Bomb.CharacteristicSO == null) return;
        Bomb.BombCharacteristicLevelUp(CurrentLevel);
    }
}