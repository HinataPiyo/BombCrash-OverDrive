using UnityEngine;

[CreateAssetMenu(fileName = "ChainVoltex", menuName = "SkillData/ChainVoltex")]
public class Data : SkillBaseSO, ICircleTargetable, IDurationable, IPowerable, IEffectSpawnMarginable
{
    [SerializeField] LayerMask targetLayer;
    [SerializeField] float radius;
    [SerializeField] float duration;
    [SerializeField] float power;       // 吸い寄せる力
    [SerializeField] float spawnMargin;    // エフェクトのスポーン位置にマージンを設ける

    public LayerMask TargetLayer => targetLayer;
    public float Radius => radius;

    public float Duration => duration;

    public float Power => power;
    public float SpawnMargin => spawnMargin;


    public override string GetDescription()
    {
        return "敵を吸い寄せ、破壊時に周囲を巻き込む連鎖爆発を起こす。";
    }
}