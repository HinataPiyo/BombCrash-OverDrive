using Skill;
using UnityEngine;
using UnityEngine.UIElements;

public class SkillSelectCard
{
    VisualElement root;
    Label skillName;
    Label skillLevel;
    Label description;

    Image icon;

    public LogicBase Logic { get; private set; }

    public void OnUIReload(VisualElement root)
    {
        this.root = root;
        skillName = root.Q<Label>("name-value");
        skillLevel = root.Q<Label>("level-value");
        description = root.Q<Label>("description-value");
        icon = root.Q<Image>("icon-image");
    }

    public void SetSkillData(LogicBase logic)
    {
        if(logic == null) 
        {
            root.style.display = DisplayStyle.None;
            Logic = null;
            return;
        }

        root.style.display = DisplayStyle.Flex;
        Logic = logic;
        var data = logic.GetSkillData();
        skillName.text = data.SkillType.ToString();
        skillLevel.text = "レベル" + (logic.Level + 1);
        Debug.Log($"<color=green>Level: {logic.Level}, Display: {logic.Level + 1}</color>");
        description.text = data.GetDescriptionByLevel(logic.Level);
        icon.sprite = data.icon;
    }
}