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


    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        bombThrow = GetComponent<BombThrow>();

        // 追加でmoduleを作成する場合ここに追加する
        IPlayerModule[] modules = new IPlayerModule[] { movement, bombThrow };
        foreach(IPlayerModule module in modules)
        {
            module.Initialize(data);
        }
    }
}