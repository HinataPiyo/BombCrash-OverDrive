using System.Collections.Generic;
using Skill;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;

public class SkillSelectPanel : MonoBehaviour
{
    [SerializeField] SkillHandler skillHandler;
    VisualElement root;
    List<SkillSelectCard> cards = new List<SkillSelectCard>();
    List<VisualElement> hasSkillIcons = new List<VisualElement>();

    public static readonly int MaxSkillCards = 3;

    void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    void OnDisable()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
        GameManager.Instance.RunCalculator.OnLevelUp -= Show;
    }

    void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        this.root = root.Q("root");
        Reset();
        Hide();
    }

    void Start()
    {
        GameManager.Instance.RunCalculator.OnLevelUp += Show;     // レベルアップ時に表示
    }

    void Reset()
    {
        VisualElement skillCardContainer = root.Q<VisualElement>("skill-selects-container");

        cards.Clear();
        hasSkillIcons.Clear();

        List<Button> buttons = skillCardContainer.Query<Button>().ToList();
        hasSkillIcons = root.Query("has-skill-icon").ToList();
        foreach (var button in buttons)
        {
            SkillSelectCard card = new SkillSelectCard();

            button.clicked += () =>
            {
                Hide();
                SkillType type = card.Logic.GetSkillData().SkillType;
                skillHandler.AcquireSkill(type);
            };

            card.OnUIReload(button);
            cards.Add(card);
        }

        foreach (var icon in hasSkillIcons)
        {
            icon.style.display = DisplayStyle.None;
        }
    }

    void Show()
    {
        LogicBase[] logic = skillHandler.GetRandomSkills();
        if (logic.Length == 0)
        {
            Debug.LogWarning("選択可能なスキルがないため、スキル選択画面を表示しません。");
            return;
        }

        GameManager.Instance.ChangeState(GameState.Paused);
        root.style.display = DisplayStyle.Flex;

        for (int i = 0; i < cards.Count; i++)
        {
            if (i < logic.Length)
                cards[i].SetSkillData(logic[i], skillHandler.HasSkill(logic[i].GetSkillData().SkillType));
            else
                cards[i].SetSkillData(null, false);
        }

        LogicBase[] owneds = skillHandler.GetOwnedSkillArray();

        // 所持中のスキルアイコン表示
        for (int i = 0; i < hasSkillIcons.Count; i++)
        {
            if (i < owneds.Length)
            {
                hasSkillIcons[i].style.display = DisplayStyle.Flex;
                hasSkillIcons[i].Q<Image>().sprite = owneds[i].GetSkillData().icon;
            }
            else hasSkillIcons[i].style.display = DisplayStyle.None;
        }
    }

    public void Hide()
    {
        root.style.display = DisplayStyle.None;
        GameManager.Instance.ChangeState(GameState.Playing);
    }
}