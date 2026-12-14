using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine;

/// <summary>
/// 粘着爆弾の概要
/// 敵にくっついて爆発する
/// 爆発は遅延する
/// くっついた敵が死ぬと爆発する
/// </summary>
public class AttachmentBomb : MonoBehaviour, IBomb
{
    [SerializeField] AttachmentBombDataSO data;
    public BombCharacteristic SkillType { get; } = BombCharacteristic.AttachmentBomb;
    public UpgradeRunCalculator Upgrader { get; private set; }
    List<GameObject> attachments = new List<GameObject>();
    EnemyController target;
    int level;
    bool detonated;

    void Start()
    {
        Upgrader = GameManager.Instance.RunCalculator;
    }

    public void IsEnabled(bool enabled) => this.enabled = enabled;

    public void Detonate(Transform firstHit)
    {
        if (firstHit == null) return;

        EnemyController enemy = firstHit.GetComponent<EnemyController>();
        DamageHandler damageHandler = firstHit.GetComponent<DamageHandler>();
        if (enemy == null || damageHandler == null)
        {
            Debug.LogError("粘着爆弾の対象にEnemyControllerまたはDamageHandlerがありません。", firstHit);
            return;
        }
        if (damageHandler.IsDead) return;

        // 着弾後に投擲した爆弾が破棄されても、遅延処理を継続する。
        GameObject host = new GameObject("AttachmentBomb");
        AttachmentBomb activeBomb = host.AddComponent<AttachmentBomb>();
        activeBomb.data = data;
        activeBomb.Upgrader = Upgrader;
        activeBomb.Attach(enemy);
    }

    /// <summary>
    /// 敵にくっつく処理
    /// </summary>
    /// <param name="enemy">対象</param>
    void Attach(EnemyController enemy)
    {
        target = enemy;
        level = Upgrader.Bomb.BombCharacteristicLevel;
        for (int i = 0; i < data.GetAttachmentCount(level); i++)
        {
            GameObject attachmentObj = Instantiate(data.AttachmentObj, enemy.transform);
            attachmentObj.GetComponentInChildren<SpriteRenderer>().sortingOrder = enemy.GetComponent<SortingGroup>().sortingOrder + 1;
            attachmentObj.transform.localPosition = GetRandomInside(enemy.Size);
            attachmentObj.transform.localRotation = GetRandomRotation();
            attachments.Add(attachmentObj);
        }

        target.OnDie += DetonateAttachments;
        StartCoroutine(DetonateDelay());
    }

    /// <summary>
    /// 遅延後に爆発する
    /// </summary>
    IEnumerator DetonateDelay()
    {
        yield return new WaitForSeconds(data.Explosion.ExplosionDelay);
        if (target != null) DetonateAttachments();
        else Destroy(gameObject);
    }

    /// <summary>
    /// 生成したアタッチメントボムを爆発させていく処理
    /// </summary>
    void DetonateAttachments()
    {
        if (detonated) return;
        detonated = true;
        if (target != null) target.OnDie -= DetonateAttachments;

        foreach (GameObject att in attachments) Explosion(att);
        attachments.Clear();
        Destroy(gameObject);
    }

    /// <summary>
    /// 爆発単体処理
    /// </summary>
    /// <param name="att">アタッチメント</param>
    void Explosion(GameObject att)
    {
        if (att == null) return;

        Bomb.ExplosionEffect explosion = Instantiate(data.Explosion.Prefab, att.transform.position, Quaternion.identity);
        Destroy(att);
        float damage = data.Explosion.ModifiedStrength(Upgrader.GetStrength(), level);
        explosion.Initialize(data.Explosion.ModifiedRadius(level), damage);
    }

    void OnDestroy()
    {
        if (target != null) target.OnDie -= DetonateAttachments;
        foreach (GameObject att in attachments)
        {
            if (att != null) Destroy(att);
        }
    }

    Vector2 GetRandomInside(Vector2 size)
    {
        return new Vector2(Random.Range(-size.x/2, size.x/2), Random.Range(-size.y/2, size.y/2));
    }

    Quaternion GetRandomRotation() => Quaternion.Euler(0, 0, Random.Range(0, 360));
}