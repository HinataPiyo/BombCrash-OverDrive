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

        movement.Initialize(data);
        bombThrow.Initialize(data, ThrowAnimation);
    }

    public void ThrowAnimation() => anim.SetTrigger("Throw");
}