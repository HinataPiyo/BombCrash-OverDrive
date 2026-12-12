using System.Collections.Generic;
using UnityEngine;

public enum ExpType { Normal, Rare, Epic }
public class ExpManager : MonoBehaviour, IResultable
{
    public static ExpManager I { get; private set; }
    static readonly int RequiredExp = 10;        // 次のレベルアップまでに必要な経験値量
    static readonly float ExpScalingFactor = 1.5f;   // レベルごとに必要経験値量を上げる係数
    
    [SerializeField] Transform expMoveTargetPoint;
    [SerializeField] float expMoveSpeed = 5f;
    [SerializeField] float arcHeight = 1f;
    [SerializeField] float speedAcceleration = 2f; // 加速度（1.0が等速、2.0で2倍まで加速）
    [SerializeField] GameObject[] expPrefabs;

    public int CurrentExpAmount { get; private set; } = 0;
    UpgradeRunCalculator upgrader;
    ResultManager resultManager;

    public event System.Action OnExpGain;

    /// <summary>
    /// 経験値の移動に必要なデータを保持するクラス
    /// </summary>
    private class ExpData
    {
        public ExpType type;
        public Vector3 startPos;
        public float startTime;
    }

    List<GameObject> exps = new List<GameObject>();
    Dictionary<GameObject, ExpData> expDataDict = new Dictionary<GameObject, ExpData>();
    Dictionary<ExpType, int> getExpAmountByType = new()
    {
        { ExpType.Normal, 1 },
        { ExpType.Rare, 3 },
        { ExpType.Epic, 5 }
    };

    Dictionary<ExpType, float> getExpProbabilityByType = new()
    {
        { ExpType.Normal, 0.7f },
        { ExpType.Rare, 0.25f },
        { ExpType.Epic, 0.05f }
    };


    void Awake()
    {
        if(I == null) I = this;
    }

    void Start()
    {
        resultManager = ResultManager.Instance;
        resultManager.OnTotalingResultData += OnResult;
        upgrader = GameManager.Instance.RunCalculator;
    }

    void OnDestroy()
    {
        if (resultManager != null) resultManager.OnTotalingResultData -= OnResult;
        if (I == this) I = null;
    }

    void Update()
    {
        if(GameManager.Instance.State != GameState.Playing) return;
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
            
            // 移動距離を計算
            float totalDistance = Vector3.Distance(data.startPos, targetPos);
            float elapsedTime = Time.time - data.startTime;
            float travelDistance = expMoveSpeed * elapsedTime;
            
            // 到着判定
            if (travelDistance >= totalDistance)
            {
                Destroy(exp);
                exps.Remove(exp);
                expDataDict.Remove(exp);

                AddExp(data.type);
                continue;
            }

            // 進捗度 (0～1)
            float progress = travelDistance / totalDistance;

            // 加速度を適用：後半に向かって速くなる
            float easedProgress = Mathf.Pow(progress, 1f / speedAcceleration);

            // 直線の位置
            Vector3 linearPos = Vector3.Lerp(data.startPos, targetPos, easedProgress);

            // 弧のオフセット（上方向）：sin波で0→1→0の弧を描く
            float currentArcHeight = Mathf.Sin(easedProgress * Mathf.PI) * arcHeight;

            exp.transform.position = linearPos + Vector3.up * currentArcHeight;
        }
    }

    ExpType GetRandomExpType()
    {
        float rand = Random.value;
        float cumulative = 0f;

        foreach (var kvp in getExpProbabilityByType)
        {
            cumulative += kvp.Value;
            if (rand < cumulative)
            {
                return kvp.Key;
            }
        }

        return ExpType.Normal; // 万が一のためのデフォルト
    }

    /// <summary>
    /// 経験値を生成する
    /// タイプによって経験値の収得量を変える
    /// </summary>
    public void SpawnExp(Vector3 spawnPosition)
    {
        // ExpType type = GetRandomExpType();

        // ! テスト強制的にEpic固定
        ExpType type = ExpType.Epic;

        GameObject exp = Instantiate(expPrefabs[(int)type] , spawnPosition, Quaternion.identity);
        exps.Add(exp);
        expDataDict[exp] = new ExpData
        {
            type = type,
            startPos = spawnPosition,
            startTime = Time.time
        };
    }

    /// <summary>
    /// レベルに応じた必要経験値量を返す
    /// </summary>
    /// <param name="level">レベル</param>
    /// <returns>必要経験値量</returns>
    public static int GetRequiredExp(int level)
    {
        // 必要経験値量 = 基本経験値量 * (経験値スケーリング係数 ^ レベル)
        return (int)(RequiredExp * Mathf.Pow(ExpScalingFactor, level));
    }

    void AddExp(ExpType type)
    {
        CurrentExpAmount += getExpAmountByType[type];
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
            Debug.Log("Required Exp for next level: " + GetRequiredExp(upgrader.PlayerCurrentLevel.Value));
        }
    }

    public void OnResult()
    {
        ResultManager.Instance.SetLevel(upgrader.PlayerCurrentLevel.Value);
    }
}