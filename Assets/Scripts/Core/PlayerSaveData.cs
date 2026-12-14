using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

[Serializable]
public class PlayerSaveData
{
    public int scrap;
    public BombCharacteristicSO bombCharacteristic;
    public UpgradeBombCalculator upgradeBomb = new UpgradeBombCalculator();
    public List<AudioSettings> audioSettings = new List<AudioSettings>();

    [Serializable]
    public class BombUpgrade
    {
        public UpgradeBombCalculator.UpgradeType type;
        public int level;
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
        this.audioSettings = audioSettings;
    }
}

public static class SaveManager
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "playerdata.json");

    // セーブ
    public static void Save(PlayerSaveData data)
    {
        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(SavePath, json);

        Debug.Log($"セーブ完了: {SavePath}");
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