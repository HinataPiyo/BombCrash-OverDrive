using System.Collections.Generic;
using UnityEngine;

public class ExpManager : SceneSingleton<ExpManager>, IResultable
{
    static readonly int GetExpAmount = 1;
    static readonly int RequiredExp = 5;            // 次のレベルアップまでに必要な経験値量
    static readonly int IncreaseRequiredExp = 5;    // レベルごとに必要経験値量を上げる係数
    public static int BossExpSpawnAmoount = 5;      // ボス用の経験値量
    
    [SerializeField] GameObject expPrefabs;
    [SerializeField] Transform expMoveTargetPoint;
    [SerializeField] float expMoveSpeed = 3f;       // 移動速度
    [SerializeField] float arcHeight = 1f;          // 弧の高さ
    [SerializeField] float speedAcceleration = 2f;  // 加速度（1.0が等速、2.0で2倍まで加速）
    [SerializeField] float moveDelay = 0.5f;
    [SerializeField] float randomSpawnRange = 1f;

    public int CurrentExpAmount { get; private set; } = 0;
    UpgradeRunCalculator upgrader;
    ResultManager resultManager;

    public event System.Action OnExpGain;

    /// <summary>
    /// 経験値の移動に必要なデータを保持するクラス
    /// </summary>
    private class ExpData
    {
        public Vector3 startPos;
        public float elapsedTime;
    }

    List<GameObject> exps = new List<GameObject>();
    Dictionary<GameObject, ExpData> expDataDict = new Dictionary<GameObject, ExpData>();

    void Start()
    {
        resultManager = ResultManager.Instance;
        resultManager.OnTotalingResultData += OnResult;
        upgrader = GameManager.Instance.RunCalculator;
    }

    protected override void OnSingletonDestroy()
    {
        if (resultManager != null) resultManager.OnTotalingResultData -= OnResult;
    }

    void Update()
    {
        if(GameManager.Instance.IsGamePaused) return;
        // 生成された経験値を弧を描く様に移動させる
        var expsCopy = new List<GameObject>(exps); // 安全な反復用

        foreach(GameObject exp in expsCopy)
        {
            if (exp == null || !expDataDict.ContainsKey(exp))
            {
                exps.Remove(exp);
                expDataDict.Remove(exp);
                continue;
            }

            ExpData data = expDataDict[exp];
            Vector3 targetPos = expMoveTargetPoint.position;

            // 移動開始前の待機
            data.elapsedTime += Time.deltaTime;
            if(data.elapsedTime < moveDelay) continue;
            
            // 移動距離を計算
            float totalDistance = Vector3.Distance(data.startPos, targetPos);
            float travelDistance = expMoveSpeed * (data.elapsedTime - moveDelay);
            
            // 到着判定
            if (travelDistance >= totalDistance)
            {
                Destroy(exp);
                exps.Remove(exp);
                expDataDict.Remove(exp);

                AddExp();
                continue;
            }

            // 進捗度 (0～1)
            float progress = travelDistance / totalDistance;

            // 加速度を適用：後半に向かって速くなる
            float easedProgress = Mathf.Pow(progress, speedAcceleration);

            // 直線の位置
            Vector3 linearPos = Vector3.Lerp(data.startPos, targetPos, easedProgress);

            // 弧のオフセット（上方向）：sin波で0→1→0の弧を描く
            float currentArcHeight = Mathf.Sin(easedProgress * Mathf.PI) * arcHeight;

            exp.transform.position = linearPos + Vector3.up * currentArcHeight;
        }
    }

    /// <summary>
    /// 経験値を生成する
    /// </summary>
    public void SpawnExp(Vector3 spawnPosition)
    {
        GameObject exp = Instantiate(expPrefabs , spawnPosition + Random.insideUnitSphere * randomSpawnRange, Quaternion.identity);
        exps.Add(exp);
        expDataDict[exp] = new ExpData
        {
            startPos = exp.transform.position,
            elapsedTime = 0f
        };
    }

    /// <summary>
    /// レベルに応じた必要経験値量を返す
    /// </summary>
    /// <param name="level">レベル</param>
    /// <returns>必要経験値量</returns>
    public static int GetRequiredExp(int level)
    {
        // 必要経験値量 = 基本 + 増加 * レベル
        return RequiredExp + IncreaseRequiredExp * level;
    }

    void AddExp()
    {
        CurrentExpAmount += GetExpAmount;
        CheckLevelUp();
        OnExpGain?.Invoke();
    }

    /// <summary>
    /// レベルアップの判定と処理
    /// </summary>
    void CheckLevelUp()
    {
        if(CurrentExpAmount >= GetRequiredExp(upgrader.PlayerCurrentLevel.Value))
        {
            CurrentExpAmount = 0;
            upgrader.LevelUp();
            AudioManager.Instance.OtomoSkillLevelUp();
            Debug.Log("Required Exp for next level: " + GetRequiredExp(upgrader.PlayerCurrentLevel.Value));
        }
    }

    public void OnResult()
    {
        ResultManager.Instance.SetLevel(upgrader.PlayerCurrentLevel.Value);
    }
}