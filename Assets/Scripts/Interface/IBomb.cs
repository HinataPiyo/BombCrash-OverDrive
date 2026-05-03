using UnityEngine;

public interface IBomb
{
    PlayerSkill SkillType { get; }
    UpgradeCalculator Upgrader { get; }
    void Initialize(UpgradeCalculator upgrader);
    void Detonate(Vector3 position);
}