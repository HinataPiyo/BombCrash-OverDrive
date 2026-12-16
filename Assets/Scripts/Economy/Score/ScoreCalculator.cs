using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ScoreCalculator : PanelUIBehaviour, IResultable
{
    public static ScoreCalculator I { get; private set; }
    static readonly WaitForSeconds PopupDuration = new WaitForSeconds(1f);
    static readonly WaitForSeconds ShortWait = new WaitForSeconds(0.3f);
    public int Score { get; private set; } = 0;
    readonly Dictionary<VisualElement, Label> popups = new Dictionary<VisualElement, Label>();
    public static readonly int MaxScorePerAcquisition = 100;        // 一度の取得での最大スコア


    [SerializeField] VisualTreeAsset scorePopup;
    [SerializeField] PanelRenderer panel;
    
    VisualElement scoreContainer;
    Label score;

    void ScoreUI() => score.text = $"スコア: {Score}";
    public void OnResult() => ResultManager.Instance?.SetScore(Score);
    protected override PanelRenderer Panel => panel;

    void Awake()
    {
        if(I == null) I = this;
    }

    void Start()
    {
        ResultManager.Instance.OnTotalingResultData += OnResult;
    }

    void OnDestroy()
    {
        if (ResultManager.Instance != null) ResultManager.Instance.OnTotalingResultData -= OnResult;
        if (I == this) I = null;
    }

    protected override void ClearUI()
    {
        StopAllCoroutines();
        foreach (var popup in popups)
        {
            popup.Value.UnregisterCallback<GeometryChangedEvent>(OnPopupGeometryChanged);
            if (popup.Key.panel != null) popup.Key.RemoveFromHierarchy();
        }
        popups.Clear();
        scoreContainer = null;
        score = null;
    }

    protected override void OnUIReload(PanelRenderer _panel, VisualElement root, int version)
    {
        scoreContainer = root.Q("score-container");
        score = root.Q<Label>("score-text");

        ScoreUI();
    }

    /// <summary>
    /// スコアを加算する。スコアは経過時間に応じて変動する
    /// </summary>
    /// <param name="position">スコアを表示する位置</param>
    /// <param name="defaultDuration">敵のデフォルトの継続時間</param>
    /// <param name="brakeDuration">敵の継続時間（爆弾で破壊したときの時間）</param>
    public void AddScore(float defaultDuration, float brakeDuration)
    {
        int scoreToAdd = ScoreByDuration(defaultDuration, brakeDuration);

        if (isActiveAndEnabled && scoreContainer != null)
        {
            VisualElement popup = scorePopup.CloneTree();
            Label label = popup.Q<Label>();
            label.text = "+" + scoreToAdd.ToString();
            label.style.color = GetColorByScore(scoreToAdd);
            scoreContainer.Add(popup);

            // レイアウト確定後にidleを付けないとトランジションが開始されない
            label.RegisterCallback<GeometryChangedEvent>(OnPopupGeometryChanged);
            popups.Add(popup, label);
            StartCoroutine(RemovePopup(popup, label));
        }
        else if (isActiveAndEnabled)
        {
            Debug.LogWarning("スコア表示が初期化されていません。", this);
        }

        Score += scoreToAdd;
        ScoreUI();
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
        if (label.panel == null)
        {
            label.UnregisterCallback<GeometryChangedEvent>(OnPopupGeometryChanged);
            popups.Remove(popup);
            yield break;
        }
        label.RemoveFromClassList("idle");
        yield return ShortWait;
        if (popup.panel != null) popup.RemoveFromHierarchy();
        label.UnregisterCallback<GeometryChangedEvent>(OnPopupGeometryChanged);
        popups.Remove(popup);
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
        int score = Mathf.RoundToInt(ratio * MaxScorePerAcquisition);    // 比率に基づいてスコアを計算（最大100点）
        return score;
    }

    public Color GetColorByScore(int score)
    {
        if (score >= MaxScorePerAcquisition) return Color.red;
        else if (score >= MaxScorePerAcquisition * 0.75) return Color.orange;
        else if (score >= MaxScorePerAcquisition * 0.5) return Color.yellow;
        else if (score >= MaxScorePerAcquisition * 0.25) return Color.green;
        else return Color.gray;
    }
}