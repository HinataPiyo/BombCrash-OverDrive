using UnityEngine;

public class ScoreCalculator : MonoBehaviour, IResultable
{
    public static ScoreCalculator I { get; private set; }
    public int Score { get; private set; } = 0;
    [SerializeField] ScorePopup scorePopupPrefab;
    [SerializeField] Canvas displayCanvas;
    public static readonly int MaxScore = 100;    // 最大スコア

    void Awake()
    {
        if(I == null) I = this;
    }
    void Start()
    {
        ResultManager.Instance.OnTotalingResultData += OnResult;
    }

    /// <summary>
    /// スコアを加算する。スコアは経過時間に応じて変動する
    /// </summary>
    /// <param name="position">スコアを表示する位置</param>
    /// <param name="defaultDuration">敵のデフォルトの継続時間</param>
    /// <param name="brakeDuration">敵の継続時間（爆弾で破壊したときの時間）</param>
    public void AddScore(Vector3 position, float defaultDuration, float brakeDuration)
    {
        int scoreToAdd = ScoreByDuration(defaultDuration, brakeDuration);
        ScorePopup popup = Instantiate(scorePopupPrefab, position, Quaternion.identity, displayCanvas.transform);
        popup.Initialize(scoreToAdd);
        Score += scoreToAdd;
        BattleUIManager.I.ScoreUI(Score);
    }
    
    public void OnResult()
    {
        ResultManager.Instance.SetScore(Score);
    }

    /// <summary>
    /// 経過時間に応じたスコアを計算する
    /// brakeDurationがdefaultDurationに近ければ近いほど高スコアになる
    /// 例えばdefaultDurationが10秒でbrakeDurationが10秒ならスコアは最大値になる。
    /// 逆にbrakeDurationが0秒に近ければスコアは0に近くなる
    /// </summary>
    static int ScoreByDuration(float defaultDuration, float brakeDuration)
    {
        if (defaultDuration <= 0f) return 0;

        float ratio = Mathf.Clamp01(brakeDuration / defaultDuration);   // 継続時間の比率を計算し、0から1の範囲にクランプする
        int score = Mathf.RoundToInt(ratio * MaxScore);    // 比率に基づいてスコアを計算（最大100点）
        return score;
    }
}