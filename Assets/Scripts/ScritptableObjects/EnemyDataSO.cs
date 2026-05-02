using UnityEngine;

[System.Flags]
public enum MovementType { Idle = 0, UpDown = 1 << 0, LeftRight = 1 << 1, Bounce = 1 << 2 }
public enum EnemyType { Normal, Boss }
[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "EnemyDataSO")]
public class EnemyDataSO : ScriptableObject
{
    public MovementType type = MovementType.Idle;
    public EnemyType enemyType = EnemyType.Normal;
    public ExpType expType = ExpType.Normal;
    public GameObject enemyBasePrefab;
    public Sprite sprite;
    public float duration = 5f;

    public float moveSpeedMin = 1f;
    public float moveSpeedMax = 3f;
    public float durability = 10f;

    public struct CopyData
    {
        public MovementType type;
        public EnemyType enemyType;
        public ExpType expType;
        public GameObject enemyBasePrefab;
        public Sprite sprite;
        public float duration;

        public float moveSpeedMin;
        public float moveSpeedMax;
        public float durability;

        public CopyData(EnemyDataSO data)
        {
            type = data.type;
            enemyType = data.enemyType;
            expType = data.expType;
            enemyBasePrefab = data.enemyBasePrefab;
            sprite = data.sprite;
            duration = data.duration;
            moveSpeedMin = data.moveSpeedMin;
            moveSpeedMax = data.moveSpeedMax;
            durability = data.durability;
        }
    }
}