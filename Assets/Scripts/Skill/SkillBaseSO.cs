using Skill;
using Skill.Constants;
using UnityEngine;

public enum SkillType { CountSnipe, TimeLock, GravityNova, SlowField, Mine, Expose, }

public abstract class SkillBaseSO : ScriptableObject
{
    public static readonly int MaxLevel = 4; // レベル1～5に対応する0始まりの最大値
    [SerializeField] EffectBase effect;

    [Header("基本情報")]
    public string skillName;
    public Sprite icon;

    [Header("スキル発動までの待機時間")]
    public float cooldown;

    [Header("持続時間の設定")]
    [SerializeField, Range(0.01f, 5f)] float baseDuration;       // 基本持続時間
    [SerializeField, Range(0f, 2f)] float durationGrowthRate;    // 例えば0.1ならレベル1ごとに10%増加する
    public float Duration(int level) => SkillUtils.GetValueByLevel(baseDuration, durationGrowthRate, level);

    [Header("エフェクトのスポーン位置にマージンを設定")]
    [SerializeField] float spawnMargin;
    public float SpawnMargin => spawnMargin;

    public abstract SkillType SkillType { get; }
    public abstract string GetDescriptionByLevel(int skillLevel);
    public T GetEffect<T>() where T : EffectBase => effect as T;
}