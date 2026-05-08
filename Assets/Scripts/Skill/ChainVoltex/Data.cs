using UnityEngine;
using Skill.Constants;

[CreateAssetMenu(fileName = "ChainVoltex", menuName = "SkillData/ChainVoltex")]
public class Data : SkillBaseSO, ICircleTargetable, IDurationable, IPowerable, IEffectSpawnMarginable, IExplosionable
{
    // ベースとなる値
    [SerializeField] Explosion explosion;
    [SerializeField] CircleTarget circleTarget;
    [SerializeField] Duration duration;
    [SerializeField] Power power;
    [SerializeField] float base_SpawnMargin;    // エフェクトのスポーン位置にマージンを設ける

    // ISkillTypeableの実装
    public override SkillType SkillType => SkillType.ChainVoltex;

    // インターフェースの実装
    public CircleTarget CircleTarget => circleTarget;
    public Duration Duration => duration;
    public Power Power => power;
    public Explosion Explosion => explosion;

    /// <summary>
    /// スキルのレベルに応じて、各種パラメータを成長させるためのセットアップ関数。
    /// </summary>
    public override void SetUp(int skillLevel = 0)
    {
        SkillInterfaceBase[] skillDataArray = { circleTarget, duration, power, explosion };
        foreach (var skillData in skillDataArray) {
            skillData.SetLevel(skillLevel);
        }
    }

    public float SpawnMargin => base_SpawnMargin;

    public override string GetDescription()
    {
        return "敵を吸い寄せ、破壊時に周囲を巻き込む連鎖爆発を起こす。";
    }
}