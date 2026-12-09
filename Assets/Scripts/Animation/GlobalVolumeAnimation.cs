using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GlobalVolumeAnimation : MonoBehaviour
{
    [SerializeField] Volume volume;

    [SerializeField] EnemySpawnController spawnCtrl;

    [Header("敵にダメージを与えたときのエフェクト")]
    [SerializeField] float damageResetTime = 0.2f;
    [SerializeField] float damageEffectIntensity = 0.3f;
    WaitForSeconds damageResetWait;
    Coroutine cor_DamageEffect;



    VolumeProfile profile;

    ChromaticAberration ca;

    void Start()
    {
        profile = volume.profile;

        damageResetWait = new WaitForSeconds(damageResetTime);

        spawnCtrl.OnDie += OnDamage;
    }

    void OnDamage()
    {
        if(cor_DamageEffect != null) return;
        profile.TryGet(out ca);
        if(ca != null) ca.intensity.value = damageEffectIntensity;
        cor_DamageEffect = StartCoroutine(DamageResetEffect());
    }

    IEnumerator DamageResetEffect()
    {
        yield return damageResetWait;

        // 滑らかに減少
        float t = 0;
        while(t < 1)
        {
            if(ca != null) ca.intensity.value = Mathf.Lerp(damageEffectIntensity, 0, t);
            t += Time.deltaTime / damageResetTime;
            yield return null;
        }

        if(ca != null) ca.intensity.value = 0;
        cor_DamageEffect = null;
    }
}