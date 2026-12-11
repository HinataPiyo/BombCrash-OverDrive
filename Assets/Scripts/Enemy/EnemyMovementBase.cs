using UnityEngine;

public abstract class EnemyMovementBase : MonoBehaviour, IEnemyModule, IMoveSpeedEffect
{
    public EnemyDataSO.CopyData DataSO { get; private set; }

    public abstract MovementType Type { get; }
    float moveSpeed;
    protected Vector2 direction;
    protected float percent_MoveSpeedEffect;

    public virtual void Initialize(EnemyDataSO.CopyData data, float _moveSpeed)
    {
        DataSO = data;
        moveSpeed = _moveSpeed;
        direction = Random.insideUnitCircle.normalized; // ランダムな方向
    }

    protected float GetMoveSpeed() => moveSpeed * (1 + percent_MoveSpeedEffect);

    public abstract void mUpdate(float deltaTime);

    public void SetEnabled(bool enabled)
    {
        this.enabled = enabled;
    }

    /// <summary>
    /// スピード強化用
    /// </summary>
    /// <param name="percent">0.1なら10%増</param>
    public void SetMoveSpeedEffect(float percent) => percent_MoveSpeedEffect += percent;
    public void ResetMoveSpeedEffect(float percent) => percent_MoveSpeedEffect -= percent;
}