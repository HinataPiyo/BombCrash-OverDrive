using System.Collections.Generic;
using Skill;
using UnityEngine;
using UnityEngine.UIElements;

public class HasSkillIconHandler : MonoBehaviour
{
    VisualElement container;
    List<Image> icons = new List<Image>();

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

        UpdateSkillIcons(new List<LogicBase>());
    }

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
}