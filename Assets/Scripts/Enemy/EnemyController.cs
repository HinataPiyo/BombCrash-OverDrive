using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(DamageHandler))]
public class EnemyController : MonoBehaviour, IPlayerAffectable, ICountStopEffect, ITimeRewindEffect
{
    [Header("ダメージの受け取り担当"), SerializeField] DamageHandler damageHandler;
    [Header("時間を表示するテキスト"), SerializeField] TextMeshPro durationText;
    [Header("その他")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] protected Animator anim;
    [SerializeField] SortingGroup sortingGroup;

    [Header("敵の大きさ")]
    [SerializeField] Vector2 size;
    protected EnemyDataSO.CopyData data;
    protected List<IEnemyModule> modules = new List<IEnemyModule>();
    public float ElapsedTime { get; private set; } = 0f;
    public bool IsTimeUp { get; private set; } = false;
    public event System.Action OnDie;

    // --- アタッチメントボム用のサイズ取得 ---
    public Vector2 Size => size;

    // --- ボスの行動パターンにて使用する位置情報 ---
    static readonly WaitForSeconds warpDuration = new WaitForSeconds(0.25f);
    Vector2 warpPos = Vector2.zero;

    // 敵がプレイヤーから影響を受けているかのフラグとセッター ---
    public bool IsAffectedByPlayer { get; private set; } = false;
    public void SetAffectedByPlayer(bool affected) => IsAffectedByPlayer = affected;
    
    // ---

    // --- カウント停止 ---
    public bool IsCountStop { get; private set; } = false;
    public void SetCountStop(bool stop) => IsCountStop = stop;

    // ---

    // --- 時間巻き戻し ---
    public void TimeRewind(float time) 
    {
        // 時間を巻き戻す(最大値を超えないように)
        if(ElapsedTime + time > data.duration) ElapsedTime = data.duration;
        else ElapsedTime += time;
        DurationText(ElapsedTime);
    }
    // ---

    public virtual void Initialize(EnemyDataSO.CopyData _data, int sortingOrder)
    {
        data = _data;
        sortingGroup.sortingOrder = sortingOrder;
        spriteRenderer.sprite = data.sprite;
        ElapsedTime = data.duration;
        DurationText(ElapsedTime);

        // 移動タイプに応じてモジュールを有効/無効化し、有効なものだけを更新対象にする
        var allModules = GetComponents<IEnemyModule>().ToList();
        foreach (IEnemyModule module in allModules)
        {
            bool isActive = data.moveType.HasFlag(module.Type);
            module.SetEnabled(isActive);
        }

        // 有効なモジュールだけをリストに追加する
        modules = allModules.Where(m => data.moveType.HasFlag(m.Type)).ToList();
        modules.ForEach(m => m.Initialize(data, Random.Range(data.moveSpeedMin, data.moveSpeedMax)));

        damageHandler.Initialize(data.durability);
        damageHandler.m_hitAnim += HitAnimation;
        damageHandler.m_dieAction += DieAction;

        anim.SetTrigger("Spawn");
    }

    /// <summary>
    /// 敵を管理するクラスでUpdateは一元管理する
    /// </summary>
    /// <param name="deltaTime">Time.deltaTime</param>
    public virtual void DeltaTimeUpdate(float deltaTime)
    {
        if (GameManager.Instance.IsGamePaused) return;

        // カウント停止中は時間を減らさない
        if(!IsCountStop)
        {
            ElapsedTime -= deltaTime;
            DurationText(ElapsedTime);
        }

        // プレイヤーから影響を受けていないときだけモジュールの更新を行う
        if (!IsAffectedByPlayer)
            modules.ForEach(m => m.mUpdate(deltaTime));

        if (!IsTimeUp && ElapsedTime <= 0)
        {
            TimeUp();
        }
    }

    /// <summary>
    /// 経過中の時間をテキストに反映する
    /// </summary>
    /// <param name="time"></param>
    void DurationText(float time)
    {
        durationText.text = Mathf.CeilToInt(time).ToString();
        durationText.color = GetColorByDuration(time);
    }

    /// <summary>
    /// 時間が0になればTimeUpのフラグを立てる
    /// </summary>
    async void TimeUp()
    {
        if (GameManager.Instance.State == GameState.Result)
        {
            Destroy(gameObject);
            return;
        }

        IsTimeUp = true;
        GameManager.Instance.ChangeState(GameState.Paused);
        await ResultManager.Instance.StartResult(this);

        Debug.Log("TimeUp");
    }

    /// <summary>
    /// 敵が破壊されたときの処理
    /// </summary>
    protected virtual void DieAction()
    {
        ScoreCalculator.I.AddScore(data.duration, Mathf.CeilToInt(ElapsedTime));
        if(data.enemyType == EnemyType.Boss)
        {
            CameraShake.I.Shake(0.15f, 3f, 1f);
            for(int i = 0; i < ExpManager.BossExpSpawnAmoount; i++)
                ExpManager.Instance.SpawnExp(transform.position);
            ResultManager.Instance.AddKillBoss();
        }
        else
        {
            CameraShake.I.Shake(0.1f, 2f, 1f);
            ExpManager.Instance.SpawnExp(transform.position);
            ResultManager.Instance.AddKillEnemy(data.moveType);
        }
        OnDie?.Invoke();
        Destroy(gameObject);
    }

    void HitAnimation() => anim.SetTrigger("Hit");

    // 爆発前の演出
    public void BeforeExplosionAnimation()
    {
        AudioManager.Instance.TimeUp();
        anim.SetBool("BeforeExplosion", true);
    }

    #region Warp
    public void RandomPositionWarp(Vector2 warpPos)
    {
        this.warpPos = warpPos;
        anim.SetTrigger("BeforeWarp");
        StartCoroutine(WarpCoroutine());
    }

    IEnumerator WarpCoroutine()
    {
        yield return warpDuration;
        transform.position = warpPos;
    }
    #endregion

    // durationに応じた色を返す
    // 割合で決める
    static Color GetColorByDuration(float duration)
    {
        float t = Mathf.Clamp01(duration / 10f);
        if (t >= 0.5f)
            return Color.Lerp(Color.yellow, Color.green, (t - 0.5f) * 2f);

        return Color.Lerp(Color.red, Color.yellow, t * 2f);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, size);
    }
}