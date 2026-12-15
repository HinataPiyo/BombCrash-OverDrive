using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using AOT;
#endif

[Serializable]
public class PlayerSaveData
{
    public int scrap;
    public UpgradeBombCalculator upgradeBomb = new UpgradeBombCalculator();
    public BombUpgradeLevels bombUpgradeLevels;
    public CharacteristicProgress bombCharacteristics;
    public List<AudioSettings> audioSettings = new List<AudioSettings>();

    [Serializable]
    public class CharacteristicProgress
    {
        public List<CharacteristicState> states = new List<CharacteristicState>();
    }

    [Serializable]
    public class CharacteristicState
    {
        public BombCharacteristic type;
        public State state;
    }

    [Serializable]
    public class BombUpgradeLevels
    {
        public int strength;
        public int throwPower;
        public int throwDuration;
        public int explosionRadius;
    }

    [Serializable]
    public class AudioSettings
    {
        public AudioSettingUIController.AudioVolumeType type;
        public float volume;
    }

    public PlayerSaveData(
        int scrap,
        UpgradeBombCalculator upgradeBomb,
        List<AudioSettings> audioSettings
    )
    {
        this.scrap = scrap;
        this.upgradeBomb = upgradeBomb;
        bombUpgradeLevels = new BombUpgradeLevels
        {
            strength = upgradeBomb.StrengthLevel.Value,
            throwPower = upgradeBomb.ThrowPowerLevel.Value,
            throwDuration = upgradeBomb.ThrowDurationLevel.Value,
            explosionRadius = upgradeBomb.ExplosionRadiusLevel.Value
        };
        this.audioSettings = audioSettings;
    }

    /// <summary>
    /// 爆弾の強化を復元する
    /// </summary>
    ///
    public UpgradeBombCalculator RestoreBombUpgrades()
    {
        var bomb = new UpgradeBombCalculator();
        if (bombUpgradeLevels == null)
        {
            Debug.LogWarning("セーブデータに爆弾の強化レベルがないため、初期レベルで読み込みます。");
            return bomb;
        }

        if (bombUpgradeLevels.strength < 0 || bombUpgradeLevels.strength > bomb.StrengthLevel.Max ||
            bombUpgradeLevels.throwPower < 0 || bombUpgradeLevels.throwPower > bomb.ThrowPowerLevel.Max ||
            bombUpgradeLevels.throwDuration < 0 || bombUpgradeLevels.throwDuration > bomb.ThrowDurationLevel.Max ||
            bombUpgradeLevels.explosionRadius < 0 || bombUpgradeLevels.explosionRadius > bomb.ExplosionRadiusLevel.Max)
        {
            Debug.LogError("セーブデータの爆弾の強化レベルが不正です。ロードを中止しました。");
            return null;
        }

        bomb.SetLevel(UpgradeBombCalculator.UpgradeType.Strength, bombUpgradeLevels.strength);
        bomb.SetLevel(UpgradeBombCalculator.UpgradeType.ThrowPower, bombUpgradeLevels.throwPower);
        bomb.SetLevel(UpgradeBombCalculator.UpgradeType.ThrowDuration, bombUpgradeLevels.throwDuration);
        bomb.SetLevel(UpgradeBombCalculator.UpgradeType.ExplosionRadius, bombUpgradeLevels.explosionRadius);
        return bomb;
    }
}

public static class SaveManager
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "playerdata.json");

    public static bool IsSaving { get; private set; }
    public static event Action OnSaveStateChanged;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SyncPlayerSave(Action<int> callback);

    [MonoPInvokeCallback(typeof(Action<int>))]
    private static void OnSyncComplete(int error)
    {
        FinishSave(error == 0);
    }
#endif

    // セーブ
    public static void Save(PlayerSaveData data)
    {
        if (IsSaving)
        {
            Debug.LogWarning("セーブ処理が完了するまでお待ちください。");
            return;
        }

        string json = JsonUtility.ToJson(data, true);

        try
        {
            File.WriteAllText(SavePath, json);
        }
        catch (IOException ex)
        {
            Debug.LogError($"セーブに失敗しました: {ex.Message}");
            return;
        }
        catch (UnauthorizedAccessException ex)
        {
            Debug.LogError($"セーブに失敗しました: {ex.Message}");
            return;
        }

        IsSaving = true;
        OnSaveStateChanged?.Invoke();
#if UNITY_WEBGL && !UNITY_EDITOR
        SyncPlayerSave(OnSyncComplete);
#else
        FinishSave(true);
#endif
    }

    private static void FinishSave(bool success)
    {
        IsSaving = false;
        if (success) Debug.Log($"セーブ完了: {SavePath}");
        else Debug.LogError("セーブデータをブラウザーのストレージに保存できませんでした。");
        OnSaveStateChanged?.Invoke();
    }

    // ロード
    public static PlayerSaveData Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("セーブデータが存在しません。");
            return new PlayerSaveData(
                0,
                new UpgradeBombCalculator(),
                new List<PlayerSaveData.AudioSettings>()
            );
        }

        string json = File.ReadAllText(SavePath);

        PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

        return data;
    }

    // セーブデータがあるか
    public static bool Exists() => File.Exists(SavePath);

    // 初回

    // セーブデータ削除
    public static void Delete()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }
    }
}