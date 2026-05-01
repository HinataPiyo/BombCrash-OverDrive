using TMPro;
using UnityEngine;

[RequireComponent(typeof(DamageHandler))]
public class EnemyController : MonoBehaviour
{
    [Header("ダメージの受け取り担当"), SerializeField] DamageHandler damageHandler;
    [Header("時間を表示するテキスト"), SerializeField] TextMeshPro durationText;
    [Header("その他")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Animator anim;
    
    EnemyDataSO data;
    float elapsed = 0f;
    public bool IsTimeUp { get; private set; } = false;


    public void Initialize(EnemyDataSO _data)
    {
        data = _data;
        spriteRenderer.sprite = data.sprite;
        elapsed = data.duration;
        DurationText(elapsed);

        damageHandler.Initialize(data.durability, HitAnimation);
    }

    /// <summary>
    /// 敵を管理するクラスでUpdateは一元管理する
    /// </summary>
    /// <param name="deltaTime">Time.deltaTime</param>
    public void DeltaTimeUpdate(float deltaTime)
    {
        elapsed -= deltaTime;
        DurationText(elapsed);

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

    void HitAnimation() => anim.SetTrigger("Hit");

}