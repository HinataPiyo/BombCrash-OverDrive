using System;
using System.Collections.Generic;
using Skill;
using UnityEngine;
using UnityEngine.UIElements;

public class SkillSelectPanel : PanelUIBehaviour
{
    [SerializeField] SkillHandler skillHandler;
    VisualElement root;
    List<SkillSelectCard> cards = new List<SkillSelectCard>();
    List<VisualElement> hasSkillIcons = new List<VisualElement>();
    Label rerollLabel;
    Button rerollButton;
    readonly Dictionary<Button, Action> cardCallbacks = new Dictionary<Button, Action>();


    UpgradeRunCalculator calculator;
    bool started;
    bool initializedUI;
    bool isShowing;
    LogicBase[] choices;
    int rerollsCount;

    public static readonly int MaxSkillCards = 3;
    static readonly int MaxRerolls = 2;
    

    protected override void OnEnable()
    {
        base.OnEnable();
        if (started) Subscribe();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (calculator != null) calculator.OnLevelUp -= Show;
    }

    protected override void ClearUI()
    {
        foreach (var callback in cardCallbacks)
            callback.Key.clicked -= callback.Value;
        cardCallbacks.Clear();
        root = null;
        cards.Clear();
        hasSkillIcons.Clear();
    }

    protected override void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        this.root = root.Q("level-up-panel");
        Reset();

        if (!initializedUI)
        {
            initializedUI = true;
            Hide();
        }
        else if (isShowing)
        {
            this.root.style.display = DisplayStyle.Flex;
            UpdateCards();
        }
        else
        {
            this.root.style.display = DisplayStyle.None;
        }
    }

    void Start()
    {
        started = true;
        Subscribe();
    }

    void Subscribe()
    {
        calculator = GameManager.Instance.RunCalculator;
        calculator.OnLevelUp += Show;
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

            Action callback = () =>
            {
                Hide();
                AudioManager.Instance.SkillSelected();
                SkillType type = card.Logic.GetSkillData<SkillBaseSO>().SkillType;
                skillHandler.AcquireSkill(type);
            };
            button.clicked += callback;
            cardCallbacks.Add(button, callback);

            card.OnUIReload(button);
            cards.Add(card);
        }

        VisualElement rerollContainer = root.Q<VisualElement>("reroll-container");
        rerollLabel = rerollContainer.Q<Label>();
        rerollButton = rerollContainer.Q<Button>();

        rerollLabel.text = $"残り{MaxRerolls - rerollsCount}回";

        rerollButton.clicked += () =>
        {
            if(rerollsCount < MaxRerolls)
            {
                AudioManager.Instance.SkillReroll();
                choices = skillHandler.GetRandomSkills();
                UpdateCards();
                rerollsCount++;

                rerollLabel.text = $"残り{MaxRerolls - rerollsCount}回";
                IsRerollable();
            }
        };

        foreach (var icon in hasSkillIcons)
        {
            icon.style.display = DisplayStyle.None;
        }
    }

    void Show()
    {
        if (root == null)
        {
            Debug.LogError("スキル選択画面が初期化されていません。", this);
            return;
        }

        choices = skillHandler.GetRandomSkills();
        if (choices.Length == 0)
        {
            Debug.LogWarning("選択可能なスキルがないため、スキル選択画面を表示しません。");
            return;
        }

        GameManager.Instance.ChangeState(GameState.Paused);
        isShowing = true;
        root.style.display = DisplayStyle.Flex;
        root.pickingMode = PickingMode.Position;
        UpdateCards();
    }

    void UpdateCards()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            if (i < choices.Length)
                cards[i].SetSkillData(choices[i], skillHandler.HasSkill(choices[i].GetSkillData<SkillBaseSO>().SkillType));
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
                hasSkillIcons[i].Q<Image>().sprite = owneds[i].GetSkillData<SkillBaseSO>().icon;
            }
            else hasSkillIcons[i].style.display = DisplayStyle.None;
        }
    }

    public void Hide()
    {
        isShowing = false;
        choices = null;
        root.style.display = DisplayStyle.None;
        root.pickingMode = PickingMode.Ignore;
        GameManager.Instance.ChangeState(GameState.Playing);
    }

    void IsRerollable()
    {
        if(rerollsCount >= MaxRerolls)
        {
            rerollButton.SetEnabled(false);
            rerollButton.pickingMode = PickingMode.Ignore;
        }
    }
}