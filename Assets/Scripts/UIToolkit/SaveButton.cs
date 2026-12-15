using UnityEngine;
using UnityEngine.UI;

public class SaveButton : MonoBehaviour
{
    [SerializeField] Button seveButton;
    [SerializeField] Button loadButton;

    void Start()
    {
        seveButton.onClick.AddListener(OnSave);
        loadButton.onClick.AddListener(OnLoad);
        RefreshLoadButton();

        GameManager.Instance.OnSaveDataLoadBlocked += RefreshLoadButton;
    }

    void OnDestroy()
    {
        if (seveButton != null) seveButton.onClick.RemoveListener(OnSave);
        if (loadButton != null) loadButton.onClick.RemoveListener(OnLoad);
        if(GameManager.Instance != null)
            GameManager.Instance.OnSaveDataLoadBlocked -= RefreshLoadButton;
    }

    void OnSave()
    {
        AudioManager.Instance.ButtonClick();
        GameManager.Instance.PlayerDataSave();
        RefreshLoadButton();
    }

    void OnLoad()
    {
        AudioManager.Instance.ButtonClick();
        GameManager.Instance.PlayerDataLoad();
        RefreshLoadButton();
    }

    // セーブデータが無いときはLoadを押せないようにする
    void RefreshLoadButton() 
    {
        bool canLoad = GameManager.Instance.CanLoadPlayerData;
        seveButton.interactable = !canLoad;     // ロードできないときは何かしら変更があったためSave可能
        loadButton.interactable = canLoad;      // ロードできる場合は、何も変更していなくて、SaveDataがある場合に可能
    }
}