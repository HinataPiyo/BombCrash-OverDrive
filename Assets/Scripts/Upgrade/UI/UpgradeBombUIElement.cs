using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeBombUIElement : MonoBehaviour
{
    [SerializeField] UpgradeBombCalculator.UpgradeType type;
    [SerializeField] TextMeshProUGUI level;
    [SerializeField] TextMeshProUGUI cost;
    [SerializeField] TextMeshProUGUI paramater;
    [SerializeField] Button upgradeButton;

    public UpgradeBombCalculator.UpgradeType Type => type;

    public event System.Action<UpgradeBombCalculator.UpgradeType> onUpgrade;
    void Start()
    {
        upgradeButton.onClick.AddListener(() => 
        {
            AudioManager.Instance.UpgradeButtonClick();
            onUpgrade?.Invoke(type);
        });
    }

    public void UpdateUI(string lvl, string c, string param, bool canUpgrade)
    {
        level.text = lvl;
        cost.text = c;
        paramater.text = param;
        upgradeButton.interactable = canUpgrade;
    }

}