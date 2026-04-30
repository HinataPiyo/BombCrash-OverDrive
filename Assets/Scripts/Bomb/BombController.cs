using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class BombController : MonoBehaviour
{
    static readonly float HalfPoint = 0.3f;
    static readonly float DestroyTargetToDistance = 0.1f;

    [SerializeField] float scaleUpSpeed = 2f;
    [SerializeField] float maxScale = 1f;
    [SerializeField] float defaultScale = 0.5f;
    float throwPower;
    Vector3 explosionPoint;
    float scaleProgress;

    public void Initialize(Vector2 _explosionPoint, float _throwPower)
    {
        explosionPoint = _explosionPoint;
        throwPower = _throwPower;
        transform.localScale = new Vector3(defaultScale, defaultScale, 1f);
    }

    void Update()
    {
        Move();
        UpdateScale();
    }

    /// <summary>
    /// 移動処理(爆弾が爆発点に向かう)
    /// </summary>
    void Move()
    {
        Vector3 dis = explosionPoint - transform.position;
        transform.position += dis * throwPower * Time.deltaTime;
    }

    /// <summary>
    /// 演出として大きさを変化させる
    /// </summary>
    void UpdateScale()
    {
        float currentDis = Vector3.Distance(transform.position, explosionPoint);
        scaleProgress = Mathf.Clamp01(scaleProgress + scaleUpSpeed * Time.deltaTime);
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

        if (currentDis <= DestroyTargetToDistance)
        {
            Destroy(gameObject);
        }
    }
}