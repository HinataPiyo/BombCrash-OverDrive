using UnityEngine;

public class SideMovement : MonoBehaviour, IEnemyModule
{
    public EnemyDataSO.CopyData DataSO { get; private set; }

    public MovementType Type { get; private set; } = MovementType.LeftRight;
    float moveSpeed;
    bool isRight;

    public void Initialize(EnemyDataSO.CopyData data, float _moveSpeed)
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
        if (transform.position.x > EnemySpawnController.Instance.SpawnArea.maxX) isRight = false;
        else if (transform.position.x < EnemySpawnController.Instance.SpawnArea.minX) isRight = true;
    }

    public void SetEnabled(bool enabled)
    {
        this.enabled = enabled;
    }

}