public class UpgradeRunCalculator
{
    public int CurrentLevel { get; private set; } = 0;
    public UpgradeBombCalculator Bomb { get; private set; }
    public event System.Action OnLevelUp;

    float m_moveSpeed;

    public UpgradeRunCalculator(float moveSpeed)
    {
        Bomb = new UpgradeBombCalculator();

        m_moveSpeed = moveSpeed;
    }

    public float GetMoveSpeed()
    {
        return m_moveSpeed;
    }

    public float GetStrength()
    {
        return Bomb.GetStrengthByLevel();
    }

    public float GetThrowPower()
    {
        return Bomb.GetThrowPowerByLevel();
    }

    public float GetThrowDuration()
    {
        return Bomb.GetThrowDurationByLevel();
    }

    public float GetExplosionRadius()
    {
        return Bomb.GetExplosionRadiusByLevel();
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