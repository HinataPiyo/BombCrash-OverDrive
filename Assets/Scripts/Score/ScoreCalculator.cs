using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ScoreCalculator : MonoBehaviour, IResultable
{
    public static ScoreCalculator I { get; private set; }
    [SerializeField] VisualTreeAsset scorePopup;
    [SerializeField] PanelRenderer panel;
    public int Score { get; private set; } = 0;
    public static readonly int MaxScore = 100;    // 最大スコア

    static readonly WaitForSeconds PopupDuration = new WaitForSeconds(1f);
    static readonly WaitForSeconds ShortWait = new WaitForSeconds(0.3f);

    VisualElement scoreContainer;

    void Awake()
    {
        if(I == null) I = this;
    }
    void Start()
    {
        ResultManager.Instance.OnTotalingResultData += OnResult;
    }

    void OnEnable()
    {
        panel.RegisterUIReloadCallback(OnUIReload);
    }

    void OnDisable()
    {
        panel.UnregisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer _panel, VisualElement root, int version)
    {
        scoreContainer = root.Q("score-container");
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

        // UI ---
        VisualElement popup = scorePopup.CloneTree();
        Label label = popup.Q<Label>();
        label.text = "+" + scoreToAdd.ToString();
        label.style.color = GetColorByScore(scoreToAdd);
        scoreContainer.Add(popup);

        // レイアウト確定後にidleを付けないとトランジションが開始されない
        label.RegisterCallback<GeometryChangedEvent>(OnPopupGeometryChanged);
        StartCoroutine(RemovePopup(popup, label));
        // ---

        Score += scoreToAdd;
        BattleUIManager.I.ScoreUI(Score);
    }

    // ポップアップの初期化（idle付与）
    void OnPopupGeometryChanged(GeometryChangedEvent evt)
    {
        var label = (VisualElement)evt.target;
        label.UnregisterCallback<GeometryChangedEvent>(OnPopupGeometryChanged);
        label.AddToClassList("idle");
    }

    // ポップアップを消す
    IEnumerator RemovePopup(VisualElement popup, Label label)
    {
        yield return PopupDuration;
        label.RemoveFromClassList("idle");
        yield return ShortWait;
        scoreContainer.Remove(popup);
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
    public static int ScoreByDuration(float defaultDuration, float brakeDuration)
    {
        if (defaultDuration <= 0f) return 0;

        float ratio = Mathf.Clamp01(brakeDuration / defaultDuration);   // 継続時間の比率を計算し、0から1の範囲にクランプする
        int score = Mathf.RoundToInt(ratio * MaxScore);    // 比率に基づいてスコアを計算（最大100点）
        return score;
    }

    public Color GetColorByScore(int score)
    {
        if (score >= MaxScore) return Color.red;
        else if (score >= MaxScore * 0.75) return Color.orange;
        else if (score >= MaxScore * 0.5) return Color.yellow;
        else if (score >= MaxScore * 0.25) return Color.green;
        else return Color.gray;
    }
}