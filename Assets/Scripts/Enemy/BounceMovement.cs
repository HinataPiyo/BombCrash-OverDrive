using UnityEngine;

public class BounceMovement : MonoBehaviour, IEnemyModule
{
    public EnemyDataSO.CopyData DataSO { get; private set; }

    public MovementType Type { get; private set; } = MovementType.Bounce;
    float moveSpeed;
    Vector2 direction;

    public void Initialize(EnemyDataSO.CopyData data, float _moveSpeed)
    {
        DataSO = data;
        moveSpeed = _moveSpeed;
        direction = Random.insideUnitCircle.normalized; // ランダムな方向
    }

    public void mUpdate(float deltaTime)
    {
        transform.Translate(direction * moveSpeed * deltaTime);

        // もし画面端に行ったら反転する
        if (transform.position.x > EnemySpawnController.Instance.SpawnArea.maxX || transform.position.x < EnemySpawnController.Instance.SpawnArea.minX)
            direction.x = -direction.x;
        if (transform.position.y > EnemySpawnController.Instance.SpawnArea.maxY || transform.position.y < EnemySpawnController.Instance.SpawnArea.minY)
            direction.y = -direction.y;
    }

    public void SetEnabled(bool enabled)
    {
        this.enabled = enabled;
    }
}