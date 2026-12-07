using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultUIController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI time;
    [SerializeField] TextMeshProUGUI score;
    [SerializeField] TextMeshProUGUI level;

    [Header("倒した敵")]
    [SerializeField] Transform killEnemyContent;
    [Header("獲得したスキル")]
    [SerializeField] Transform skillContent;
    [SerializeField] IconUI iconUIPrefab;

    Canvas canvas;

    void Awake()
    {
        canvas = GetComponent<Canvas>();
        Reset();
    }

    void Start()
    {
        Hide();
    }

    void Reset()
    {
        time.text = "";
        score.text = "";
        level.text = "";
        foreach(var i in GetComponentsInChildren<IconUI>()) Destroy(i.gameObject);
    }

    public void SetResultText(ResultData data)
    {
        time.text = $"{data.Time:F1}s";
        score.text = $"{data.Score}";
        level.text = data.Level.ToString();

        foreach (var kill in data.Kills)
        {
            IconUI icon = Instantiate(iconUIPrefab, killEnemyContent);
            EnemyDataSO enemy = EnemySpawnController.Instance.GetEnemyDataByType(kill.Key);
            icon.SetIcon(enemy.sprite);
            icon.SetCount($"x{kill.Value}");
        }

        foreach (var skill in data.Skills)
        {
            IconUI icon = Instantiate(iconUIPrefab, skillContent);
            icon.SetIcon(skill.GetSkillData().icon);
            icon.SetCount($"Lv{skill.Level + 1}");
        }
    }

    // シグナルで呼ぶ
    public void Show() => canvas.enabled = true;
    void Hide() => canvas.enabled = false;
}