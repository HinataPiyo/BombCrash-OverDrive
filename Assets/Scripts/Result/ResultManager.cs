using System.Collections;
using System.Collections.Generic;
using Skill;
using UnityEngine;
using UnityEngine.Playables;

public class ResultData
{
    public int Score;
    public float Time;
    public int Level;
    public Dictionary<EnemyType, int> Kills = new Dictionary<EnemyType, int>();
    public List<LogicBase> Skills = new List<LogicBase>();
}

public interface IResultable
{
    void OnResult();
}

public class ResultManager : SceneSingleton<ResultManager>
{
    [SerializeField] PlayableDirector result_Director;
    [SerializeField] ResultUIController ui;
    public readonly ResultData ResultData = new ResultData();
    public event System.Action OnTotalingResultData;

    void Start()
    {
        Reset();
    }

    /// <summary>
    /// 倒した敵をカウントする
    /// </summary>
    public void AddKillEnemy(EnemyType type)
    {
        if (!ResultData.Kills.ContainsKey(type))
            ResultData.Kills[type] = 0;
        ResultData.Kills[type]++;
    }

    public void SetSkill(List<LogicBase> skills)
    {
        ResultData.Skills.AddRange(skills);
    }

    public void SetScore(int score)
    {
        ResultData.Score += score;
    }

    public void SetTime(float time)
    {
        ResultData.Time = time;
    }

    public void SetLevel(int level)
    {
        ResultData.Level = level;
    }

    public void Reset()
    {
        ResultData.Score = 0;
        ResultData.Time = 0;
        ResultData.Level = 0;
        ResultData.Kills.Clear();
        ResultData.Skills.Clear();
    }

    /// <summary>
    /// リザルト開始処理
    /// </summary>
    public void StartResult()
    {
        GameManager.Instance.ChangeState(GameState.Result);

        OnTotalingResultData?.Invoke();
        ui.SetResultText(ResultData);
        StartCoroutine(ResultRoutine());
    }

    IEnumerator ResultRoutine()
    {
        // ムービー再生
        result_Director.Play();

        // ムービーが停止するまで待機
        yield return new WaitUntil(() => result_Director.state == PlayState.Paused);
        
    }
}