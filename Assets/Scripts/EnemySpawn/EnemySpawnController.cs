using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnController : SceneSingleton<EnemySpawnController>, IResultable
{
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] SpawnScheduleSO spawnSchedule;
    [Header("時間経過UI")]
    [SerializeField] TimeUI timeUI;
    [Header("ダメージを受けたときのUI")]
    [SerializeField] TextUI damageUI;
    [SerializeField] Canvas displayCnavas;

    [Header("シールド破壊したときのUI")]
    [SerializeField] GameObject shieldBreakText;
    [SerializeField] float breakTextOffsetY = 0.2f;

    [Header("ボスの出現演出")]
    [SerializeField] Animator boss_warningAnim;
    [SerializeField] float bossSpawnDelay = 1f;

    public Area SpawnArea { get; private set; }
    public float ElapsedTime { get; private set; } = 0f;
    float m_elapsed;
    int addedEnemyCount = 0;

    bool isBossSpawned = false;
    ResultManager resultManager;
    int bossSpawnedCount = 0;
    public void BossKilled()
    {
        AudioManager.Instance.BattleBgm();
        AudioManager.Instance.BossDie();
        boss_warningAnim.SetTrigger("EndBossWarning");
        OnBossDie?.Invoke();
        isBossSpawned = false;
    }

    public EnemyDataSO GetEnemyDataByType(MovementType type) => spawnSchedule.GetEnemyDataByType(type);
    public EnemyDataSO GetBossData() => spawnSchedule.GetBossData();
    public int GetBossSummonCount(int baseSummonCount, int summonCycleCount, int bossSpawnCount, float elapsedTime)
        => spawnSchedule.GetBossSummonCount(baseSummonCount, summonCycleCount, bossSpawnCount, elapsedTime);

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
    EnemyController timedOutEnemy;

    public event System.Action<Vector2, float, bool> OnDamage;
    public event System.Action OnDie;
    public event System.Action OnBossSpawn;
    public event System.Action OnBossDie;

        // --- イベント登録用メソッド ---
    void NotifyDamage(Vector2 position, float damage, bool hasTakenDamage) => OnDamage?.Invoke(position, damage, hasTakenDamage);
    void NotifyDie() => OnDie?.Invoke();
    // ---

    protected override void OnSingletonAwake()
    {
        SpawnArea = new Area(enemySpawnArea);
    }

    protected override void OnSingletonDestroy()
    {
        if (resultManager != null) resultManager.OnTotalingResultData -= OnResult;
        foreach (EnemyController enemy in spawnedEnemies)
            DetachEnemy(enemy);
        DetachEnemy(timedOutEnemy);
    }

    public void OnResult()
    {
        ResultManager.Instance.SetTime(ElapsedTime);
    }

    void Start()
    {
        resultManager = ResultManager.Instance;
        resultManager.OnTotalingResultData += OnResult;
        OnDamage += SetDamageUI;

        // ElapsedTime = 330;
    }

    void Update()
    {
        if (GameManager.Instance.IsGamePaused) return;

        // ゲーム開始からの経過時間を更新する
        ElapsedTime += Time.deltaTime;
        timeUI.TimerUI(ElapsedTime);

        // ボス出現時間をチェック
        float bossInterval = spawnSchedule.GetBossSpawnInterval() * (bossSpawnedCount + 1);

        if (ElapsedTime > bossInterval)
        {
            SpawnBoss();
            return;
        }

        if (!isBossSpawned)
        {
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
                timedOutEnemy = enemy;
                spawnedEnemies.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 敵を生成する
    /// </summary>
    EnemyController SpawnEnemy(EnemyType type = EnemyType.Normal, int bossSpawnCount = 0)
    {
        EnemyDataSO.CopyData data = new EnemyDataSO.CopyData(spawnSchedule.GetEnemyData(addedEnemyCount, type));
        Vector2 spawnPos;
        if (type == EnemyType.Boss)
        {
            spawnPos = SpawnArea.GetCenter();
            data.durability = spawnSchedule.GetBossDurability(data.durability, bossSpawnCount, ElapsedTime);
            data.bossSpawnCount = bossSpawnCount;
            data.bossElapsedTime = ElapsedTime;
            Debug.Log($"<color=red>Boss Spawn: {bossSpawnCount} / Durability: {data.durability}</color>");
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
        dh.m_onDamage += NotifyDamage;
        dh.m_dieAction += NotifyDie;
        dh.OnShieldBreak += SetShieldBreakUI;
        spawnedEnemies.Add(ctrl);
        return ctrl;
    }

    /// <summary>
    /// 敵のイベントを解除する
    /// </summary>
    /// <param name="enemy">対象の敵</param>
    void DetachEnemy(EnemyController enemy)
    {
        if (enemy == null) return;
        DamageHandler damageHandler = enemy.GetComponent<DamageHandler>();
        if (damageHandler == null) return;
        damageHandler.m_onDamage -= NotifyDamage;
        damageHandler.m_dieAction -= NotifyDie;
        damageHandler.OnShieldBreak -= SetShieldBreakUI;
    }

    #region Boss

    /// <summary>
    /// ボスが召喚する敵を生成する
    /// </summary>
    /// <param name="summonCount">召喚する数</param>
    /// <returns>生成した敵のリスト</returns>
    public List<EnemyController> BossOrderSummomEnemies(int summonCount)
    {
        List<EnemyController> list = new List<EnemyController>();
        for (int i = 0; i < summonCount; i++)
        {
            list.Add(SpawnEnemy());
        }
        return list;
    }

    /// <summary>
    /// ボスを生成する処理
    /// </summary>
    public void SpawnBoss()
    {
        AudioManager.Instance.BossSpawnBgm();
        AudioManager.Instance.BossSpawn();
        boss_warningAnim.SetTrigger("StartBossWarning");
        isBossSpawned = true;
        bossSpawnedCount++;
        StartCoroutine(SpawnBossWithDelay(bossSpawnedCount));
    }

    /// <summary>
    /// ボスを遅延生成する
    /// </summary>
    /// <param name="spawnCount">生成するボスの数</param>
    IEnumerator SpawnBossWithDelay(int spawnCount)
    {
        yield return new WaitForSeconds(bossSpawnDelay);
        SpawnEnemy(EnemyType.Boss, spawnCount);
        OnBossSpawn?.Invoke();
    }

    #endregion

    #region EnemyGetter
    /// <summary>
    /// 残りカウントの低い敵を指定した数だけ取得する
    /// </summary>
    /// <param name="getEnemyAmount">取得したい敵の数</param>
    /// <returns></returns>
    public List<EnemyController> GetLowerCountEnemies(int getEnemyAmount)
    {
        List<EnemyController> sortedEnemies = new List<EnemyController>();
        foreach (EnemyController enemy in spawnedEnemies)
        {
            if (enemy != null)
                sortedEnemies.Add(enemy);
        }
        sortedEnemies.Sort((a, b) => a.ElapsedTime.CompareTo(b.ElapsedTime));

        List<EnemyController> lowerCountEnemies = new List<EnemyController>();
        for (int i = 0; i < Mathf.Min(getEnemyAmount, sortedEnemies.Count); i++)
            lowerCountEnemies.Add(sortedEnemies[i]);
        return lowerCountEnemies;
    }

    /// <summary>
    /// カウントが止まっていない敵を取得する
    /// </summary>
    /// <param name="getEnemyAmount">取得する数</param>
    /// <returns>敵のリスト</returns>
    public List<EnemyController> GetNotCountStopEnemies(int getEnemyAmount)
    {
        List<EnemyController> list = new List<EnemyController>();
        for (int i = 0; i < spawnedEnemies.Count && list.Count < getEnemyAmount; i++)
        {
            EnemyController enemy = spawnedEnemies[i];
            if (enemy != null && !enemy.IsCountStop)
                list.Add(enemy);
        }
        return list;
    }

    // 全ての敵を取得する
    public List<EnemyController> GetAllEnemies() => spawnedEnemies;

    #endregion

    #region EnemyDestroyed
    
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
    

    /// <summary>
    /// 敵が破壊された時の処理
    /// </summary>
    /// <param name="enemy">破壊された敵</param>
    public void TargetDestroyed(EnemyController enemy)
    {
        spawnedEnemies.Remove(enemy);
        if (timedOutEnemy == enemy) timedOutEnemy = null;
        Destroy(enemy.gameObject);
    }

    #endregion

    #region UI

    /// <summary>
    /// ダメージUIを表示する
    /// </summary>
    /// </param>
    /// <param name="damage">与えたダメージ</param>
    /// <param name="hasTakenDamage">既にダメージを受けているか</param>
    void SetDamageUI(Vector2 pos, float damage, bool hasTakenDamage)
    {
        float offset = 1f;
        // ダメージUIの位置を調整する（既にダメージを受けていたら少しずらす）
        Vector2 spawnPos = hasTakenDamage ? pos + Random.insideUnitCircle * offset : pos;
        TextUI ui = Instantiate(damageUI, spawnPos, Quaternion.identity, displayCnavas.transform);
        ui.SetText(damage.ToString("F0"));
    }

    /// <summary>
    /// シールド破壊のUIを表示する
    /// </summary>
    /// <param name="pos">表示位置</param>
    void SetShieldBreakUI(Vector2 pos)
    {
        Instantiate(shieldBreakText, pos + Vector2.up * breakTextOffsetY, Quaternion.identity, displayCnavas.transform);
    }

    #endregion
}