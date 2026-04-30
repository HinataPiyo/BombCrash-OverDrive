using UnityEngine;

/// <summary>
/// PlayerのRootクラス
/// 他のPlayerクラスをここで制御する
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerDataSO data;

    PlayerMovement movement;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();

        // 追加でmoduleを作成する場合ここに追加する
        IPlayerModule[] modules = new IPlayerModule[] { movement };
        foreach(IPlayerModule module in modules)
        {
            module.Initialize(data);
        }
    }
}