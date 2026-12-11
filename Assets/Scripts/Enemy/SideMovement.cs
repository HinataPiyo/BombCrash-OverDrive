using UnityEngine;

public class SideMovement : EnemyMovementBase
{
    public override MovementType Type => MovementType.LeftRight;
    bool isRight;

    public override void Initialize(EnemyDataSO.CopyData data, float moveSpeed)
    {
        base.Initialize(data, moveSpeed);
        isRight = Random.Range(0, 2) == 0;
    }

    public override void mUpdate(float deltaTime)
    {
        float direction = isRight ? 1 : -1;
        transform.Translate(Vector2.right * direction * GetMoveSpeed() * deltaTime);

        // もし画面端に行ったら反転する
        if (transform.position.x > EnemySpawnController.Instance.SpawnArea.maxX) isRight = false;
        else if (transform.position.x < EnemySpawnController.Instance.SpawnArea.minX) isRight = true;
    }
}