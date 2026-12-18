using UnityEngine;

[System.Flags]
public enum MovementType { Idle = 0, UpDown = 1 << 0, LeftRight = 1 << 1, Bounce = 1 << 2 }
public enum EnemyType { Normal, Boss }
[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "EnemyDataSO")]
public class EnemyDataSO : ScriptableObject
{
    public MovementType movetype = MovementType.Idle;
    public EnemyType enemyType = EnemyType.Normal;
    public GameObject enemyBasePrefab;
    public Sprite sprite;
    public float duration = 5f;

    public float moveSpeedMin = 1f;
    public float moveSpeedMax = 3f;
    public float durability = 10f;

    public struct CopyData
    {
        public MovementType moveType;
        public EnemyType enemyType;
        public GameObject enemyBasePrefab;
        public Sprite sprite;
        public float duration;

        public float moveSpeedMin;
        public float moveSpeedMax;
        public float durability;
        public int bossSpawnCount;
        public float bossElapsedTime;

        public CopyData(EnemyDataSO data)
        {
            moveType = data.movetype;
            enemyType = data.enemyType;
            enemyBasePrefab = data.enemyBasePrefab;
            sprite = data.sprite;
            duration = data.duration;
            moveSpeedMin = data.moveSpeedMin;
            moveSpeedMax = data.moveSpeedMax;
            durability = data.durability;
            bossSpawnCount = 0;
            bossElapsedTime = 0f;
        }
    }
}