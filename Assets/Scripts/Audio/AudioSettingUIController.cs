using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingUIController : MonoBehaviour
{
    [System.Serializable]
    public class AudioSetting
    {
        public AudioVolumeType type;
        public Slider slider;
    }

    public enum AudioVolumeType { Master, BGM, SE }

    [SerializeField] AudioSetting[] settings;
    [SerializeField] AudioMixer mixer;

    public static event System.Action<AudioVolumeType, float> OnSaveAudio;

    public static List<PlayerSaveData.AudioSettings> AudioInitialSettings = new List<PlayerSaveData.AudioSettings>()
    {
        new PlayerSaveData.AudioSettings() { type = AudioVolumeType.Master, volume = 0.8f },
        new PlayerSaveData.AudioSettings() { type = AudioVolumeType.BGM, volume = 0.2f },
        new PlayerSaveData.AudioSettings() { type = AudioVolumeType.SE, volume = 0.2f }
    };

    public static void InitializeMixer(AudioMixer audioMixer)
    {
        foreach(var setting in AudioInitialSettings)
            SetMixerVolume(audioMixer, setting.type, GetSavedVolume(setting.type));
    }

    static float GetSavedVolume(AudioVolumeType type)
    {
        var init = AudioInitialSettings.Find(x => x.type == type);
        return Mathf.Clamp01(PlayerPrefs.GetFloat(type.ToString(), init.volume));
    }

    static void SetMixerVolume(AudioMixer audioMixer, AudioVolumeType type, float volume)
    {
        float decibels = volume <= 0f ? -80f : Mathf.Max(-80f, Mathf.Log10(volume) * 20f);
        if(!audioMixer.SetFloat(type.ToString(), decibels))
            Debug.LogError($"Audio mixer parameter '{type}' was not found.", audioMixer);
    }

    void Start()
    {
        foreach(var s in settings)
        {
            s.slider.value = GetSavedVolume(s.type);
            SetMixerVolume(mixer, s.type, s.slider.value);

            s.slider.onValueChanged.AddListener(v => UpdateVolume(s.type));
        }
    }

    /// <summary>
    /// 音量を更新
    /// </summary>
    /// <param name="type"></param>
    void UpdateVolume(AudioVolumeType type)
    {
        var s = System.Array.Find(settings, x => x.type == type);
        SetMixerVolume(mixer, type, s.slider.value);
        PlayerPrefs.SetFloat(type.ToString(), s.slider.value);
        OnSaveAudio?.Invoke(type, s.slider.value);
    }


}