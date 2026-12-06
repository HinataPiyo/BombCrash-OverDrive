using UnityEngine;
using UnityEngine.UIElements;

public class BattleUIManager : MonoBehaviour
{
    public static BattleUIManager I { get; private set; }

    Label timer;
    Label score;

    void Awake()
    {
        if(I == null) I = this;
    }

    void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    void OnDisable()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        timer = root.Q<Label>("elapsed-time-text");
        score = root.Q<Label>("score-text");

        TimerUI(0f);
        ScoreUI(0);
    }

    public void TimerUI(float elapsedTime)
    {
        if(timer == null) return;
        timer.text = $"Time: {elapsedTime:F1}s";
    }
    public void ScoreUI(int scoreAmount)
    {
        if(score == null) return;
        score.text = $"score: {scoreAmount}";
    }
}