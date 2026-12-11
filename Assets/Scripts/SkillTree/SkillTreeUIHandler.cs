using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeUIHandler : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] TextMeshProUGUI cost;
    [SerializeField] Button releaseButton;

    SkillNode selectedNode;

    public event System.Action<SkillNode> OnRelease;

    void Awake()
    {
        releaseButton.onClick.AddListener(ButtonOnClick);
        Reset();
    }

    /// <summary>
    /// 選択中のノードを表示
    /// </summary>
    public void SetNode(SkillNode node)
    {
        description.text = node.NodeDescription();
        selectedNode = node;
        UpdateCost();

        releaseButton.interactable = node.CurrentState == SkillNode.State.Unlocked;
        HasEnoughScrap();
    }

    /// <summary>
    /// コストを更新
    /// </summary>
    void UpdateCost()
    {
        if (selectedNode != null && selectedNode.CurrentState != SkillNode.State.Released)
            cost.text = selectedNode.GetCost().ToString("#,###");
        else cost.text = "";
    }

    // UIを初期化
    void Reset()
    {
        releaseButton.interactable = false;
        description.text = "";
        cost.text = "";
        selectedNode = null;
    }

    /// <summary>
    /// 解放ボタンを押したときの処理
    /// </summary>
    void ButtonOnClick()
    {
        if (selectedNode == null) return;
        AudioManager.Instance.ButtonClick();

        // ノードを解放状態にする
        selectedNode.ChangeState(SkillNode.State.Released);

        // スクラップを減らす
        ScrapResource.Sub(selectedNode.GetCost());
        UpdateCost();
        OnRelease?.Invoke(selectedNode);

        releaseButton.interactable = false;
    }

    /// <summary>
    /// スクラップが足りているか確認する
    /// </summary>
    void HasEnoughScrap()
    {
        if (releaseButton.interactable == false) return;
        if (selectedNode == null)
        {
            releaseButton.interactable = false;
            return;
        }

        bool enough = ScrapResource.Get() >= selectedNode.GetCost();
        releaseButton.interactable = enough;
    }

}