using UnityEngine;

[CreateAssetMenu(fileName = "ChainVoltex", menuName = "SkillData/ChainVoltex")]
public class Data : SkillBaseSO, ICircleTargetable, IDurationable, IPowerable
{
    [SerializeField] LayerMask targetLayer;
    [SerializeField] Vector2 center;
    [SerializeField] float radius;
    [SerializeField] float duration;
    [SerializeField] float power;       // 吸い寄せる力

    public LayerMask TargetLayer => targetLayer;
    public Vector2 Center => center;
    public float Radius => radius;

    public float Duration => duration;

    public float Power => power;


    public override string GetDescription()
    {
        return "敵を吸い寄せ、破壊時に周囲を巻き込む連鎖爆発を起こす。";
    }
}