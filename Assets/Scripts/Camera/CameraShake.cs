using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake I { get; private set; }
    CinemachineBasicMultiChannelPerlin perlin;

    void Awake()
    {
        if (I == null) I = this;
        perlin = GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    /// <summary>
    /// カメラを揺らす
    /// </summary>
    /// <param name="duration">揺らす時間</param>
    /// <param name="amplitude">揺れの大きさ</param>
    /// <param name="frequency">揺れの速さ</param>
    public void Shake(float duration, float amplitude, float frequency = 1f)
    {
        StartCoroutine(Apply(duration, amplitude, frequency));
    }

    IEnumerator Apply(float duration, float amplitude, float frequency)
    {
        perlin.AmplitudeGain = amplitude;
        perlin.FrequencyGain = frequency;
        yield return new WaitForSeconds(duration);
        perlin.AmplitudeGain = 0f;
        perlin.FrequencyGain = 0f;
    }

    public void ShakeResult() => Shake(0.2f, 1f);
}