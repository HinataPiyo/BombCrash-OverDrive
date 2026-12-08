using UnityEngine;
using UnityEngine.UIElements;

public class LevelBar : MonoBehaviour
{
    ProgressBar bar;
    Label level;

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
        root.style.display = DisplayStyle.Flex;
        bar = root.Q<ProgressBar>("level-bar");
        level = root.Q<Label>("level-value");

        bar.highValue = 1;
        bar.value = 0;
        level.text = "Lv1";
    }

    public void SetLevel(int maxValue, int currentValue, int level)
    {
        if(bar == null || this.level == null) return;
        bar.highValue = maxValue;
        bar.value = currentValue;
        this.level.text = "Lv" + (level + 1);
    }
}