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
    [SerializeField] float minimumSpawnInterval = 0.1f;         // 最小スポーン間隔
    [SerializeField] float difficultyIncreaseInterval = 10f;    // 難易度が上がる間隔
    [SerializeField, Min(0.01f)] float spawnIntervalResetInterval = 60f; // スポーン間隔をリセットする間隔
    [SerializeField, Min(0f)] float defaultSpawnIntervalDecrement = 0.5f; // リセットごとの基準間隔の減少量

    [Header("大幅難易度")]
    [SerializeField, Min(0.01f)] float significantlyDifficultyTimeInterval = 300f; // 大幅に難しくなる時間間隔
    [SerializeField, Min(0f)] float significantlyDifficultyIncrement = 0.5f; // 間隔ごとの倍率の増加量

    [Header("ボス")]
    [SerializeField] EnemyDataSO bossData;
    [SerializeField] float bossSpawnInterval = 60f;
    [SerializeField, Range(0f, 1f)] float bossGrowthDurability = 0.25f;
    

    /// <summary>
    /// リセットごとに基準間隔を短縮し、各周期内の経過時間に応じてスポーン間隔を減少させる。
    /// スポーン間隔はminimumSpawnIntervalを下回らない。
    /// </summary>
    /// <param name="elapsedTime">ゲーム開始からの経過時間</param>
    public float GetSpawnInterval(float elapsedTime)
    {
        float resetCount = Mathf.Floor(elapsedTime / spawnIntervalResetInterval);
        float elapsedSinceReset = elapsedTime - resetCount * spawnIntervalResetInterval;
        float interval = defaultSpawnInterval
            - defaultSpawnIntervalDecrement * resetCount
            - spawnIntervalDecrement * Mathf.Floor(elapsedSinceReset / difficultyIncreaseInterval);
        return Mathf.Max(interval, minimumSpawnInterval);
    }

    /// <summary>
    /// 経過時間に応じた通常敵の耐久力に、大幅難易度の倍率を適用する。
    /// </summary>
    /// <param name="baseDurability">敵の基本耐久力</param>
    /// <param name="elapsedTime">経過時間</param>
    public float GetIncrementedDurability(float baseDurability, float elapsedTime)
    {
        int increments = Mathf.FloorToInt(elapsedTime / difficultyIncreaseInterval);
        return baseDurability * (1 + durabilityIncrement * increments) * GetSignificantDifficultyMultiplier(elapsedTime);
    }

    float GetSignificantDifficultyMultiplier(float elapsedTime)
    {
        if (significantlyDifficultyTimeInterval <= 0f)
            throw new System.InvalidOperationException("The significant difficulty interval must be greater than zero.");

        int increments = Mathf.FloorToInt(elapsedTime / significantlyDifficultyTimeInterval);
        return 1f + significantlyDifficultyIncrement * increments;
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

    public EnemyDataSO GetBossData() => bossData;

    public float GetBossSpawnInterval() { return bossSpawnInterval; }

    /// <summary>
    /// 出現回数に応じた耐久力に、大幅難易度の倍率を適用する。初回の出現回数は1。
    /// </summary>
    public float GetBossDurability(float baseDurability, int spawnCount, float elapsedTime) =>
        baseDurability * (1f + bossGrowthDurability * spawnCount) * GetSignificantDifficultyMultiplier(elapsedTime);
}