using UnityEngine;
using UnityEngine.UIElements;

public class BattleUIManager : PanelUIBehaviour
{
    public static BattleUIManager I { get; private set; }

    Label timer;
    Label score;
    float elapsedTime;
    int scoreAmount;

    void Awake()
    {
        if(I == null) I = this;
    }

    void OnDestroy()
    {
        if (I == this) I = null;
    }

    protected override void ClearUI()
    {
        timer = null;
        score = null;
    }

    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        timer = root.Q<Label>("elapsed-time-text");
        score = root.Q<Label>("score-text");

        TimerUI(elapsedTime);
        ScoreUI(scoreAmount);
    }

    public void TimerUI(float elapsedTime)
    {
        this.elapsedTime = elapsedTime;
        if(timer == null) return;
        timer.text = $"タイム: {elapsedTime:F1}s";
    }
    public void ScoreUI(int scoreAmount)
    {
        this.scoreAmount = scoreAmount;
        if(score == null) return;
        score.text = $"スコア: {scoreAmount}";
    }
}