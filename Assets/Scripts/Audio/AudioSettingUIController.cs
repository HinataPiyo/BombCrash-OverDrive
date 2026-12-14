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

    static readonly float DefaultVolume = 0.2f;
    public static event System.Action<AudioVolumeType, float> OnSaveAudio;

    void Start()
    {
        foreach(var s in settings)
        {
            s.slider.value = PlayerPrefs.GetFloat(s.type.ToString(), DefaultVolume);
            mixer.SetFloat(s.type.ToString(), Mathf.Log10(s.slider.value) * 20);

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
        mixer.SetFloat(type.ToString(), Mathf.Log10(s.slider.value) * 20);
        PlayerPrefs.SetFloat(type.ToString(), s.slider.value);
        OnSaveAudio?.Invoke(type, s.slider.value);
    }


}