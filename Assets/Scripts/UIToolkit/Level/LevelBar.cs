using UnityEngine;
using UnityEngine.UIElements;

public class LevelBar : PanelUIBehaviour
{
    ProgressBar bar;
    Label level;
    UpgradeRunCalculator calculator;
    ExpManager expManager;
    bool started;

    protected override void OnEnable()
    {
        if (started) Subscribe();
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (calculator != null) calculator.OnLevelUp -= SetLevel;
        if (expManager != null) expManager.OnExpGain -= SetLevel;
    }

    protected override void ClearUI()
    {
        bar = null;
        level = null;
    }

    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        root.style.display = DisplayStyle.Flex;
        bar = root.Q<ProgressBar>("level-bar");
        level = root.Q<Label>("level-value");

        bar.highValue = 1;
        bar.value = 0;
        level.text = "Lv1";
        if (started) SetLevel();
    }

    void Start()
    {
        started = true;
        Subscribe();
        SetLevel();
    }

    void Subscribe()
    {
        calculator = GameManager.Instance.RunCalculator;
        expManager = ExpManager.Instance;
        calculator.OnLevelUp += SetLevel;
        expManager.OnExpGain += SetLevel;
    }

    void SetLevel()
    {
        if(bar == null || level == null) return;
        bar.highValue = ExpManager.GetRequiredExp(calculator.PlayerCurrentLevel.Value);
        bar.value = expManager.CurrentExpAmount;
        level.text = "Lv" + (calculator.PlayerCurrentLevel.Value + 1);
    }
}