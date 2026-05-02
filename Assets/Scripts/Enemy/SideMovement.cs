using UnityEngine;

public class SideMovement : MonoBehaviour, IEnemyModule
{
    public EnemyDataSO DataSO { get; private set; }

    public EnemyType Type { get; private set; } = EnemyType.LeftRight;
    float moveSpeed;
    bool isRight;

    public void Initialize(EnemyDataSO data, float _moveSpeed)
    {
        DataSO = data;
        moveSpeed = _moveSpeed;
        isRight = Random.Range(0, 2) == 0;
    }

    public void mUpdate(float deltaTime)
    {
        float direction = isRight ? 1 : -1;
        transform.Translate(Vector2.right * direction * moveSpeed * deltaTime);

        // もし画面端に行ったら反転する
        if (transform.position.x > EnemySpawnController.I.SpawnArea.maxX) isRight = false;
        else if (transform.position.x < EnemySpawnController.I.SpawnArea.minX) isRight = true;
    }

}