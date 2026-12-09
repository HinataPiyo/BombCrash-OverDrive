using UnityEngine;

public interface IBomb
{
    PlayerSkill SkillType { get; }
    UpgradeRunCalculator Upgrader { get; }
    void Initialize(UpgradeRunCalculator upgrader);
    void Detonate(Vector3 position);
}