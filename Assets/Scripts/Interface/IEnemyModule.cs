public interface IEnemyModule
{
    EnemyDataSO.CopyData DataSO { get; }
    MovementType Type { get; }
    void Initialize(EnemyDataSO.CopyData data, float moveSpeed);
    void mUpdate(float deltaTime);
    void SetEnabled(bool enabled);

}