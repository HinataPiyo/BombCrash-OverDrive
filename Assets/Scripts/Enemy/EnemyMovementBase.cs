using UnityEngine;

public abstract class EnemyMovementBase : MonoBehaviour, IEnemyModule, IMoveSpeedEffect
{
    public EnemyDataSO.CopyData DataSO { get; private set; }

    public abstract MovementType Type { get; }
    float moveSpeed;
    protected Vector2 direction;
    protected float percent_MoveSpeedEffect;
    int slowEffectCount;
    public bool IsSlowed => slowEffectCount > 0;

    public virtual void Initialize(EnemyDataSO.CopyData data, float _moveSpeed)
    {
        DataSO = data;
        moveSpeed = _moveSpeed;
        direction = Random.insideUnitCircle.normalized; // ランダムな方向
    }

    protected float GetMoveSpeed() => moveSpeed * Mathf.Max(0f, 1 + percent_MoveSpeedEffect);

    public abstract void mUpdate(float deltaTime);

    public void SetEnabled(bool enabled)
    {
        this.enabled = enabled;
    }

    /// <summary>
    /// 移動速度の増減を適用する
    /// </summary>
    /// <param name="percent">0.1なら10%の増減</param>
    public void SetMoveSpeedEffect(float percent, bool isSlow)
    {
        percent_MoveSpeedEffect += isSlow ? -percent : percent;
        if (isSlow) slowEffectCount++;
    }

    public void ResetMoveSpeedEffect(float percent, bool isSlow)
    {
        if (isSlow)
        {
            if (slowEffectCount == 0)
            {
                Debug.LogWarning("解除する鈍足効果がありません。", this);
                return;
            }
            slowEffectCount--;
        }
        percent_MoveSpeedEffect -= isSlow ? -percent : percent;
    }
}