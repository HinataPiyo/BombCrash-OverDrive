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
    List<Image> icons = new List<Image>();

    Image bombCharacteristicIcon;

    void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    void OnDestroy()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        container = root.Q("has-skills");
        icons = container.Query<Image>("icon-image").ToList();
        bombCharacteristicIcon = root.Q<VisualElement>("bomb-characteristic").Q<Image>();

        UpdateSkillIcons(new List<LogicBase>());
        UpdateBombCharacteristicIcon(GameManager.Instance.RunCalculator.Bomb.CharacteristicSO?.icon);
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
            
            icons[i].sprite = skills[i].GetSkillData().icon;
            icons[i].style.display = DisplayStyle.Flex;
        }
    }

    // 更新爆弾特性アイコン
    public void UpdateBombCharacteristicIcon(Sprite icon)
    {
        bombCharacteristicIcon.sprite = icon;
    }
}