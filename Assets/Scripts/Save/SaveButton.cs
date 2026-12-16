using UnityEngine;
using UnityEngine.UI;

public class SaveButton : MonoBehaviour
{
    [SerializeField] Button seveButton;
    [SerializeField] Button loadButton;

    [SerializeField] TextUI text;

    static readonly string SaveText = "セーブしました";
    static readonly string LoadText = "ロードしました";

    void Start()
    {
        seveButton.onClick.AddListener(OnSave);
        loadButton.onClick.AddListener(OnLoad);
        RefreshLoadButton();

        GameManager.Instance.OnSaveAvailabilityChanged += RefreshLoadButton;
        SaveManager.OnSaveStateChanged += RefreshLoadButton;
    }

    void OnDestroy()
    {
        if (seveButton != null) seveButton.onClick.RemoveListener(OnSave);
        if (loadButton != null) loadButton.onClick.RemoveListener(OnLoad);
        if(GameManager.Instance != null)
            GameManager.Instance.OnSaveAvailabilityChanged -= RefreshLoadButton;
        SaveManager.OnSaveStateChanged -= RefreshLoadButton;
    }

    void OnSave()
    {
        PopUpText(SaveText);
        AudioManager.Instance.ButtonClick();
        GameManager.Instance.PlayerDataSave();
        RefreshLoadButton();
    }

    void OnLoad()
    {
        AudioManager.Instance.ButtonClick();
        if (GameManager.Instance.PlayerDataLoad())
            PopUpText(LoadText);
        RefreshLoadButton();
    }

    void PopUpText(string msg)
    {
        text.enabled = true;
        text.SetText(msg);
        text.GetComponent<Animator>().SetTrigger("popup");
    }

    void RefreshLoadButton() 
    {
        seveButton.interactable = GameManager.Instance.CanSavePlayerData;
        loadButton.interactable = GameManager.Instance.CanLoadPlayerData;
    }
}