using UnityEngine;
using UnityEngine.UI;

public class PanelSwitchButton : TransitionButtonBase
{
    [SerializeField] GameObject targetPanel;
    [SerializeField] Button backButton;

    protected override void Initialize()
    {
        backButton.onClick.AddListener(() => targetPanel.SetActive(false));
    }

    protected override void ButtonOnClick()
    {
        targetPanel.SetActive(true);
    }
}