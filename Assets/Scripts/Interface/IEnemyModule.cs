public interface IEnemyModule
{
    EnemyDataSO DataSO { get; }
    EnemyType Type { get; }
    void Initialize(EnemyDataSO data, float moveSpeed);
    void mUpdate(float deltaTime);

}