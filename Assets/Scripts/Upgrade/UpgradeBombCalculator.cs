
public class UpgradeBombCalculator
{
    public enum UpgradeType { Strength, ThrowPower, ThrowDuration, ExplosionRadius }
    public BombCharacteristicSO CharacteristicSO { get; private set; } = null;
    public int StrengthLevel { get; private set; }
    public int ThrowPowerLevel { get; private set; }
    public int ThrowDurationLevel { get; private set; }
    public int ExplosionRadiusLevel { get; private set; }

    public static readonly string MaxLevelText = "MAX";

    // レベルアップ処理
    public void LevelUp(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: StrengthLevel++; break;
            case UpgradeType.ThrowPower: ThrowPowerLevel++; break;
            case UpgradeType.ThrowDuration: ThrowDurationLevel++; break;
            case UpgradeType.ExplosionRadius: ExplosionRadiusLevel++; break;
        }
    }

    // 現在のレベル取得
    public int GetLevel(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: return StrengthLevel;
            case UpgradeType.ThrowPower: return ThrowPowerLevel;
            case UpgradeType.ThrowDuration: return ThrowDurationLevel;
            case UpgradeType.ExplosionRadius: return ExplosionRadiusLevel;
        }
        return 0;
    }

    // コスト取得
    public int GetCost(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: return GetStrengthCost();
            case UpgradeType.ThrowPower: return GetThrowPowerCost();
            case UpgradeType.ThrowDuration: return GetThrowDurationCost();
            case UpgradeType.ExplosionRadius: return GetExplosionRadiusCost();
        }
        return 0;
    }

    public string GetParam(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: return GetStringStrength();
            case UpgradeType.ThrowPower: return GetStringThrowPower();
            case UpgradeType.ThrowDuration: return GetStringThrowDuration();
            case UpgradeType.ExplosionRadius: return GetStringExplosionRadius();
        }
        return "";
    }

    // 攻撃力は除外
    public bool IsMaxLevel(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: return StrengthLevel >= 99;
            case UpgradeType.ThrowPower: return ThrowPowerLevel >= ThrowPowerValues.Length - 1;
            case UpgradeType.ThrowDuration: return ThrowDurationLevel >= ThrowDurationValues.Length - 1;
            case UpgradeType.ExplosionRadius: return ExplosionRadiusLevel >= ExplosionRadiusValues.Length - 1;
        }
        
        return false;
    }

#region BombCharacteristicLevel
    static readonly int BombCharacteristicLevelUpInterval = 1;
    public int BombCharacteristicLevel { get; private set; } = 0;
    public bool IsMaxBombCharacteristicLevel => BombCharacteristicLevel >= CharacteristicSO.GetMaxLevel();
    public void BombCharacteristicLevelUp(int current)
    {
        if(IsMaxBombCharacteristicLevel) return;

        if(current % BombCharacteristicLevelUpInterval == 0)
            BombCharacteristicLevel++;
    }
#endregion

#region Strength
    // 10%ずつ上昇
    static readonly float RawStrength = 10f;
    public float GetStrengthByLevel() => RawStrength + 0.8f * StrengthLevel;
    static readonly int BaseStrengthCost = 10;
    public int GetStrengthCost() => BaseStrengthCost * (StrengthLevel + 1);
    public string GetStringStrength() => GetStrengthByLevel() + "dmg";
#endregion

#region ThrowPower
    public static readonly float[] ThrowPowerValues = { 7f, 8f, 9f, 10f, 11f };
    public float GetThrowPowerByLevel() => ThrowPowerValues[ThrowPowerLevel];
    public static readonly int[] ThrowPowerCost = { 50, 100, 180, 260, 350 };
    public int GetThrowPowerCost() => ThrowPowerCost[ThrowPowerLevel];
    static readonly float[] DisplayThrowPower = { 10f, 8f, 7f, 5f, 4f };
    // 爆弾を軽量化している設定
    public string GetStringThrowPower() =>  DisplayThrowPower[ThrowPowerLevel] + "kg";
#endregion

#region ThrowDuration
    public static readonly float[] ThrowDurationValues = { 0.5f, 0.75f, 1f, 1.25f, 1.5f };
    public float GetThrowDurationByLevel() => ThrowDurationValues[ThrowDurationLevel];
    public static readonly int[] ThrowDurationCost = { 60, 120, 200, 320, 450 };
    public int GetThrowDurationCost() => ThrowDurationCost[ThrowDurationLevel];
    public string GetStringThrowDuration() => GetThrowDurationByLevel() + "s";
#endregion

#region ExplosionRadius
    public static readonly float[] ExplosionRadiusValues = { 1f, 1.15f, 1.25f, 1.35f, 1.5f };
    public float GetExplosionRadiusByLevel() => ExplosionRadiusValues[ExplosionRadiusLevel];
    public static readonly int[] ExplosionRadiusCost = { 70, 140, 250, 380, 500 };
    public int GetExplosionRadiusCost() => ExplosionRadiusCost[ExplosionRadiusLevel];
    public string GetStringExplosionRadius() => GetExplosionRadiusByLevel() + "m";
#endregion

    public void SetBombCharacteristic(BombCharacteristicSO so) => CharacteristicSO = so;
}