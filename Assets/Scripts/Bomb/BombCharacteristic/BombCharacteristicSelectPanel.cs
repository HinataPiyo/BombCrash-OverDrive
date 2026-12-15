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

    BombCharacteristicSO selectedCharacteristic;
    Dictionary<BombCharacteristicSO, Button> buttons = new Dictionary<BombCharacteristicSO, Button>();
    BombCharacteristicProgress Progress => GameManager.Instance.CharacteristicProgress;

    void Awake()
    {
        IconUI[] icons = skillContainer.GetComponentsInChildren<IconUI>();
        foreach (var i in icons) Destroy(i.gameObject);

        var characteristics = GameManager.Instance.BombCharacteristics;
        for (int i = 0; i < characteristics.Count; i++)
        {
            int index = i;
            Button button = Instantiate(skillPrefab, skillContainer).GetComponent<Button>();
            button.GetComponent<IconUI>().SetIcon(characteristics[index].icon);
            button.onClick.AddListener(() => Select(characteristics[index]));
            buttons.Add(characteristics[index], button);
        }

        releaseButton.onClick.AddListener(() => ReleaseButtonOnClick());
        GameManager.Instance.OnPlayerDataLoaded += RefreshAfterLoad;

        Reset();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnPlayerDataLoaded -= RefreshAfterLoad;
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
        State s = Progress.GetState(selectedCharacteristic.type);
        
        switch (s)
        {
            case State.Unlocked:
                AudioManager.Instance.ButtonClick();
                Progress.Equip(selectedCharacteristic.type);
                GameManager.Instance.RunCalculator.Bomb.SetBombCharacteristic(Progress.Equipped);
                UpdateEquippedIcon();
                break;
            case State.Locked:
                AudioManager.Instance.ReleaseButtonClick();
                Progress.Unlock(selectedCharacteristic.type);
                ScrapResource.Sub(selectedCharacteristic.releaseCost);
                break;
        }

        GameManager.Instance.MarkPlayerDataChanged();
        UpdateUI();
    }

    /// <summary>
    /// 装着中のアイコン更新
    /// </summary>
    public void UpdateEquippedIcon()
    {
        var equipped = Progress.Equipped;
        if(equipped == null) return;
        equippedIcon.SetIcon(equipped.icon);
    }

    void RefreshAfterLoad()
    {
        UpdateEquippedIcon();
        if (selectedCharacteristic != null) UpdateUI();
        else UpdateColorByStates();
    }

    void UpdateUI()
    {
        // 解放していたら 装着 未開放なら 研究
        releaseCost.text = GetReleaseCost();
        State state = Progress.GetState(selectedCharacteristic.type);
        releaseButton.GetComponentInChildren<TextMeshProUGUI>().text = GetIsEquipOrRelease(state);
        releaseButton.interactable = IsButtonActive(state);
        UpdateColorByStates();
    }

    void UpdateColorByStates()
    {
        foreach (var b in buttons)
        {
            b.Value.GetComponent<Image>().color = GetColorByState(Progress.GetState(b.Key.type));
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
        if (s == State.Equipped) return false;
        return s != State.Locked || ScrapResource.Has(selectedCharacteristic.releaseCost);
    }

    // 解放時のコスト取得 解放済みなら表示しない
    string GetReleaseCost()
    {
        if (Progress.GetState(selectedCharacteristic.type) != State.Locked) return "";
        return selectedCharacteristic.releaseCost.ToString("#,###");
    }
}