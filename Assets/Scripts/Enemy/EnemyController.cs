using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(DamageHandler))]
public class EnemyController : MonoBehaviour
{
    [Header("ダメージの受け取り担当"), SerializeField] DamageHandler damageHandler;
    [Header("時間を表示するテキスト"), SerializeField] TextMeshPro durationText;
    [Header("その他")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Animator anim;
    [SerializeField] SortingGroup sortingGroup;
    
    EnemyDataSO.CopyData data;
    List<IEnemyModule> modules = new List<IEnemyModule>();
    public float ElapsedTime { get; private set; } = 0f;
    public bool IsTimeUp { get; private set; } = false;

    public void Initialize(EnemyDataSO.CopyData _data, int sortingOrder)
    {
        data = _data;
        sortingGroup.sortingOrder = sortingOrder;
        spriteRenderer.sprite = data.sprite;
        ElapsedTime = data.duration;
        DurationText(ElapsedTime);

        // 敵の種類に応じたモジュールを取得して初期化する
        // EnemyTypeが例えばEnemyType.UpDown | EnemyType.Bounceのように複数指定されている場合もあることにも対応
        modules = GetComponents<IEnemyModule>().Where(m => _data.type.HasFlag(m.Type)).ToList();
        modules.ForEach(m => m.Initialize(data, Random.Range(data.moveSpeedMin, data.moveSpeedMax)));

        damageHandler.Initialize(data.durability, HitAnimation, DieAction);
    }

    /// <summary>
    /// 敵を管理するクラスでUpdateは一元管理する
    /// </summary>
    /// <param name="deltaTime">Time.deltaTime</param>
    public void DeltaTimeUpdate(float deltaTime)
    {
        ElapsedTime -= deltaTime;
        DurationText(ElapsedTime);
        modules.ForEach(m => m.mUpdate(deltaTime));

        if(ElapsedTime <= 0)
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
    }

    /// <summary>
    /// 時間が0になればTimeUpのフラグを立てる
    /// </summary>
    void TimeUp()
    {
        IsTimeUp = true;
        Debug.Log("TimeUp");
    }

    /// <summary>
    /// 敵が破壊されたときの処理
    /// </summary>
    void DieAction()
    {
        ExpManager.I.SpawnExp(transform.position, data.expType);
        ScoreCalculator.I.AddScore(transform.position, data.duration, Mathf.CeilToInt(ElapsedTime));
        Destroy(gameObject);
    }

    void HitAnimation() => anim.SetTrigger("Hit");
}