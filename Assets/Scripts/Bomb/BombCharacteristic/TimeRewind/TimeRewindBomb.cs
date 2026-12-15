using TMPro;
using UnityEngine;

/// <summary>
/// 爆弾が着弾し全てヒットした敵の時間を巻き戻す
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
        bool isRewind = Random.value < data.RewindRate(level);
        if(!isRewind) return;
        
        float rewindTime = data.RewindTime(level);
        float radius = Upgrader.Bomb.GetExplosionRadiusByLevel();

        // 着弾した爆弾の周囲の敵（爆発範囲参照）を全て取得
        Collider2D[] hits = Physics2D.OverlapCircleAll(firstHit.position, radius); 
        foreach(var h in hits)
        {
            ITimeRewindEffect effect = h.GetComponent<ITimeRewindEffect>();
            if(effect != null) effect.TimeRewind(rewindTime);
        }

        GameObject obj = Instantiate(data.RewindEffect, firstHit);
        obj.GetComponentInChildren<TextMeshPro>().text = "+" + rewindTime.ToString("F1");
        obj.GetComponentInChildren<Animator>().SetTrigger("popup");
    }
}