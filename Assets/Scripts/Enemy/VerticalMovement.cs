using UnityEngine;

public class VerticalMovement : MonoBehaviour, IEnemyModule
{
    public EnemyDataSO DataSO { get; private set; }

    public EnemyType Type { get; private set; } = EnemyType.UpDown;

    float moveSpeed;
    bool isUp;

    public void Initialize(EnemyDataSO data, float _moveSpeed)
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
        if (transform.position.y > EnemySpawnController.I.SpawnArea.maxY) isUp = false;
        else if (transform.position.y < EnemySpawnController.I.SpawnArea.minY) isUp = true;
    }

}