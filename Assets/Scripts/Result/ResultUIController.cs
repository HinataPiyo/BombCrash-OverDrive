using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResultUIController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI time;
    [SerializeField] TextMeshProUGUI score;
    [SerializeField] TextMeshProUGUI level;
    [SerializeField] TextMeshProUGUI getScraps;

    [Header("倒した敵")]
    [SerializeField] Transform killEnemyContent;
    [Header("獲得したスキル")]
    [SerializeField] Transform skillContent;
    [SerializeField] IconUI iconUIPrefab;

    Canvas canvas;

    List<IconUI> icons = new List<IconUI>();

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
        getScraps.text = "";
        foreach (var i in GetComponentsInChildren<IconUI>()) Destroy(i.gameObject);
    }

    public void SetResultText(ResultData data)
    {
        AudioManager.Instance.CountUpIsPlaying(true);
        StartCoroutine(CountUpAnimation(time, data.Time));
        StartCoroutine(CountUpAnimation(score, data.Score, 1f, true));
        StartCoroutine(CountUpAnimation(level, data.Level, 2f, true));
        StartCoroutine(CountUpAnimation(getScraps, data.GetScraps, 3f, true, true));

        foreach (var kill in data.Kills)
        {
            EnemyDataSO enemy = EnemySpawnController.Instance.GetEnemyDataByType(kill.Key);
            if (enemy == null)
            {
                Debug.LogWarning($"SpawnScheduleSOのenemyDatasにMovementType '{kill.Key}' が未登録のため、リザルトのアイコンを表示できません。");
                continue;
            }

            IconUI icon = Instantiate(iconUIPrefab, killEnemyContent);
            icon.Initialize($"x{kill.Value}", enemy.sprite);
            icons.Add(icon);
        }

        if(data.BossKills > 0)
        {
            IconUI icon = Instantiate(iconUIPrefab, killEnemyContent);
            icon.Initialize($"x{data.BossKills}", EnemySpawnController.Instance.GetBossData().sprite);
            icons.Add(icon);
        }

        foreach (var skill in data.Skills)
        {
            IconUI icon = Instantiate(iconUIPrefab, skillContent);
            icon.Initialize($"Lv{skill.CurrentLevel.Value + 1}", skill.GetSkillData<SkillBaseSO>().icon);
            icons.Add(icon);
        }

        StartCoroutine(PopupIcons(3f, 0.2f));
    }

    /// <summary>
    /// カウントアップ表示
    /// </summary>
    IEnumerator CountUpAnimation(TextMeshProUGUI text, float target, float startDely = 0f, bool isInt = false, bool isScrap = false)
    {
        yield return new WaitForSeconds(startDely);

        float duration = 2f;
        float current = 0;
        while (current < target)
        {
            // 目標値まで1秒で終了
            current += target / duration * Time.deltaTime;
            text.text = isInt ? $"{(int)current}" : $"{current:F1}";
            yield return null;
        }

        text.text = isInt ? $"{(int)target}" : $"{target:F1}";
        if(isScrap) 
        {
            AudioManager.Instance.ScrapCountUpEnd();
        }
    }

    /// <summary>
    /// アイコンを順に表示する
    /// </summary>
    IEnumerator PopupIcons(float startDelay, float interval)
    {
        yield return new WaitForSeconds(startDelay);
        foreach (var i in icons) 
        {
            i.PopupAnimation();
            yield return new WaitForSeconds(interval);
        }
    }

    // シグナルで呼ぶ
    public void Show() => canvas.enabled = true;
    void Hide() => canvas.enabled = false;
}