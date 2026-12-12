using Skill;
using UnityEngine;

public interface IEffectSpawnMarginable {   // エフェクトのスポーン位置にマージンを設ける必要があるか
    float SpawnMargin { get; }
}

public interface ISkillTypeable {
    SkillType SkillType { get; }
}

public enum SkillType { CountSnipe, CountStop, GravityNova, SlowField, Mine, Expose, }

public abstract class SkillBaseSO : ScriptableObject, ISkillTypeable
{
    public static readonly int MaxLevel = 5;
    public string skillName;
    public Sprite icon;
    public float cooldown;
    [SerializeField] EffectBase effect;
    public abstract SkillType SkillType { get; }
    public abstract void SetUp(int skillLevel = 0);
    public abstract string GetDescriptionByLevel(int skillLevel);
    public T GetEffect<T>() where T : EffectBase => effect as T;
}

/// <summary>
/// スキルのレベルを管理するクラスを実装。
/// </summary>
[System.Serializable]
public class SkillInterfaceBase
{
    public int Level { get; private set; } = 0;
    public void SetLevel(int level) {
        Level = level;
    }
}