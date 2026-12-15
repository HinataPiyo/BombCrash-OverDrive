using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ここではモバイル入力の表示を管理する
/// モバイル入力かつプレイ中のみ表示する
/// </summary>
[RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
public class PhonInputCanvas : MonoBehaviour
{
    Canvas inputCanvas;
    GraphicRaycaster raycaster;
    GameManager gameManager;

    void Awake()
    {
        inputCanvas = GetComponent<Canvas>();
        raycaster = GetComponent<GraphicRaycaster>();
        SetVisible(false);
    }

    void OnEnable()
    {
        SubscribeToInputChanges();
    }

    void Start()
    {
        if (gameManager != null) return;

        SubscribeToInputChanges();
        if (gameManager == null)
        {
            Debug.LogError("GameManager is required to detect input devices.", this);
            enabled = false;
        }
    }

    void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnTouchInputChanged -= OnTouchInputChanged;
            gameManager.OnGameStateChanged -= OnGameStateChanged;
        }
        gameManager = null;
    }

    /// <summary>
    /// 入力変更を購読して表示を更新
    /// </summary>
    void SubscribeToInputChanges()
    {
        gameManager = GameManager.Instance;
        if (gameManager == null) return;

        gameManager.OnTouchInputChanged += OnTouchInputChanged;
        gameManager.OnGameStateChanged += OnGameStateChanged;
        UpdateVisibility();
    }

    /// <summary>
    /// タッチ入力かどうかで表示を更新
    /// </summary>
    /// <param name="isTouchInput">タッチ入力か</param>
    void OnTouchInputChanged(bool isTouchInput)
    {
        UpdateVisibility();
    }

    /// <summary>
    /// ゲーム状態が変わったときに呼ばれる
    /// </summary>
    /// <param name="state">新しいゲーム状態</param>
    void OnGameStateChanged(GameState state)
    {
        UpdateVisibility();
    }

    /// <summary>
    /// モバイル入力かつプレイ中なら表示する
    /// </summary>
    void UpdateVisibility()
    {
        SetVisible(gameManager.IsTouchInput && gameManager.State == GameState.Playing);
    }

    /// <summary>
    /// 表示を切り替える
    /// </summary>
    void SetVisible(bool value)
    {
        inputCanvas.enabled = value;
        raycaster.enabled = value;
    }
}