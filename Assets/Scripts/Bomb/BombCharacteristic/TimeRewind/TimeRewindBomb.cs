using TMPro;
using UnityEngine;

/// <summary>
/// 爆弾が着弾し初めにヒットした敵の時間を巻き戻す
/// </summary>
public class TimeRewindBomb : MonoBehaviour, IBomb
{
    [SerializeField] TimeRewindDataSO data;
    public BombCharacteristic SkillType { get; } = BombCharacteristic.TimeRewind;
    public UpgradeRunCalculator Upgrader { get; private set; }

    void Start()
    {
        Upgrader = GameManager.Instance.RunCalculator;
    }

    public void IsEnabled(bool enabled) => this.enabled = enabled;

    public void Detonate(Transform firstHit)
    {
        int level = Upgrader.Bomb.BombCharacteristicLevel;

        // 巻き戻すか判定
        // bool isRewind = Random.value < data.RewindRate(level);
        // if(!isRewind) return;

        // ! テストで絶対に成功
        float rewindTime = data.RewindTime(level);
        ITimeRewindEffect effect = firstHit.GetComponent<ITimeRewindEffect>();
        if(effect != null) effect.TimeRewind(rewindTime);

        GameObject obj = Instantiate(data.RewindEffect, firstHit);
        obj.GetComponentInChildren<TextMeshPro>().text = "+" + rewindTime.ToString("F1");
        obj.GetComponentInChildren<Animator>().SetTrigger("popup");
    }
}