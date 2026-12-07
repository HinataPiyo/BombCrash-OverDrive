using UnityEngine;

public class VerticalMovement : MonoBehaviour, IEnemyModule
{
    public EnemyDataSO.CopyData DataSO { get; private set; }

    public MovementType Type { get; private set; } = MovementType.UpDown;

    float moveSpeed;
    bool isUp;

    public void Initialize(EnemyDataSO.CopyData data, float _moveSpeed)
    {
        DataSO = data;
        moveSpeed = _moveSpeed;
        isUp = Random.Range(0, 2) == 0;
    }

    public void mUpdate(float deltaTime)
    {
        float direction = isUp ? 1 : -1;
        transform.Translate(Vector2.up * direction * moveSpeed * deltaTime);

        // もし画面端に行ったら反転する
        if (transform.position.y > EnemySpawnController.Instance.SpawnArea.maxY) isUp = false;
        else if (transform.position.y < EnemySpawnController.Instance.SpawnArea.minY) isUp = true;
    }

    public void SetEnabled(bool enabled)
    {
        this.enabled = enabled;
    }
}