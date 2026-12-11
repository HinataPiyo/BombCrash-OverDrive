using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnController : SceneSingleton<EnemySpawnController>, IResultable
{
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] SpawnScheduleSO spawnSchedule;
    [Header("ダメージを受けたときのUI")]
    [SerializeField] TextUI damageUI;
    [SerializeField] Canvas displayCnavas;
    public Area SpawnArea { get; private set; }
    public float ElapsedTime { get; private set; } = 0f;
    float m_elapsed;
    int addedEnemyCount = 0;

    bool isBossSpawned = false;
    int bossSpawnedCount = 0;
    public void BossKilled() => isBossSpawned = false;

    public EnemyDataSO GetEnemyDataByType(MovementType type) => spawnSchedule.GetEnemyDataByType(type);

    public class Area
    {
        public float minX, maxX;
        public float minY, maxY;

        public Area(Transform area)
        {
            float y = area.localScale.y / 2;
            float x = area.localScale.x / 2;
            float offsetX = area.position.x;
            float offsetY = area.position.y;
            minX = offsetX - x; maxX = offsetX + x;
            minY = offsetY - y; maxY = offsetY + y;
        }

        /// <summary>
        /// マージンなしのランダムな位置を取得する
        /// </summary>
        public Vector2 GetRandomPosition()
        {
            return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
        }

        public Vector2 GetCenter() => new Vector2((minX + maxX) / 2, (minY + maxY) / 2);

        /// <summary>
        /// マージンを考慮したランダムな位置を取得する
        /// </summary>
        /// <param name="margin">マージンの値。エリアの端からこの距離だけ内側の範囲でランダムな位置が生成される</param>
        public Vector2 GetRandomPositionWithMargin(float margin)
        {
            return new Vector2(Random.Range(minX + margin, maxX - margin), Random.Range(minY + margin, maxY - margin));
        }
    }

    List<EnemyController> spawnedEnemies = new List<EnemyController>();

    public event System.Action<Vector2, float> OnDamage;
    public event System.Action OnDie;

    protected override void OnSingletonAwake()
    {
        SpawnArea = new Area(enemySpawnArea);
        // !テスト用に経過時間を進めておく（これにより開始直後から敵がスポーンする）
        // ElapsedTime = 200f;
    }

    public void OnResult()
    {
        ResultManager.Instance.SetTime(ElapsedTime);
    }

    void Start()
    {
        // !test
        // for(int i = 0; i < 50; i++)
        // {
        //     SpawnEnemy();
        // }

        ResultManager.Instance.OnTotalingResultData += OnResult;
        OnDamage += SetDamageUI;
    }

    void Update()
    {
        bool paused = GameManager.Instance.State != GameState.Playing;
        if (paused) return;

        // ゲーム開始からの経過時間を更新する
        ElapsedTime += Time.deltaTime;
        BattleUIManager.I.TimerUI(ElapsedTime);

        if (!isBossSpawned)
        {
            // ボス出現時間をチェック
            if (ElapsedTime > spawnSchedule.GetBossSpawnInterval())
            {
                SpawnBoss();
                return;
            }

            // 経過時間に応じて敵を生成する
            m_elapsed += Time.deltaTime;
            float spawnInterval = spawnSchedule.GetSpawnInterval(ElapsedTime);
            if (m_elapsed >= spawnInterval)
            {
                spawnSchedule.AddCheckEnemy(out addedEnemyCount, ElapsedTime);
                SpawnEnemy();       // 敵を生成する
                m_elapsed = 0f;
            }
        }

        // Update処理は一元管理する（後ろから走査することでRemoveAt後のインデックス補正が不要）
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            EnemyController enemy = spawnedEnemies[i];
            if (enemy == null)
            {
                spawnedEnemies.RemoveAt(i);
                continue;
            }

            enemy.DeltaTimeUpdate(Time.deltaTime);

            if (enemy.IsTimeUp)
            {
                // 時間切れの敵をリストから削除する
                spawnedEnemies.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 敵を生成する
    /// </summary>
    EnemyController SpawnEnemy(EnemyType type = EnemyType.Normal)
    {
        EnemyDataSO.CopyData data = new EnemyDataSO.CopyData(spawnSchedule.GetEnemyData(addedEnemyCount, type));
        Vector2 spawnPos;
        if (type == EnemyType.Boss)
        {
            spawnPos = SpawnArea.GetCenter();
        }
        else
        {
            spawnPos = SpawnArea.GetRandomPosition();
            data.durability = spawnSchedule.GetIncrementedDurability(data.durability, ElapsedTime);     // 経過時間に応じて耐久力を増加させる
        }

        GameObject obj = Instantiate(data.enemyBasePrefab, spawnPos, Quaternion.identity);
        EnemyController ctrl = obj.GetComponent<EnemyController>();
        DamageHandler dh = ctrl.GetComponent<DamageHandler>();
        ctrl.Initialize(data, spawnedEnemies.Count); // ソートオーダーは生成順にする
        dh.m_onDamage += OnDamage;
        dh.m_dieAction += OnDie;
        spawnedEnemies.Add(ctrl);
        return ctrl;
    }

    #region Boss

    public List<EnemyController> BossOrderSummomEnemies(int summonCount)
    {
        List<EnemyController> list = new List<EnemyController>();
        for (int i = 0; i < summonCount; i++)
        {
            list.Add(SpawnEnemy());
        }
        return list;
    }

    public void SpawnBoss()
    {
        DestroyEnemies();       // フィールド上の敵を一度すべて消す
        SpawnEnemy(EnemyType.Boss);
        isBossSpawned = true;
    }

    #endregion

    /// <summary>
    /// 耐久力の低い敵を指定した数だけ取得する
    /// </summary>
    /// <param name="getEnemyAmount">取得したい敵の数</param>
    /// <returns></returns>
    public List<EnemyController> GetLowerDurabilityEnemies(int getEnemyAmount)
    {
        List<EnemyController> lowerDurabilityEnemies = new List<EnemyController>();
        // 耐久力の低い順に敵をソートする
        spawnedEnemies.Sort((a, b) => a.Durability.CompareTo(b.Durability));
        // ソートされたリストから指定された数だけ耐久力の低い敵を取得する
        // Mathf.Minの使用方法：取得したい敵の数とスポーンされている敵の数を比較して、少ない方を上限としてループする
        for (int i = 0; i < Mathf.Min(getEnemyAmount, spawnedEnemies.Count); i++)
        {
            lowerDurabilityEnemies.Add(spawnedEnemies[i]);
        }
        return lowerDurabilityEnemies;
    }

    /// <summary>
    /// 敵を全て破壊する
    /// </summary>
    public void DestroyEnemies()
    {
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            if(spawnedEnemies[i] == null) continue;
            Destroy(spawnedEnemies[i].gameObject);
            spawnedEnemies.RemoveAt(i);
        }
    }

    public void TargetDestroyed(EnemyController enemy)
    {
        spawnedEnemies.Remove(enemy);
        Destroy(enemy.gameObject);
    }

    void SetDamageUI(Vector2 pos, float damage)
    {
        TextUI ui = Instantiate(damageUI, pos, Quaternion.identity, displayCnavas.transform);
        ui.SetText(damage.ToString("F0"));
    }
}