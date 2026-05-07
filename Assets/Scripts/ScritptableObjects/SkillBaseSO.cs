using UnityEngine;

public interface ICircleTargetable {
    LayerMask TargetLayer { get; }
    Vector2 Center { get; }
    float Radius { get; }
}

public interface IDurationable {
    float Duration { get; }
}
public interface IPowerable {
    float Power { get; }
}
public abstract class SkillBaseSO : ScriptableObject
{
    public static readonly int MaxLevel = 5;
    public string skillName;
    public abstract string GetDescription();
}