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
    [SerializeField, Min(0.01f)] float bossSpawnInterval = 60f;
    [SerializeField, Range(0f, 1f)] float bossGrowthDurability = 0.25f;
    [SerializeField, Min(0.1f), Tooltip("大幅難易度以降のボス耐久力計算に使用する想定攻撃力")]
    float assumedBossAttackStrength = 70f;
    [SerializeField, Min(1f), Tooltip("大幅難易度が始まる直後のボスが倒されるまでの基準ヒット数")]
    float requiredBossHitsAtSignificantDifficulty = 10f;
    [SerializeField, Range(0f, 2f), Tooltip("大幅難易度以降、ボスごとに必要ヒット数が増える割合")]
    float bossHitGrowthPerSpawn = 0.25f;
    [SerializeField, Min(0), Tooltip("大幅難易度以降、ボスごとに召喚する雑魚敵を増やす数")]
    int bossSummonAmountIncrement = 8;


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

    public float GetSignificantDifficultyMultiplier(float elapsedTime)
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
        if (type == EnemyType.Boss)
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
    /// ボスの耐久力を計算する。
    /// 大幅難易度になる前は基本耐久力と出現回数による成長率を使用する。
    /// 大幅難易度以降は、想定攻撃力 × 必要ヒット数で耐久力を決定する。
    /// 必要ヒット数は大幅難易度以降に出現したボスごとに増加する。
    /// <para>式: 耐久力 = 想定攻撃力 × 必要ヒット数</para>
    /// <para>式: 必要ヒット数 = 基準ヒット数 × (1 + ボスごとのヒット増加率 × 大幅難易度後のボス出現回数)</para>
    /// </summary>
    /// <param name="baseDurability">ボスの基本耐久力</param>
    /// <param name="spawnCount">通算ボス出現回数。初回は1</param>
    /// <param name="elapsedTime">ゲーム開始からの経過時間（秒）</param>
    public float GetBossDurability(float baseDurability, int spawnCount, float elapsedTime)
    {
        if (elapsedTime < significantlyDifficultyTimeInterval)
        {
            float spawnGrowthMultiplier = 1f + bossGrowthDurability * spawnCount;
            return baseDurability
                * spawnGrowthMultiplier
                * GetSignificantDifficultyMultiplier(elapsedTime);
        }

        int bossesBeforeSignificantDifficulty = GetBossSpawnCountAt(significantlyDifficultyTimeInterval);
        int significantDifficultySpawnIndex =
            Mathf.Max(0, spawnCount - bossesBeforeSignificantDifficulty);
        float requiredHits = requiredBossHitsAtSignificantDifficulty
            * (1f + bossHitGrowthPerSpawn * significantDifficultySpawnIndex);

        return assumedBossAttackStrength * requiredHits;
    }

    /// <summary>
    /// 指定時刻までに出現するボスの累計数を計算する。
    /// ボス出現時刻は bossSpawnInterval の整数倍。
    /// </summary>
    public int GetBossSpawnCountAt(float elapsedTime)
    {
        if (elapsedTime <= 0f) return 0;
        return Mathf.FloorToInt(elapsedTime / bossSpawnInterval);
    }

    /// <summary>
    /// ボスが召喚する雑魚敵の数を計算する。
    /// 大幅難易度になるまでは基本召喚数とそのボス内の召喚回数だけを使用する。
    /// 大幅難易度以降は、大幅難易度後に出現したボスごとに召喚数を増やす。
    /// <para>式: 召喚数 = 基本数 + ボス内の召喚回数 + 増加量 × 大幅難易度後のボス出現回数</para>
    /// </summary>
    public int GetBossSummonCount(int baseSummonCount, int summonCycleCount, int bossSpawnCount, float elapsedTime)
    {
        int summonCount = baseSummonCount + Mathf.Max(0, summonCycleCount);
        if (elapsedTime < significantlyDifficultyTimeInterval)
        {
            return summonCount;
        }

        int bossesBeforeSignificantDifficulty =
            GetBossSpawnCountAt(significantlyDifficultyTimeInterval);
        int significantDifficultySpawnIndex =
            Mathf.Max(0, bossSpawnCount - bossesBeforeSignificantDifficulty);

        return summonCount + bossSummonAmountIncrement * significantDifficultySpawnIndex;
    }

    /// <summary>
    /// 難易度計算のルールを可視化やログ向けに読みやすい文章で生成する。
    /// </summary>
    public string GetDifficultySummary()
    {
        float normalDurabilityGrowth = durabilityIncrement * 100f;
        float bossDurabilityGrowth = bossGrowthDurability * 100f;
        float significantGrowth = significantlyDifficultyIncrement * 100f;
        float postSignificantHitGrowth = bossHitGrowthPerSpawn * 100f;

        return
            $"通常敵: {difficultyIncreaseInterval:0.#}秒ごとに耐久力 +{normalDurabilityGrowth:0.#}%。"
            + $"大幅難易度: {significantlyDifficultyTimeInterval:0.#}秒ごとに全体倍率 +{significantGrowth:0.#}%。"
            + $"ボス（{significantlyDifficultyTimeInterval:0.#}秒未満）: 基本耐久 x (1 + {bossDurabilityGrowth:0.#}% × 出現回数)。"
            + $"ボス（{significantlyDifficultyTimeInterval:0.#}秒以降）: {assumedBossAttackStrength:0.#}攻撃力 × 必要ヒット数。"
            + $"基準は {requiredBossHitsAtSignificantDifficulty:0.#}ヒット、以降のボスごとに必要ヒット数 +{postSignificantHitGrowth:0.#}%。"
            + $"ボス召喚数: 大幅難易度以降はボスごとに雑魚敵 +{bossSummonAmountIncrement}体。";
    }
}