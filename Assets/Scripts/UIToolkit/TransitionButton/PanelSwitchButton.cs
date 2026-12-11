using UnityEngine;
using UnityEngine.UI;

public class PanelSwitchButton : TransitionButtonBase
{
    [SerializeField] GameObject targetPanel;
    [SerializeField] Button backButton;

    protected override void Initialize()
    {
        backButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.CancelClick();
            targetPanel.SetActive(false);
        });
    }

    protected override void ButtonOnClick()
    {
        AudioManager.Instance.ButtonClick();
        targetPanel.SetActive(true);
    }
}