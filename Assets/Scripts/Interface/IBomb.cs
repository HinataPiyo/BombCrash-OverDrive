using UnityEngine;

public interface IBomb
{
    BombCharacteristic SkillType { get; }
    UpgradeRunCalculator Upgrader { get; }
    void Initialize(UpgradeRunCalculator upgrader);
    void Disable();
    void Detonate(Vector3 position);
}