using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public enum GameState { None = -1, Playing, Paused, Result, SceneChange }
public class GameManager : SceneSingleton<GameManager>
{
    [SerializeField] PlayerDataSO player;
    [SerializeField] CursorController cursor;
    public GameState State { get; private set; }
    public event System.Action<GameState> OnGameStateChanged;
    public UpgradeRunCalculator RunCalculator { get; private set; }
    public bool IsGamePaused => State != GameState.Playing;

    public void ChangeState(GameState newState)
    {
        State = newState;
        UpdateCursorVisibility();
        OnGameStateChanged?.Invoke(newState);
    }

    // --- 入力関連 ---
    public bool IsTouchInput => pendingTouchInput;
    public event System.Action<bool> OnTouchInputChanged;
    InputAction deviceInput;
    bool touchInput;
    bool pendingTouchInput;
    bool cursorTouchInput;
    // ---

    // --- セーブ関連 ---
    bool canSaveDataLoad = true;
    public bool SaveDataLoadBlock() { canSaveDataLoad = false; OnSaveDataLoadBlocked?.Invoke(); return false; }
    public event System.Action OnSaveDataLoadBlocked;
    public List<PlayerSaveData.AudioSettings> audioSettings = new List<PlayerSaveData.AudioSettings>()
    {
        AudioSettingUIController.AudioInitialSettings[0],
        AudioSettingUIController.AudioInitialSettings[1],
        AudioSettingUIController.AudioInitialSettings[2]
    };

    // ---

    protected override void OnSingletonAwake()
    {
        if(RunCalculator == null)
        {
            RunCalculator = player.InitializeUpgrader();
        }
        
        AudioSettingUIController.OnSaveAudio += OnSaveAudio;

        // --- 入力初期化 ---
        touchInput = pendingTouchInput = cursorTouchInput = Application.isMobilePlatform;
        if (touchInput)
            cursor.SetVisibility(false);

        deviceInput = new InputAction(type: InputActionType.PassThrough);
        deviceInput.AddBinding("<Touchscreen>/touch*/press");
        deviceInput.AddBinding("<Keyboard>/anyKey");
        deviceInput.AddBinding("<Mouse>/*");
        deviceInput.AddBinding("<Gamepad>/*");
        deviceInput.performed += OnDeviceInput;
        deviceInput.Enable();
        // ---
    }

    protected override void OnSingletonDestroy()
    {
        AudioSettingUIController.OnSaveAudio -= OnSaveAudio;
        deviceInput.performed -= OnDeviceInput;
        deviceInput.Dispose();
    }

    void Update()
    {
        // --- 入力更新 ---
        bool inputChanged = touchInput != pendingTouchInput;
        if (!inputChanged && cursorTouchInput == pendingTouchInput) return;

        touchInput = pendingTouchInput;
        UpdateCursorVisibility();
        if (inputChanged)
            OnTouchInputChanged?.Invoke(touchInput);

        // ---
    }

    /// <summary>
    /// 更新時にカーソルの表示を切り替える
    /// </summary>
    void UpdateCursorVisibility()
    {
        bool isVisible = !(State == GameState.Playing || State == GameState.Result || State == GameState.SceneChange);
        cursor.SetVisibility(isVisible && !pendingTouchInput);
        cursorTouchInput = pendingTouchInput;
    }

    /// <summary>
    /// デバイス入力を処理する（タッチかどうか判定）
    /// </summary>
    /// <param name="context">入力情報</param>
    void OnDeviceInput(InputAction.CallbackContext context)
    {
        InputDevice device = context.control.device;
        foreach (var usage in device.usages)
        {
            if (usage == "OnScreen")
                return;
        }

        if (device is Touchscreen)
        {
            if (context.ReadValueAsButton())
                pendingTouchInput = true;
        }
        else if (device is Keyboard)
        {
            if (context.ReadValueAsButton())
                pendingTouchInput = false;
        }
        else if (device is Mouse mouse)
        {
            if (InputSystem.IsFirstLayoutBasedOnSecond(device.layout, "VirtualMouse"))
                return;

            if (context.control == mouse.delta)
            {
                if (context.ReadValue<Vector2>().sqrMagnitude > 0f)
                    pendingTouchInput = false;
            }
            else if (context.control is ButtonControl && context.ReadValueAsButton())
            {
                pendingTouchInput = false;
            }
        }
        else if (device is Gamepad)
        {
            if (context.control is ButtonControl && context.ReadValueAsButton())
                pendingTouchInput = false;
            else if (context.control is StickControl && context.ReadValue<Vector2>().sqrMagnitude >= 0.25f)
                pendingTouchInput = false;
        }
    }

    /// <summary>
    /// セーブデータが無い、または未保存の変更がある場合は読み込めない（現在のデータを上書きしてしまうため）
    /// </summary>
    public bool CanLoadPlayerData => SaveManager.Exists() && canSaveDataLoad;

    /// <summary>
    /// プレイヤーデータを保存する
    /// </summary>
    public void PlayerDataSave()
    {
        int scrap = ScrapResource.Get();

        PlayerSaveData data = new PlayerSaveData(scrap, RunCalculator.Bomb, AudioSettingUIController.AudioInitialSettings);
        SaveManager.Save(data);
        canSaveDataLoad = false;        // 最新の状態なので読み込み不要のため
    }

    /// <summary>
    /// プレイヤーデータを読み込む（存在する場合）
    /// </summary>
    public void PlayerDataLoad()
    {
        if (!CanLoadPlayerData) return;

        PlayerSaveData data = SaveManager.Load();
        ScrapResource.Set(data.scrap);
        RunCalculator.SetUpgradeBomb(data.upgradeBomb);
        canSaveDataLoad = false;        // 読み込んだら次に読み込む必要がないため
    }

    /// <summary>
    /// オーディオ設定を保存する（音量変更時に呼ばれる）
    /// </summary>
    /// <param name="type">音量の種類</param>
    /// <param name="volume">音量</param>
    void OnSaveAudio(AudioSettingUIController.AudioVolumeType type, float volume)
    {
        foreach(var s in audioSettings)
        {
            if(s.type == type) s.volume = volume;
        }

        SaveDataLoadBlock();       // セーブデータ読み込みブロック
    }
}