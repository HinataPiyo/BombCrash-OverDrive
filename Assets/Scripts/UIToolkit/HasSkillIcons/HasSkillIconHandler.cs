using System.Collections.Generic;
using Skill;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// 常時表示されているスキルアイコン
/// </summary>
public class HasSkillIconHandler : PanelUIBehaviour
{
    VisualElement container;
    List<VisualElement> icons = new List<VisualElement>();
    readonly List<LogicBase> displayedSkills = new List<LogicBase>();

    Image bombCharacteristicIcon;
    Label bombLabel;
    UpgradeRunCalculator calculator;
    bool started;

    protected override void OnEnable()
    {
        base.OnEnable();
        if (started) Subscribe();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (calculator != null) calculator.OnLevelUp -= UpdateBombCharacteristicIcon;
    }

    protected override void ClearUI()
    {
        container = null;
        icons.Clear();
        bombCharacteristicIcon = null;
        bombLabel = null;
    }

    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        container = root.Q("has-skills");
        icons = container.Query<VisualElement>("root").ToList();
        bombCharacteristicIcon = root.Q<VisualElement>("bomb-characteristic").Q<Image>();
        bombLabel = root.Q<VisualElement>("bomb-characteristic").Q<Label>();

        UpdateSkillIcons(displayedSkills);
        UpdateBombCharacteristicIcon();
    }

    void Start()
    {
        started = true;
        Subscribe();
    }

    void Subscribe()
    {
        calculator = GameManager.Instance.RunCalculator;
        calculator.OnLevelUp += UpdateBombCharacteristicIcon;
    }

    // 更新スキルアイコン
    public void UpdateSkillIcons(List<LogicBase> skills)
    {
        if (!ReferenceEquals(skills, displayedSkills))
        {
            displayedSkills.Clear();
            displayedSkills.AddRange(skills);
        }

        for(int i = 0; i < icons.Count; i++)
        {
            if(i >= displayedSkills.Count)
            {
                icons[i].style.display = DisplayStyle.None;
                continue;
            }
            
            icons[i].Q<Image>().sprite = displayedSkills[i].GetSkillData<SkillBaseSO>().icon;
            var level = displayedSkills[i].CurrentLevel;
            icons[i].Q<Label>().text = level.IsMax() ? UpgradeBombCalculator.MaxLevelText : "Lv " + (level.Value + 1);
            icons[i].style.display = DisplayStyle.Flex;
        }
    }

    // 更新爆弾特性アイコン
    void UpdateBombCharacteristicIcon()
    {
        if (bombCharacteristicIcon == null || bombLabel == null) return;
        UpgradeRunCalculator calc = GameManager.Instance.RunCalculator;
        if(calc.Bomb.CharacteristicSO == null)
        {
            bombCharacteristicIcon.sprite = null;
            bombLabel.text = "";
            return;
        }
        bombCharacteristicIcon.sprite = calc.Bomb.CharacteristicSO.icon;
        bombLabel.text = calc.Bomb.IsMaxBombCharacteristicLevel ? UpgradeBombCalculator.MaxLevelText : "Lv " + (calc.Bomb.BombCharacteristicLevel + 1);
    }
}