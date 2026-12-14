using System.Collections;
using System.Collections.Generic;
using Skill;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;


/// <summary>
/// Time：どれだけ生き残れたか
/// Score：どれだけ素早く敵を処理できたか
/// Scraps：敵を倒して得た、次のプレイにつながる報酬
/// </summary>
public class ResultData
{
    // 通常敵1体につき1スクラップを保証し、スコアから最大で撃破数の20%相当をボーナスとして加えます
    public static readonly float ScrapsPerScore = 0.2f;
    public int Score;
    public float Time;
    public int Level;
    public int GetScraps;
    public Dictionary<MovementType, int> Kills = new Dictionary<MovementType, int>();
    public int BossKills;
    public List<LogicBase> Skills = new List<LogicBase>();
}

public interface IResultable
{
    void OnResult();
}

public class ResultManager : SceneSingleton<ResultManager>
{
    static readonly WaitForSeconds WaitTargetZoom = new WaitForSeconds(3f);
    static readonly float ZoomOutStep = 0.05f;
    static readonly float TargetZoom = 2f;
    public readonly ResultData ResultData = new ResultData();
    public event System.Action OnTotalingResultData;

    [SerializeField] PlayableDirector result_Director;
    [SerializeField] ResultUIController ui;
    [SerializeField] GameObject gameOverEffect;
    [SerializeField] CinemachineCamera cam;

    EnemyController gameOver_Enemy;

    void Start()
    {
        Reset();
    }

    /// <summary>
    /// 倒した敵をカウントする
    /// </summary>
    public void AddKillEnemy(MovementType type)
    {
        if (!ResultData.Kills.ContainsKey(type)) ResultData.Kills[type] = 0;
        ResultData.Kills[type]++;
    }
    
    public void AddKillBoss()
    {
        ResultData.BossKills++;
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
        ResultData.GetScraps = 0;
        ResultData.Kills.Clear();
        ResultData.Skills.Clear();
        ResultData.BossKills = 0;
    }

    /// <summary>
    /// リザルト開始処理
    /// </summary>
    public void StartResult(EnemyController gameOver_Enemy)
    {
        this.gameOver_Enemy = gameOver_Enemy;
        GameManager.Instance.ChangeState(GameState.Result);

        // リザルト計算
        OnTotalingResultData?.Invoke();
        ResultData.GetScraps = ScrapResource.CalculateGetScrapsByResultScore(ResultData.Kills.Count, ResultData.Score, ResultData.ScrapsPerScore);

        StartCoroutine(ResultRoutine());
    }

    IEnumerator ResultRoutine()
    {
        AudioManager.Instance.StopBgm();
        float defaultSize = cam.Lens.OrthographicSize;

        // ゲームオーバーとなった原因の敵をズームイン
        cam.Target.TrackingTarget = gameOver_Enemy.transform;
        cam.Lens.OrthographicSize = TargetZoom;
        gameOver_Enemy.BeforeExplosionAnimation();
        yield return WaitTargetZoom;

        // カメラ追従解除
        cam.Target.TrackingTarget = transform;

        // 徐々にカメラをズームアウトする
        while (cam.Lens.OrthographicSize < defaultSize)
        {
            cam.Lens.OrthographicSize += ZoomOutStep;
            yield return null;
        }

        // ゲームオーバー時の演出(大爆発)
        Instantiate(gameOverEffect, gameOver_Enemy.transform.position, Quaternion.identity);
        CameraShake.I.Shake(0.5f, 5f, 1f);
        EnemySpawnController.Instance.TargetDestroyed(gameOver_Enemy);
        AudioManager.Instance.BombBigExplosion();

        // 敵を全て破壊
        EnemySpawnController.Instance.DestroyEnemies();

        // ムービー再生
        result_Director.Play();

        AudioManager.Instance.ResultBgm();

        // ムービーが停止するまで待機
        yield return new WaitUntil(() => result_Director.state == PlayState.Paused);
        

        ui.SetResultText(ResultData);
        ScrapResource.Add(ResultData.GetScraps);        // スクラップを追加する

        GameManager.Instance.ChangeState(GameState.None);
    }

    public void PlaySEPlayerFaceCollide()
    {
        AudioManager.Instance.PlayerFaceCollide();
    }
}