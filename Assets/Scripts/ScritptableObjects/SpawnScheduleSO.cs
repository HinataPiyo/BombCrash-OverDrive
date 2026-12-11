using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnScheduleSO", menuName = "Config/SpawnScheduleSO")]
public class SpawnScheduleSO : ScriptableObject
{
    [SerializeField] EnemyDataSO[] enemyDatas;
    [SerializeField] float addNewEnemyInterval = 10f;           // 新しい敵を追加する間隔
    [SerializeField] float durabilityIncrement = 0.1f;          // 耐久力の増加量(%)
    [SerializeField] float defaultSpawnInterval = 3f;           // 初期スポーン間隔
    [SerializeField] float spawnIntervalDecrement = 0.1f;       // スポーン間隔の減少量
    [SerializeField] float minimumSpawnInterval = 0.3f;         // 最小スポーン間隔
    [SerializeField] float difficultyIncreaseInterval = 10f;    // 難易度が上がる間隔

    [Header("ボス")]
    [SerializeField] EnemyDataSO bossData;
    [SerializeField] float bossSpawnInterval = 30f;
    

    /// <summary>
    /// 経過時間に応じたスポーン間隔を取得する
     /// 経過時間が長くなるほどスポーン間隔が短くなり、ゲームの難易度が上がるようにする
     /// 例えば、経過時間が10秒ごとにスポーン間隔を0.1秒減少させるなどの実装が考えられる
     /// ただし、スポーン間隔はminimumSpawnIntervalを下回らないようにする
     /// </summary>
     /// <param name="elapsedTime"></param>>
    public float GetSpawnInterval(float elapsedTime)
    {
        // 経過時間に応じてスポーン間隔を減少させる
        float interval = defaultSpawnInterval - (spawnIntervalDecrement * Mathf.Floor(elapsedTime / difficultyIncreaseInterval));
        return Mathf.Max(interval, minimumSpawnInterval); // 最小スポーン間隔を下回らないようにする
    }

    /// <summary>
    /// 経過時間に応じた耐久力の増加を取得する
     /// 経過時間が長くなるほど敵の耐久力が増加し、ゲームの難易度が上がるようにする
     /// 例えば、経過時間が10秒ごとに耐久力を10%増加させるなどの実装が考えられる
    /// </summary>
    /// <param name="baseDurability">敵の基本耐久力</param>
    /// <param name="elapsedTime">経過時間</param>
    public float GetIncrementedDurability(float baseDurability, float elapsedTime)
    {
        // 経過時間に応じて耐久力を増加させる
        int increments = Mathf.FloorToInt(elapsedTime / difficultyIncreaseInterval);
        return baseDurability * (1 + durabilityIncrement * increments);
    }

    /// <summary>
    /// 経過時間に応じて新しい敵を追加する
    /// </summary>
    public void AddCheckEnemy(out int addedEnemyCount, float elapsedTime)
    {
        addedEnemyCount = Mathf.FloorToInt(elapsedTime / addNewEnemyInterval);
    }

    /// <summary>
    /// 追加する敵の種類を決定する
    /// </summary>
    /// <returns></returns>
    public EnemyDataSO GetEnemyData(int addedEnemyCount, EnemyType type = EnemyType.Normal)
    {
        // 追加する敵の種類を決定する
        if(type == EnemyType.Boss)
        {
            return bossData;
        }

        int index = addedEnemyCount % enemyDatas.Length;        // 敵の種類を順番に選ぶ
        return enemyDatas[Random.Range(0, index + 1)]; // 追加された敵の種類の中からランダムに選ぶ
    }

    /// <summary>
    /// 指定したタイプの敵を取得する
    /// </summary>
    public EnemyDataSO GetEnemyDataByType(MovementType type)
    {
        return enemyDatas.FirstOrDefault(e => e.movetype == type);
    }

    public float GetBossSpawnInterval() { return bossSpawnInterval; }
}