using System.Collections.Generic;
using Skill.Constants;
using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentBombDataSO", menuName = "BombCharacteristic/AttachmentBombDataSO")]
public class AttachmentBombDataSO : BombCharacteristicSO
{
    [SerializeField] GameObject attachmentObj;
    [SerializeField] MultiEffect multiEffect;
    [SerializeField] Explosion explosion;
    public MultiEffect MultiEffect => multiEffect;
    public Explosion Explosion => explosion;
    public GameObject AttachmentObj => attachmentObj;

    public override bool IsMaxLevel(int level) => multiEffect.IsMax(level);
    public override int GetMaxLevel() => multiEffect.MaxLevel;

    public int GetAttachmentCount(int level) => multiEffect.GetMultiCount(level);
    public override string GetDescription()
    {
        return $"粘着爆弾を敵に付着させ一気に爆発する。\n" +
        $"レベルごとに<color=red>({multiEffect.ToLevelText()})</color>個付着。\n" +
        $"爆発は<color=yellow>{explosion.ExplosionDelay}秒後</color>。";
    }

}