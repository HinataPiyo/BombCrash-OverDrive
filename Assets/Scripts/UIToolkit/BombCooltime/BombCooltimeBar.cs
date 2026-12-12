using UnityEngine;
using UnityEngine.UIElements;

public class BombCooltimeBar : PanelUIBehaviour
{
    ProgressBar bar;
    float value = 1f;
    float maximum = 1f;
    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        bar = root.Q<ProgressBar>("cooltime-bar");
        SetValue(value, maximum);
    }
    protected override void ClearUI()
    {
        bar = null;
    }

    public void SetValue(float v, float max)
    {
        value = v;
        maximum = max;
        if(bar == null) return;
        bar.highValue = max;
        bar.value = v;
    }
}