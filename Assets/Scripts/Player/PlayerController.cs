using UnityEngine;

/// <summary>
/// PlayerのRootクラス
/// 他のPlayerクラスをここで制御する
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(BombThrow))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerDataSO data;

    PlayerMovement movement;
    BombThrow bombThrow;

    Animator anim;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        bombThrow = GetComponent<BombThrow>();
        anim = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        bombThrow.Initialize(data.bombPrefab, data.explosionPrefab, data.aimVerticalSpeed, ThrowAnimation);
        AudioManager.I.PlayBGM("Battle");
    }

    public void ThrowAnimation() => anim.SetTrigger("Throw");
}