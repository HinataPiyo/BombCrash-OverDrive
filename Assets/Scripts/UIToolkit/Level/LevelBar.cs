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

    void Start()
    {
        GameManager.Instance.RunCalculator.OnLevelUp += SetLevel;
        ExpManager.I.OnExpGain += SetLevel;
    }

    void SetLevel()
    {
        if(bar == null || level == null) return;
        UpgradeRunCalculator calc = GameManager.Instance.RunCalculator;
        bar.highValue = ExpManager.GetRequiredExp(calc.CurrentLevel);
        bar.value = ExpManager.I.CurrentExpAmount;
        level.text = "Lv" + (calc.CurrentLevel + 1);
    }
}