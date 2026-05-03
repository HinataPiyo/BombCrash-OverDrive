using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }
    [SerializeField] AudioSource seAudioSource;
    [SerializeField] AudioSource bgmAudioSource;

    [SerializeField] AudioDataSO audioData;

    void Awake()
    {
        if(I == null) I = this;
    }

    public void PlaySE(string tag)
    {
        AudioClip clip = audioData.GetSeClip(tag);
        if(clip == null) return;

        seAudioSource.PlayOneShot(clip);
    }

    public void PlayBGM(string tag)
    {
        AudioClip clip = audioData.GetBgmClip(tag);
        if(clip == null) return;

        bgmAudioSource.clip = clip;
        bgmAudioSource.Play();
    }
}