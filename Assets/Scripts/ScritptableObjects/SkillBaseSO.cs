using UnityEngine;

public interface ICircleTargetable {
    LayerMask TargetLayer { get; }
    float Radius { get; }
}

public interface IDurationable {
    float Duration { get; }
}
public interface IPowerable {
    float Power { get; }
}

public interface IEffectSpawnMarginable {   // エフェクトのスポーン位置にマージンを設ける必要があるか
    float SpawnMargin { get; }
}
public abstract class SkillBaseSO : ScriptableObject
{
    public static readonly int MaxLevel = 5;
    public string skillName;
    public Sprite icon;
    public float cooldown;
    public abstract string GetDescription();
}