using UnityEngine;

public class BounceMovement : EnemyMovementBase
{
    public override MovementType Type => MovementType.Bounce;

    public override void mUpdate(float deltaTime)
    {
        transform.Translate(direction * GetMoveSpeed() * deltaTime);

        // もし画面端に行ったら反転する
        if (transform.position.x > EnemySpawnController.Instance.SpawnArea.maxX || transform.position.x < EnemySpawnController.Instance.SpawnArea.minX)
            direction.x = -direction.x;
        if (transform.position.y > EnemySpawnController.Instance.SpawnArea.maxY || transform.position.y < EnemySpawnController.Instance.SpawnArea.minY)
            direction.y = -direction.y;
    }
}