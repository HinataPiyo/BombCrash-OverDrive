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
        SetValue(1f, 1f);       // 最初は投擲できる状態なので満タン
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