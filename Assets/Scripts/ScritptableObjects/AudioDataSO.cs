using UnityEngine;

[CreateAssetMenu(fileName = "AudioDataSO", menuName = "Config/AudioDataSO")]
public class AudioDataSO : ScriptableObject
{
    [SerializeField] ClipData[] seClipDatas;
    [SerializeField] ClipData[] bgmClipDatas;
    public AudioClip GetSeClip(string tag)
    {
        foreach(ClipData data in seClipDatas)
        {
            if(data.tag == tag) return data.clip;
        }
        Debug.LogError($"AudioDataSO: Clip with tag '{tag}' not found.");
        return null;
    }

    public AudioClip GetBgmClip(string tag)
    {
        foreach(ClipData data in bgmClipDatas)
        {
            if(data.tag == tag) return data.clip;
        }
        Debug.LogError($"AudioDataSO: Clip with tag '{tag}' not found.");
        return null;
    }

    [System.Serializable]
    public class ClipData
    {
        public string tag;
        public AudioClip clip;
    }
}