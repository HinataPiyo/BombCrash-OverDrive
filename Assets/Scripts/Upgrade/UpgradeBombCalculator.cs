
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

    /// <summary>
    /// 値段設定
    /// - 初期プレイで獲得できるスクラップが300~400
    /// - 1プレイごとに1レベル上げれるのが目安
    /// - 連投速度と爆発範囲は戦闘への影響が大きいため、他の強化より高く設定する
    /// - 出現数に応じて収入が増えることを想定し、レベルごとに費用を上げる
    /// </summary>
    /// 
    /// ----
    /// 出現間隔を基に試算すると、
    /// ボス戦を10秒・通常敵を全撃破・平均70～90点と仮定した場合、約60秒で300～380、120秒で620～800スクラップです。
    /// ----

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
    static readonly int BaseStrengthCost = 250;
    public int GetStrengthCost() => BaseStrengthCost + 15 * StrengthLevel;
    public string GetStringStrength() => GetStrengthByLevel() + "dmg";
#endregion

#region ThrowPower
    public static readonly float[] ThrowPowerValues = { 5f, 7f, 8f, 10f, 12f };
    public float GetThrowPowerByLevel() => ThrowPowerValues[ThrowPowerLevel];
    public static readonly int[] ThrowPowerCost = { 275, 350, 450, 575, 575 };
    public int GetThrowPowerCost() => ThrowPowerCost[ThrowPowerLevel];
    static readonly float[] DisplayThrowPower = { 10f, 8f, 7f, 5f, 4f };
    // 爆弾を軽量化している設定
    public string GetStringThrowPower() =>  DisplayThrowPower[ThrowPowerLevel] + "kg";
#endregion

#region ThrowDuration
    public static readonly float[] ThrowDurationValues = { 1.5f, 1.25f, 1f, 0.75f, 0.5f };
    public float GetThrowDurationByLevel() => ThrowDurationValues[ThrowDurationLevel];
    public static readonly int[] ThrowDurationCost = { 325, 450, 625, 850, 850 };
    public int GetThrowDurationCost() => ThrowDurationCost[ThrowDurationLevel];
    public string GetStringThrowDuration() => GetThrowDurationByLevel() + "s";
#endregion

#region ExplosionRadius
    public static readonly float[] ExplosionRadiusValues = { 0.8f, 1f, 1.2f, 1.35f, 1.5f };
    public float GetExplosionRadiusByLevel() => ExplosionRadiusValues[ExplosionRadiusLevel];
    public static readonly int[] ExplosionRadiusCost = { 350, 475, 650, 850, 850 };
    public int GetExplosionRadiusCost() => ExplosionRadiusCost[ExplosionRadiusLevel];
    public string GetStringExplosionRadius() => GetExplosionRadiusByLevel() + "m";
#endregion

    public void SetBombCharacteristic(BombCharacteristicSO so) => CharacteristicSO = so;
}