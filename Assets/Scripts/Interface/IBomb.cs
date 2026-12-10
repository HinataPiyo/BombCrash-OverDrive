using UnityEngine;

public interface IBomb
{
    BombCharacteristic SkillType { get; }
    UpgradeRunCalculator Upgrader { get; }
    void IsEnabled(bool enabled);
    void Detonate(Vector3 position);
}