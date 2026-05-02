public interface IEnemyModule
{
    EnemyDataSO DataSO { get; }
    EnemyType Type { get; }
    void Initialize(EnemyDataSO data);
    void mUpdate(float deltaTime);

}