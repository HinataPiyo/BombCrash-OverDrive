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

    public UpgradeRunCalculator Upgrader { get; private set; }


    void Awake()
    {
        Upgrader = data.InitializeUpgrader();

        movement = GetComponent<PlayerMovement>();
        bombThrow = GetComponent<BombThrow>();
        anim = GetComponentInChildren<Animator>();

        movement.Initialize(Upgrader);
        bombThrow.Initialize(Upgrader, data.bombPrefab, data.explosionPrefab, data.aimVerticalSpeed, ThrowAnimation);
    }

    void Start()
    {
        ExpManager.I.Initialize(Upgrader);
        AudioManager.I.PlayBGM("Battle");
    }

    public void ThrowAnimation() => anim.SetTrigger("Throw");
}