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

    public void SetSkillData(LogicBase logic, bool isOwned)
    {
        if(logic == null) 
        {
            root.style.display = DisplayStyle.None;
            Logic = null;
            return;
        }

        root.style.display = DisplayStyle.Flex;
        Logic = logic;
        var data = logic.GetSkillData<SkillBaseSO>();
        int level = logic.CurrentLevel.Value;
        skillName.text = data.skillName.ToString();
        skillLevel.text = "レベル" + (level + (isOwned ? 2 : 1));
        Debug.Log($"表示: {data.SkillType}, ID: {logic.GetEntityId()}, Level: {level}, frame: {Time.frameCount}");
        description.text = data.GetDescriptionByLevel(level);
        icon.sprite = data.icon;
    }
}