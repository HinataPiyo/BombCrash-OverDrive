using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BombCharacteristicSelectPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI skillName;
    [SerializeField] TextMeshProUGUI skillDescription;
    [SerializeField] TextMeshProUGUI releaseCost;
    [SerializeField] Button releaseButton;

    [SerializeField] Transform skillContainer;
    [SerializeField] GameObject skillPrefab;

    [SerializeField] IconUI equippedIcon;

    [SerializeField] BombCharacteristicSO[] characteristics;

    BombCharacteristicSO selectedCharacteristic;
    Dictionary<BombCharacteristicSO, Button> buttons = new Dictionary<BombCharacteristicSO, Button>();
    static Dictionary<BombCharacteristicSO, State> States = new Dictionary<BombCharacteristicSO, State>();

    void Awake()
    {
        IconUI[] icons = skillContainer.GetComponentsInChildren<IconUI>();
        foreach (var i in icons) Destroy(i.gameObject);

        for (int i = 0; i < characteristics.Length; i++)
        {
            int index = i;
            Button button = Instantiate(skillPrefab, skillContainer).GetComponent<Button>();
            button.GetComponent<IconUI>().SetIcon(characteristics[index].icon);
            button.onClick.AddListener(() => Select(characteristics[index]));
            buttons.Add(characteristics[index], button);
            if (!States.ContainsKey(characteristics[index]))
                States.Add(characteristics[index], State.Locked);
        }

        releaseButton.onClick.AddListener(() => ReleaseButtonOnClick());

        Reset();
    }

    void Reset()
    {
        skillName.text = "";
        skillDescription.text = "";
        releaseCost.text = "";
        selectedCharacteristic = null;
        releaseButton.interactable = false;
        releaseButton.GetComponentInChildren<TextMeshProUGUI>().text = "";
        UpdateColorByStates();
        UpdateEquippedIcon();
    }

    /// <summary>
    /// 爆弾特性を選択したときの処理
    /// </summary>
    void Select(BombCharacteristicSO characteristic)
    {
        AudioManager.Instance.ButtonClick();
        selectedCharacteristic = characteristic;
        skillName.text = characteristic.characteristicName;
        skillDescription.text = characteristic.GetDescription();
       
        UpdateUI();
    }

    /// <summary>
    /// 解放・装着ボタンを押下した際の処理
    /// </summary>
    void ReleaseButtonOnClick()
    {
        State s = States[selectedCharacteristic];
        
        switch (s)
        {
            case State.Unlocked:
                AudioManager.Instance.ButtonClick();
                States[selectedCharacteristic] = State.Equipped;
                UpdateEquippedIcon();
                // 装着処理
                GameManager.Instance.RunCalculator.Bomb.SetBombCharacteristic(selectedCharacteristic);
                break;
            case State.Locked:
                AudioManager.Instance.ReleaseButtonClick();
                States[selectedCharacteristic] = State.Unlocked;
                ScrapResource.Sub(selectedCharacteristic.releaseCost);
                break;
        }

        GameManager.Instance.SaveDataLoadBlock();       // セーブデータ読み込みブロック
        UpdateUI();
    }

    /// <summary>
    /// 装着中のアイコン更新(装着処理も)
    /// </summary>
    public void UpdateEquippedIcon()
    {
        foreach (var s in States)
        {
            if (s.Value == State.Equipped)
            {
                equippedIcon.SetIcon(s.Key.icon);
                GameManager.Instance.RunCalculator.Bomb.SetBombCharacteristic(s.Key);
            }
        }
    }

    void UpdateUI()
    {
        // 解放していたら 装着 未開放なら 研究
        releaseCost.text = GetReleaseCost();
        releaseButton.GetComponentInChildren<TextMeshProUGUI>().text = GetIsEquipOrRelease(States[selectedCharacteristic]);
        releaseButton.interactable = IsButtonActive(States[selectedCharacteristic]);
        UpdateColorByStates();
    }

    void UpdateColorByStates()
    {
        foreach (var b in buttons)
        {
            b.Value.GetComponent<Image>().color = GetColorByState(States[b.Key]);
        }
    }

    Color GetColorByState(State s)
    {
        switch (s)
        {
            case State.Locked: return Color.gray;
            case State.Unlocked: return Color.white;
            case State.Equipped: return Color.cyan;
        }
        return Color.white;
    }

    string GetIsEquipOrRelease(State s)
    {
        switch (s)
        {
            case State.Locked: return "研究";
            case State.Unlocked: return "装着";
            case State.Equipped: return "";
            default: return "";
        }
    }

    // ボタンが有効かどうか
    bool IsButtonActive(State s)
    {
        // ロック中の場合、スクラップの量を確認する
        if(s == State.Locked)
        {
            bool hasEnoughScrap = ScrapResource.Has(selectedCharacteristic.releaseCost);
            releaseButton.interactable = hasEnoughScrap;

            return hasEnoughScrap;
        }
        else
        {
            releaseButton.interactable = true;
            return true;
        }
    }

    // 解放時のコスト取得 解放済みなら表示しない
    string GetReleaseCost()
    {
        if (States[selectedCharacteristic] != State.Locked) return "";
        return selectedCharacteristic.releaseCost.ToString("#,###");
    }
}