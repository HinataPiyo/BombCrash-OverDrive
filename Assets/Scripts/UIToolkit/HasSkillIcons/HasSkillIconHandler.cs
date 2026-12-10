using System.Collections.Generic;
using Skill;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// 常時表示されているスキルアイコン
/// </summary>
public class HasSkillIconHandler : MonoBehaviour
{
    VisualElement container;
    List<VisualElement> icons = new List<VisualElement>();

    Image bombCharacteristicIcon;
    Label bombLabel;

    void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    void OnDestroy()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
        GameManager.Instance.RunCalculator.OnLevelUp -= UpdateBombCharacteristicIcon;
    }

    void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        container = root.Q("has-skills");
        icons = container.Query<VisualElement>("root").ToList();
        bombCharacteristicIcon = root.Q<VisualElement>("bomb-characteristic").Q<Image>();
        bombLabel = root.Q<VisualElement>("bomb-characteristic").Q<Label>();

        UpdateSkillIcons(new List<LogicBase>());
        UpdateBombCharacteristicIcon();
    }

    void Start()
    {
        GameManager.Instance.RunCalculator.OnLevelUp += UpdateBombCharacteristicIcon;
    }

    // 更新スキルアイコン
    public void UpdateSkillIcons(List<LogicBase> skills)
    {
        for(int i = 0; i < icons.Count; i++)
        {
            if(i >= skills.Count) 
            {
                icons[i].style.display = DisplayStyle.None;
                continue;
            }
            
            icons[i].Q<Image>().sprite = skills[i].GetSkillData().icon;
            icons[i].Q<Label>().text = "Lv " + (skills[i].Level + 1);
            icons[i].style.display = DisplayStyle.Flex;
        }
    }

    // 更新爆弾特性アイコン
    void UpdateBombCharacteristicIcon()
    {
        UpgradeRunCalculator calc = GameManager.Instance.RunCalculator;
        if(calc.Bomb.CharacteristicSO == null)
        {
            bombCharacteristicIcon.sprite = null;
            bombLabel.text = "";
            return;
        }
        bombCharacteristicIcon.sprite = calc.Bomb.CharacteristicSO.icon;
        bombLabel.text = "Lv " + (calc.Bomb.BombCharacteristicLevel + 1);
    }
}