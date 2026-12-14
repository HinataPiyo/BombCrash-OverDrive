using UnityEngine;

public class UpgradeBombUIController : MonoBehaviour
{
    UpgradeBombUIElement[] elements;
    void Awake()
    {
        elements = GetComponentsInChildren<UpgradeBombUIElement>();
        UpgradeBombCalculator bomb = GameManager.Instance.RunCalculator.Bomb;
        foreach (var e in elements)
        {
            e.onUpgrade += ButtonOnClick;
            UpdateUI(e);
        }
    }

    void OnDestroy()
    {
        foreach (var element in elements)
            if (element != null) element.onUpgrade -= ButtonOnClick;
    }

    bool HasEnoughScrap(int cost)
    {
        int scrap = ScrapResource.Get();
        return scrap >= cost;
    }

    public void ButtonOnClick(UpgradeBombCalculator.UpgradeType type)
    {
        // レベルアップ処理
        GameManager.Instance.SaveDataLoadBlock();       // セーブデータ読み込みブロック
        UpgradeBombCalculator bomb = GameManager.Instance.RunCalculator.Bomb;
        int cost = bomb.GetCost(type);
        ScrapResource.Sub(cost);
        
        bomb.LevelUp(type);
        // UI更新
        foreach (var e in elements) UpdateUI(e);
    }

    void UpdateUI(UpgradeBombUIElement e)
    {
        UpgradeBombCalculator bomb = GameManager.Instance.RunCalculator.Bomb;
        
        bool max = bomb.IsMaxLevel(e.Type);
        bool buy = max ? false : HasEnoughScrap(bomb.GetCost(e.Type));
        string lvl = max ? "MAX" : "Lv " + (bomb.GetLevel(e.Type) + 1);
        string cost = bomb.GetCost(e.Type).ToString();
        string param = bomb.GetParam(e.Type);

        e.UpdateUI(lvl, cost, param, buy);
    }
}