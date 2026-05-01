using UnityEngine;

[System.Flags]
public enum EnemyType { Idle, UpDown, LeftRight, Diagonal, Bounce }
[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "EnemyDataSO")]
public class EnemyDataSO : ScriptableObject
{
    public EnemyType type = EnemyType.Idle;
    public GameObject enemyBasePrefab;
    public Sprite sprite;
    public float duration = 5f;
    public float moveSpeed = 5f;
    public float durability = 10f;
}