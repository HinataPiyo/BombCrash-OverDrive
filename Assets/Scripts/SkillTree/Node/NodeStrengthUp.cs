using Unity.VisualScripting;
using UnityEngine;

public class NodeStrengthUp : SkillNode
{
    [Header("強化値")]
    [SerializeField, Range(0, 10)] int value;
    [SerializeField, Range(0, 0.5f)] float percent;     // 0.1 = 10%

    public int GetValue() => value;
    public float GetPercent() => percent;

    public override string NodeDescription()
    {
        if(value > 0)
            return $"爆弾の威力が{value}上がる";
        return $"爆弾の威力が{percent*100}%上昇する";
    }
}