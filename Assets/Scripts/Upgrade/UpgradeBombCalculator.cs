using UnityEngine;

public class UpgradeBombCalculator
{
    public enum UpgradeType { Strength, ThrowPower, ThrowDuration, ExplosionRadius }
    public int StrengthLevel { get; private set; }
    public int ThrowPowerLevel { get; private set; }
    public int ThrowDurationLevel { get; private set; }
    public int ExplosionRadiusLevel { get; private set; }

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

#region Strength
    // 10%ずつ上昇
    public float GetStrengthByLevel() => 1 + 0.1f * StrengthLevel;
    static readonly int BaseStrengthCost = 10;
    static readonly float StrengthFactor = 0.1f;
    public int GetStrengthCost() => BaseStrengthCost * (int)(StrengthFactor * (StrengthLevel + 1));
#endregion

#region ThrowPower
    public static readonly float[] ThrowPowerValues = { 7f, 8f, 9f, 10f, 11f };
    public float GetThrowPowerByLevel() => ThrowPowerValues[ThrowPowerLevel];
    public static readonly int[] ThrowPowerCost = { 50, 100, 180, 260, 350 };
    public int GetThrowPowerCost() => ThrowPowerCost[ThrowPowerLevel];
#endregion

#region ThrowDuration
    public static readonly float[] ThrowDurationValues = { 0.5f, 0.75f, 1f, 1.25f, 1.5f };
    public float GetThrowDurationByLevel() => ThrowDurationValues[ThrowDurationLevel];
    public static readonly int[] ThrowDurationCost = { 60, 120, 200, 320, 450 };
    public int GetThrowDurationCost() => ThrowDurationCost[ThrowDurationLevel];
#endregion

#region ExplosionRadius
    public static readonly float[] ExplosionRadiusValues = { 1f, 1.15f, 1.25f, 1.35f, 1.5f };
    public float GetExplosionRadiusByLevel() => ExplosionRadiusValues[ExplosionRadiusLevel];
    public static readonly int[] ExplosionRadiusCost = { 70, 140, 250, 380, 500 };
    public int GetExplosionRadiusCost() => ExplosionRadiusCost[ExplosionRadiusLevel];
#endregion
}