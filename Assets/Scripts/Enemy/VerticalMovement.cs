using UnityEngine;

public class VerticalMovement : EnemyMovementBase
{
    public override MovementType Type => MovementType.UpDown;
    bool isUp = true;

    public override void Initialize(EnemyDataSO.CopyData data, float moveSpeed)
    {
        base.Initialize(data, moveSpeed);
        isUp = Random.Range(0, 2) == 0;
    }

    public override void mUpdate(float deltaTime)
    {
        float direction = isUp ? 1 : -1;
        transform.Translate(Vector2.up * direction * GetMoveSpeed() * deltaTime);

        // もし画面端に行ったら反転する
        if (transform.position.y > EnemySpawnController.Instance.SpawnArea.maxY) isUp = false;
        else if (transform.position.y < EnemySpawnController.Instance.SpawnArea.minY) isUp = true;
    }
}