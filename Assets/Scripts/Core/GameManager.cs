using System.Collections.Generic;
using UnityEngine;

public enum GameState { None = -1, Playing, Paused, Result, SceneChange }
public class GameManager : SceneSingleton<GameManager>
{
    [SerializeField] PlayerDataSO player;
    [SerializeField] CursorController cursor;
    public GameState State { get; private set; }
    public UpgradeRunCalculator RunCalculator { get; private set; }

    bool canSaveDataLoad = true;
    public bool SaveDataLoadBlock() { canSaveDataLoad = false; OnSaveDataLoadBlocked?.Invoke(); return false; }
    public event System.Action OnSaveDataLoadBlocked;

    public bool IsGamePaused => State != GameState.Playing;

    public List<PlayerSaveData.AudioSettings> audioSettings = new List<PlayerSaveData.AudioSettings>()
    {
        AudioSettingUIController.AudioInitialSettings[0],
        AudioSettingUIController.AudioInitialSettings[1],
        AudioSettingUIController.AudioInitialSettings[2]
    };

    

    protected override void OnSingletonAwake()
    {
        if(RunCalculator == null)
        {
            RunCalculator = player.InitializeUpgrader();
        }
        
        AudioSettingUIController.OnSaveAudio += OnSaveAudio;
    }

    protected override void OnSingletonDestroy()
    {
        AudioSettingUIController.OnSaveAudio -= OnSaveAudio;
    }

    public void ChangeState(GameState newState)
    {
        State = newState;
        bool isVisible = !(State == GameState.Playing || State == GameState.Result || State == GameState.SceneChange);
        cursor.SetVisibility(isVisible);
    }

    // セーブデータが無い、または未保存の変更がある場合は読み込めない（現在のデータを上書きしてしまうため）
    public bool CanLoadPlayerData => SaveManager.Exists() && canSaveDataLoad;

    public void PlayerDataSave()
    {
        int scrap = ScrapResource.Get();

        PlayerSaveData data = new PlayerSaveData(scrap, RunCalculator.Bomb, AudioSettingUIController.AudioInitialSettings);
        SaveManager.Save(data);
        canSaveDataLoad = false;        // 最新の状態なので読み込み不要のため
    }

    public void PlayerDataLoad()
    {
        if (!CanLoadPlayerData) return;

        PlayerSaveData data = SaveManager.Load();
        ScrapResource.Set(data.scrap);
        RunCalculator.SetUpgradeBomb(data.upgradeBomb);
        canSaveDataLoad = false;        // 読み込んだら次に読み込む必要がないため
    }

    void OnSaveAudio(AudioSettingUIController.AudioVolumeType type, float volume)
    {
        foreach(var s in audioSettings)
        {
            if(s.type == type) s.volume = volume;
        }

        SaveDataLoadBlock();       // セーブデータ読み込みブロック
    }
}