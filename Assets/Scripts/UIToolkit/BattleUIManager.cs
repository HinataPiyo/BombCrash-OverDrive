using UnityEngine;
using UnityEngine.UIElements;

public class BattleUIManager : MonoBehaviour
{
    public static BattleUIManager I { get; private set; }
    UIDocument uiDoc;

    Label timer;
    Label score;

    void Awake()
    {
        if(I == null) I = this;
        uiDoc = GetComponent<UIDocument>();
        timer = uiDoc.rootVisualElement.Q<Label>("elapsed-time-text");
        score = uiDoc.rootVisualElement.Q<Label>("score-text");
        TimerUI(0f);
        ScoreUI(0);
    }

    public void TimerUI(float elapsedTime) => timer.text = $"Time: {elapsedTime:F1}s";
    public void ScoreUI(int scoreAmount) => score.text = $"score: {scoreAmount}";
}