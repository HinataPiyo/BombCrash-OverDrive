using GlobalConstants;

public class UpgradeRunCalculator
{
    public Level PlayerCurrentLevel { get; private set; } = new Level(0, 15);
    public UpgradeBombCalculator Bomb { get; private set; }
    public event System.Action OnLevelUp;

    float m_moveSpeed;

    public void SetUpgradeBomb(UpgradeBombCalculator bomb)
    {
        Bomb = bomb;
    }

    public UpgradeRunCalculator(float moveSpeed)
    {
        if(Bomb == null) Bomb = new UpgradeBombCalculator();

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
        PlayerCurrentLevel.LevelUp();

        if (Bomb.CharacteristicSO != null)
            Bomb.BombCharacteristicLevelUp(PlayerCurrentLevel.Value);

        OnLevelUp?.Invoke();
    }

    public void Reset()
    {
        if(PlayerCurrentLevel != null)
        {
            PlayerCurrentLevel.Reset();
        }

        if(Bomb != null) Bomb.ResetLevel();
    }
}