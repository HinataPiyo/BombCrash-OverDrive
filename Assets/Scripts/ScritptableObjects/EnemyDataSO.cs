using UnityEngine;

[System.Flags]
public enum EnemyType { Idle = 0, UpDown = 1 << 0, LeftRight = 1 << 1, Bounce = 1 << 2 }
[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "EnemyDataSO")]
public class EnemyDataSO : ScriptableObject
{
    public EnemyType type = EnemyType.Idle;
    public ExpType expType = ExpType.Normal;
    public GameObject enemyBasePrefab;
    public Sprite sprite;
    public float duration = 5f;

    public float moveSpeedMin = 1f;
    public float moveSpeedMax = 3f;
    public float durability = 10f;
}