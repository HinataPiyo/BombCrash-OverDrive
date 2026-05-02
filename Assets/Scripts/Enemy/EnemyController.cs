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
    
    EnemyDataSO data;
    List<IEnemyModule> modules = new List<IEnemyModule>();
    float elapsed = 0f;
    public bool IsTimeUp { get; private set; } = false;

    public void Initialize(EnemyDataSO _data, int sortingOrder)
    {
        data = _data;
        sortingGroup.sortingOrder = sortingOrder;
        spriteRenderer.sprite = data.sprite;
        elapsed = data.duration;
        DurationText(elapsed);

        // 敵の種類に応じたモジュールを取得して初期化する
        modules = GetComponents<IEnemyModule>().Where(m => m.Type == _data.type).ToList();
        modules.ForEach(m => m.Initialize(data));

        damageHandler.Initialize(data.durability, HitAnimation, DieAction);
    }

    /// <summary>
    /// 敵を管理するクラスでUpdateは一元管理する
    /// </summary>
    /// <param name="deltaTime">Time.deltaTime</param>
    public void DeltaTimeUpdate(float deltaTime)
    {
        elapsed -= deltaTime;
        DurationText(elapsed);
        modules.ForEach(m => m.mUpdate(deltaTime));

        if(elapsed <= 0)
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
        Destroy(gameObject);
    }

    void HitAnimation() => anim.SetTrigger("Hit");

}