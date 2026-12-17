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
    public BombCharacteristicProgress CharacteristicProgress { get; private set; }
    public IReadOnlyList<BombCharacteristicSO> BombCharacteristics => player.BombCharacteristics;
    public event System.Action OnPlayerDataLoaded;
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
    bool saveDataLoadedOrChanged;
    public void MarkPlayerDataChanged() { saveDataLoadedOrChanged = true; OnSaveAvailabilityChanged?.Invoke(); }
    public event System.Action OnSaveAvailabilityChanged;
    public List<PlayerSaveData.AudioSettings> audioSettings = new List<PlayerSaveData.AudioSettings>()
    {
        AudioSettingUIController.AudioInitialSettings[0],
        AudioSettingUIController.AudioInitialSettings[1],
        AudioSettingUIController.AudioInitialSettings[2]
    };

    // ---

    protected override void OnSingletonAwake()
    {
        CharacteristicProgress = new BombCharacteristicProgress(player.BombCharacteristics);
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

    void Start()
    {
        // RunCalculator.Bomb.DebugMaxOutEvent();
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
    /// セーブデータがあれば、現在の進行状況を上書きして読み込める
    /// </summary>
    public bool CanLoadPlayerData => !SaveManager.IsSaving && SaveManager.Exists();
    public bool CanSavePlayerData => !SaveManager.IsSaving && (!SaveManager.Exists() || saveDataLoadedOrChanged);

    /// <summary>
    /// プレイヤーデータを保存する
    /// </summary>
    public PlayerSaveData CreateSaveData()
    {
        PlayerSaveData data = new PlayerSaveData(ScrapResource.Get(), RunCalculator.Bomb, AudioSettingUIController.AudioInitialSettings);
        data.bombCharacteristics = CharacteristicProgress.Capture();
        return data;
    }

    /// <summary>
    /// プレイヤーデータを保存する（現在の状態をセーブ）
    /// </summary>
    public void PlayerDataSave()
    {
        SaveManager.Save(CreateSaveData());
        MarkPlayerDataChanged();
    }

    /// <summary>
    /// プレイヤーデータを読み込む（存在する場合）
    /// </summary>
    public bool PlayerDataLoad()
    {
        if (!CanLoadPlayerData) return false;

        return ApplyPlayerData(SaveManager.Load());
    }

    /// <summary>
    /// 引継ぎコードから復元したデータを適用し、保存する
    /// </summary>
    public bool ImportPlayerData(PlayerSaveData data)
    {
        if (SaveManager.IsSaving || data == null) return false;
        if (!ApplyPlayerData(data)) return false;
        PlayerDataSave();
        return true;
    }

    /// <summary>
    /// 引継ぎデータを適用する（保存も行う）
    /// </summary>
    /// <param name="data">適用するデータ</param>
    /// <returns>成功したか</returns>
    bool ApplyPlayerData(PlayerSaveData data)
    {
        UpgradeBombCalculator bomb = data.RestoreBombUpgrades();
        if (bomb == null) return false;
        if (data.bombCharacteristics != null)
        {
            if (!CharacteristicProgress.TryRestore(data.bombCharacteristics, out string error))
            {
                Debug.LogError($"セーブデータをロードできません: {error}");
                return false;
            }
        }
        else
        {
            Debug.LogWarning("セーブデータに爆弾特性の状態がないため、現在の状態を維持します。");
        }

        bomb.SetBombCharacteristic(CharacteristicProgress.Equipped);
        RunCalculator.SetUpgradeBomb(bomb);
        ScrapResource.Set(data.scrap);
        MarkPlayerDataChanged();
        OnPlayerDataLoaded?.Invoke();
        return true;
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

        MarkPlayerDataChanged();
    }
}