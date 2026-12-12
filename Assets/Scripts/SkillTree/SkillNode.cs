using UnityEngine;
using UnityEngine.UI;

public abstract class SkillNode : MonoBehaviour
{
    // Locked: 解放不可
    // Unlocked: 解放可能
    // Released: 解放済み
    public enum State { Locked, Unlocked, Released }
    [SerializeField] Button button;


    [Header("前提ノード")]
    [SerializeField] SkillNode prerequisiteNode;


    [Header("コスト")]
    [SerializeField, Range(0, 10000)] int cost;

    public State CurrentState { get; private set; }
    public SkillNode Prerequisite => prerequisiteNode;       // 前提ノード
    public event System.Action<SkillNode> OnClick;
    public int GetCost() => cost;

    void Awake()
    {
        button.onClick.AddListener(OnButtonClick);
        ChangeState(State.Locked);

        bool isUnlock = InUnlock();
        if (isUnlock) ChangeState(State.Unlocked);
    }

    public void ChangeState(State value)
    {
        CurrentState = value;
        button.image.color = GetColorByState();
    }

    /// <summary>
    /// 前提ノードがないか解放済みなら解除可能
    /// </summary>
    public bool InUnlock()
    {
        return prerequisiteNode == null || prerequisiteNode.CurrentState == State.Released;
    }

    /// <summary>
    /// ボタンに処理を登録
    /// </summary>
    void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        AudioManager.Instance.ButtonClick();
        OnClick?.Invoke(this);
    }

    public abstract string NodeDescription();

    Color GetColorByState()
    {
        switch (CurrentState)
        {
            case State.Locked: return Color.gray;
            case State.Unlocked: return Color.white;
            case State.Released: return new Color(1, 0.9f, 1, 1);
        }

        return Color.black;
    }
}