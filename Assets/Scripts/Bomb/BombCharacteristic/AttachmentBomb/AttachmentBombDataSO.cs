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
    public override int GetMaxLevel() => multiEffect.MaxMultiCount();

    public int GetAttachmentCount(int level) => multiEffect.GetMultiCount(level);

}