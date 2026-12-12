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

    [Header("ボス出現時のエフェクト")]
    [SerializeField] float bossEffectTime = 1f;
    [SerializeField] float bossEffectIntensity_default = 1f;
    [SerializeField] float bossEffectIntensity_spawned = 5f;
    WaitForSeconds damageResetWait;
    Coroutine cor_DamageEffect;
    Coroutine cor_LensFlare;
    Coroutine cor_SplitToning;



    VolumeProfile profile;

    ChromaticAberration ca;
    ScreenSpaceLensFlare ssr;
    SplitToning splitToning;
    bool started;

    void OnEnable()
    {
        if (started) Subscribe();
    }

    void Start()
    {
        profile = volume.profile;
        profile.TryGet(out ca);
        profile.TryGet(out ssr);
        profile.TryGet(out splitToning);

        damageResetWait = new WaitForSeconds(damageResetTime);
        ssr.intensity.value = 0;

        started = true;
        Subscribe();
    }

    void Subscribe()
    {
        spawnCtrl.OnDie += OnDamage;
        spawnCtrl.OnBossSpawn += OnBossSpawn;
        spawnCtrl.OnBossDie += OnBossDie;
    }

    void OnDisable()
    {
        if (spawnCtrl == null) return;
        spawnCtrl.OnDie -= OnDamage;
        spawnCtrl.OnBossSpawn -= OnBossSpawn;
        spawnCtrl.OnBossDie -= OnBossDie;
    }

    void OnDamage()
    {
        if (cor_DamageEffect != null) return;
        if (ca != null) ca.intensity.value = damageEffectIntensity;
        cor_DamageEffect = StartCoroutine(DamageResetEffect(damageEffectIntensity));
    }

    IEnumerator DamageResetEffect(float target)
    {
        yield return damageResetWait;

        // 滑らかに減少
        float t = 0;
        while (t < 1)
        {
            if (ca != null) ca.intensity.value = Mathf.Lerp(target, 0, t);
            t += Time.deltaTime / damageResetTime;
            yield return null;
        }

        if (ca != null) ca.intensity.value = 0;
        cor_DamageEffect = null;
    }

    void OnBossSpawn()
    {
        if (cor_LensFlare == null) cor_LensFlare = StartCoroutine(LensFlareEffect(bossEffectIntensity_spawned, bossEffectTime));
    }

    void OnBossDie()
    {
        if(cor_DamageEffect != null)
        {
            StopCoroutine(cor_DamageEffect);
            cor_DamageEffect = null;
        }
        if(cor_LensFlare != null)
        {
            StopCoroutine(cor_LensFlare);
            cor_LensFlare = null;
        }
        if(cor_SplitToning != null)
        {
            StopCoroutine(cor_SplitToning);
            cor_SplitToning = null;
        }

        if(cor_DamageEffect == null) cor_DamageEffect = StartCoroutine(DamageResetEffect(1f));
        if (cor_LensFlare == null) cor_LensFlare = StartCoroutine(LensFlareEffect(bossEffectIntensity_default, bossEffectTime));
        if (cor_SplitToning == null) cor_SplitToning = StartCoroutine(SplitToningEffect(bossEffectTime));
    }

    IEnumerator LensFlareEffect(float target, float time)
    {
        float t = 0;
        while (t < 1)
        {
            if (ssr != null) ssr.intensity.value = Mathf.Lerp(ssr.intensity.value, target, t);
            t += Time.deltaTime / time;
            yield return null;
        }
        cor_LensFlare = null;
    }

    IEnumerator SplitToningEffect(float time)
    {
        float t = 0;
        while (t < 1)
        {
            if (splitToning != null) splitToning.balance.value = Mathf.Lerp(0, -100, t);
            t += Time.deltaTime / time;
            yield return null;
        }

        t = 0;
        while (t < 1)
        {
            if (splitToning != null) splitToning.balance.value = Mathf.Lerp(0, 100, t);
            t += Time.deltaTime / time;
            yield return null;
        }

        if (splitToning != null) splitToning.balance.value = 100;
        cor_SplitToning = null;
    }
}