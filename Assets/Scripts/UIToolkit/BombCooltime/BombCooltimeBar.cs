using UnityEngine;
using UnityEngine.UIElements;

public class BombCooltimeBar : MonoBehaviour
{
    ProgressBar bar;
    void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }
    void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        bar = root.Q<ProgressBar>("cooltime-bar");
        SetValue(0f, 1f);
    }
    void OnDisable()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
    }

    public void SetValue(float v, float max)
    {
        if(bar == null) return;
        bar.highValue = max;
        bar.value = v;
    }
}