using UnityEngine;
using UnityEngine.UIElements;

public class TimeUI : PanelUIBehaviour
{
    Label timer;

    protected override void ClearUI()
    {
        timer = null;
    }

    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        timer = root.Q<Label>("elapsed-time-text");        
    }

    public void TimerUI(float elapsedTime)
    {
        if(timer == null) return;
        timer.text = $"タイム: {elapsedTime:F1}s";
    }
    
}