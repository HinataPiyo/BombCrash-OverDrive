using GlobalConstants;
using UnityEngine;

[System.Serializable]
public class UpgradeBombCalculator
{
    public enum UpgradeType { Strength, ThrowPower, ThrowDuration, ExplosionRadius }
    public BombCharacteristicSO CharacteristicSO { get; private set; } = null;
    public Level StrengthLevel { get; private set; } = new Level(0, MaxLevelStrength);
    public Level ThrowPowerLevel { get; private set; } = new Level(0, MaxLevelThrowPower);
    public Level ThrowDurationLevel { get; private set; } = new Level(0, MaxLevelThrowDuration);
    public Level ExplosionRadiusLevel { get; private set; } = new Level(0, MaxLevelExplosionRadius);

    public static readonly string MaxLevelText = "MAX";

    // レベルアップ処理
    public void LevelUp(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: StrengthLevel.LevelUp(); break;
            case UpgradeType.ThrowPower: ThrowPowerLevel.LevelUp(); break;
            case UpgradeType.ThrowDuration: ThrowDurationLevel.LevelUp(); break;
            case UpgradeType.ExplosionRadius: ExplosionRadiusLevel.LevelUp(); break;
        }
    }

    // 現在のレベル取得
    public int GetLevel(UpgradeType type)
    {
        switch(type)
        {
            case UpgradeType.Strength: return StrengthLevel.Value;
            case UpgradeType.ThrowPower: return ThrowPowerLevel.Value;
            case UpgradeType.ThrowDuration: return ThrowDurationLevel.Value;
            case UpgradeType.ExplosionRadius: return ExplosionRadiusLevel.Value;
        }
        return 0;
    }

    public void SetLevel(UpgradeType type, int level)
    {
        switch(type)
        {
            case UpgradeType.Strength: StrengthLevel.SetValue(level); break;
            case UpgradeType.ThrowPower: ThrowPowerLevel.SetValue(level); break;
            case UpgradeType.ThrowDuration: ThrowDurationLevel.SetValue(level); break;
            case UpgradeType.ExplosionRadius: ExplosionRadiusLevel.SetValue(level); break;
        }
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
            case UpgradeType.Strength: return StrengthLevel.IsMax();
            case UpgradeType.ThrowPower: return ThrowPowerLevel.IsMax();
            case UpgradeType.ThrowDuration: return ThrowDurationLevel.IsMax();
            case UpgradeType.ExplosionRadius: return ExplosionRadiusLevel.IsMax();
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
    static readonly int BombCharacteristicLevelUpInterval = 3;
    public int BombCharacteristicLevel { get; private set; } = 0;
    public bool IsMaxBombCharacteristicLevel => BombCharacteristicLevel >= CharacteristicSO.GetMaxLevel();
    public void BombCharacteristicLevelUp(int current)
    {
        if(IsMaxBombCharacteristicLevel) return;

        if((current + 1) % BombCharacteristicLevelUpInterval == 0)
            BombCharacteristicLevel++;
    }

    public void ResetLevel() { BombCharacteristicLevel = 0; }
#endregion

#region Strength
    // 10%ずつ上昇
    static readonly int MaxLevelStrength = 99;
    static readonly float RawStrength = 10f;
    public float GetStrengthByLevel() => RawStrength + 0.8f * StrengthLevel.Value;
    static readonly int BaseStrengthCost = 250;
    static readonly int MaxStrengthCost = 10000;
    static readonly int StrengthCostLinearIncrement = 15;
    // 7分プレイの報酬を目安に、最終強化を10,000以内に抑えつつ後半の費用を増やす。
    public int GetStrengthCost()
    {
        int maxPurchasableLevel = MaxLevelStrength - 1;
        int level = Mathf.Min(StrengthLevel.Value, maxPurchasableLevel);
        float progress = (float)level / maxPurchasableLevel;
        int growth = MaxStrengthCost - BaseStrengthCost - StrengthCostLinearIncrement * maxPurchasableLevel;
        return BaseStrengthCost + StrengthCostLinearIncrement * level + Mathf.RoundToInt(growth * Mathf.Pow(progress, 4));
    }
    public string GetStringStrength() => GetStrengthByLevel() + "dmg";
#endregion

#region ThrowPower
    static readonly int MaxLevelThrowPower = 4;
    public static readonly float[] ThrowPowerValues = { 5f, 7f, 8f, 10f, 12f };
    public float GetThrowPowerByLevel() => ThrowPowerValues[ThrowPowerLevel.Value];
    public static readonly int[] ThrowPowerCost = { 275, 350, 450, 575, 575 };
    public int GetThrowPowerCost() => ThrowPowerCost[ThrowPowerLevel.Value];
    static readonly float[] DisplayThrowPower = { 10f, 8f, 7f, 5f, 4f };
    // 爆弾を軽量化している設定
    public string GetStringThrowPower() =>  DisplayThrowPower[ThrowPowerLevel.Value] + "kg";
#endregion

#region ThrowDuration
    static readonly int MaxLevelThrowDuration = 4;
    public static readonly float[] ThrowDurationValues = { 1.5f, 1.25f, 1f, 0.75f, 0.5f };
    public float GetThrowDurationByLevel() => ThrowDurationValues[ThrowDurationLevel.Value];
    public static readonly int[] ThrowDurationCost = { 325, 450, 625, 850, 850 };
    public int GetThrowDurationCost() => ThrowDurationCost[ThrowDurationLevel.Value];
    public string GetStringThrowDuration() => GetThrowDurationByLevel() + "s";
#endregion

#region ExplosionRadius
    static readonly int MaxLevelExplosionRadius = 4;
    public static readonly float[] ExplosionRadiusValues = { 0.8f, 1f, 1.2f, 1.35f, 1.5f };
    public float GetExplosionRadiusByLevel() => ExplosionRadiusValues[ExplosionRadiusLevel.Value];
    public static readonly int[] ExplosionRadiusCost = { 350, 475, 650, 850, 850 };
    public int GetExplosionRadiusCost() => ExplosionRadiusCost[ExplosionRadiusLevel.Value];
    public string GetStringExplosionRadius() => $"{GetExplosionRadiusByLevel() * 2f:0.##}m";
#endregion

    public void SetBombCharacteristic(BombCharacteristicSO so) => CharacteristicSO = so;

    public void DebugMaxOutEvent()
    {
        // StrengthLevel = new Level(MaxLevelStrength, MaxLevelStrength);
        // ThrowPowerLevel = new Level(MaxLevelThrowPower, MaxLevelThrowPower);
        // ThrowDurationLevel = new Level(MaxLevelThrowDuration, MaxLevelThrowDuration);
        // ExplosionRadiusLevel = new Level(MaxLevelExplosionRadius, MaxLevelExplosionRadius);
    }
}