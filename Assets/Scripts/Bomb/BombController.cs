using UnityEngine;

public class BombController : MonoBehaviour
{
    static readonly float HalfPoint = 0.3f;

    [SerializeField] float scaleUpSpeed = 2f;
    [SerializeField] float maxScale = 1f;
    [SerializeField] float defaultScale = 0.5f;
    Vector3 explosionPoint;
    GameObject explosionPrefab;
    float scaleProgress;
    IBomb useSkill;
    public UpgradeRunCalculator Upgrade { get; private set; }

    public void Initialize(Vector2 _explosionPoint, GameObject _explosionPrefab, UpgradeRunCalculator upgrader)
    {
        explosionPoint = _explosionPoint;
        explosionPrefab = _explosionPrefab;
        Upgrade = upgrader;
        scaleProgress = 0f;
        transform.localScale = new Vector3(defaultScale, defaultScale, 1f);
        
        // プレイヤーのスキルに対応するIBombを取得して初期化する
        IBomb[] skills = GetComponents<IBomb>();
        if(Upgrade.Bomb.CharacteristicSO == null) return;

        foreach(var s in skills)
        {
            if(s.SkillType == Upgrade.Bomb.CharacteristicSO.type) 
            {
                useSkill = s;
                useSkill.IsEnabled(true);
                break;
            }
        }
    }

    void Update()
    {
        // ゲームオーバーで投げた後でも消すようにする
        if(GameManager.Instance.State == GameState.Result)
        {
            Destroy(gameObject);
            return;
        }

        Move();
        UpdateScale();
    }

    /// <summary>
    /// 移動処理(爆弾が爆発点に向かう)
    /// </summary>
    void Move()
    {
        Vector3 dis = explosionPoint - transform.position;
        transform.position += dis * Upgrade.GetThrowPower() * Time.deltaTime;
    }

    /// <summary>
    /// 演出として大きさを変化させる
    /// </summary>
    void UpdateScale()
    {
        // Upgrade.GetThrowPower()により、着弾速度を調整
        float throwSpeedMultiplier = Upgrade.GetThrowPower() / UpgradeBombCalculator.ThrowPowerValues[0];
        scaleProgress = Mathf.Clamp01(scaleProgress + scaleUpSpeed * throwSpeedMultiplier * Time.deltaTime);
        float traveled = scaleProgress;
        float scale;

        if (traveled < HalfPoint)
        {
            // 前半: defaultScale → maxScale
            scale = defaultScale + (maxScale - defaultScale) * (traveled / HalfPoint);
        }
        else
        {
            // 後半: maxScale → defaultScale (イーズイン)
            float t = (traveled - HalfPoint) / (1f - HalfPoint);
            scale = maxScale + (defaultScale - maxScale) * (t * t);
        }

        transform.localScale = new Vector3(scale, scale, 1f);

        if (scale <= defaultScale)
        {
            Explosion();
            // gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 爆発処理
    /// </summary>
    void Explosion()
    {
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Bomb.ExplosionEffect effect = explosion.GetComponent<Bomb.ExplosionEffect>();
        effect.Initialize(Upgrade.GetExplosionRadius(), Upgrade.GetStrength());
        CameraShake.I.Shake(0.1f, 1f, 1f);
        AudioManager.Instance.BombExplosion();

        Collider2D firstHit = effect.GetFirstHitTarget();
        if(firstHit != null) useSkill?.Detonate(firstHit.transform.position);
    }
}