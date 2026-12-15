using System.Collections;
using UnityEngine;

public class AudioManager : SceneSingleton<AudioManager>
{
    [SerializeField] AudioSource seAudioSource;
    [SerializeField] AudioSource bgmAudioSource;
    [SerializeField] AudioSource countUpAudioSource;

    [SerializeField] AudioDataSO homeAudioData;
    [SerializeField] AudioDataSO battleAudioData;
    int currentHomeBgm;
    static readonly int homeBgmCount = 3; 
    const float bgmFadeDuration = 0.5f;
    float bgmVolume;
    Coroutine bgmFade;
    enum BgmKind { Other, Battle, BossSpawn }
    BgmKind playingBgm;
    BgmKind requestedBgm;
    int? battleBgmPosition;

    protected override void OnSingletonAwake()
    {
        bgmVolume = bgmAudioSource.volume;
    }

    void Start()
    {
        if(bgmAudioSource.outputAudioMixerGroup == null)
        {
            Debug.LogError("BGM audio source has no output audio mixer group.", this);
            return;
        }

        AudioSettingUIController.InitializeMixer(bgmAudioSource.outputAudioMixerGroup.audioMixer);
    }

    public void PlaySE(SceneChangeManager.SceneName name, string tag)
    {
        AudioDataSO audioData = name == SceneChangeManager.SceneName.Home ? homeAudioData : battleAudioData;
        AudioClip clip = audioData.GetSeClip(tag);
        if(clip == null) return;

        seAudioSource.PlayOneShot(clip);
    }

    public void PlayBGM(SceneChangeManager.SceneName name, string tag)
    {
        AudioDataSO audioData = name == SceneChangeManager.SceneName.Home ? homeAudioData : battleAudioData;
        AudioClip clip = audioData.GetBgmClip(tag);
        if(clip == null) return;

        BgmKind nextBgm = BgmKind.Other;
        if(name == SceneChangeManager.SceneName.Game)
        {
            if(tag == "Battle") nextBgm = BgmKind.Battle;
            else if(tag == "BossSpawn") nextBgm = BgmKind.BossSpawn;
        }

        bool resumeBattle = nextBgm == BgmKind.Battle
            && (requestedBgm == BgmKind.BossSpawn || playingBgm == BgmKind.BossSpawn);
        if(nextBgm != BgmKind.BossSpawn && !resumeBattle)
            battleBgmPosition = null;
        requestedBgm = nextBgm;

        if(bgmFade != null) StopCoroutine(bgmFade);
        bgmFade = StartCoroutine(ChangeBgm(clip, nextBgm, resumeBattle));
    }

    /// <summary>
    /// BGMを切り替える処理
    /// </summary>
    IEnumerator ChangeBgm(AudioClip clip, BgmKind nextBgm, bool resumeBattle)
    {
        if(resumeBattle && playingBgm == BgmKind.Battle && bgmAudioSource.isPlaying)
        {
            yield return FadeBgmVolume(bgmAudioSource.volume, bgmVolume);
            bgmFade = null;
            yield break;
        }

        if(bgmAudioSource.isPlaying)
            yield return FadeBgmVolume(bgmAudioSource.volume, 0f);

        // ボス用の処理
        if(nextBgm == BgmKind.BossSpawn && playingBgm == BgmKind.Battle && bgmAudioSource.isPlaying)
            battleBgmPosition = bgmAudioSource.timeSamples;

        bgmAudioSource.Stop();
        bgmAudioSource.clip = clip;
        // 次のBGMに切り替え
        if(resumeBattle && battleBgmPosition.HasValue) bgmAudioSource.timeSamples = battleBgmPosition.Value;

        // 戻す場合はここで時間をセット
        if(nextBgm == BgmKind.Battle) battleBgmPosition = null;

        // 次のBGMに切り替え準備
        playingBgm = nextBgm;
        bgmAudioSource.volume = 0f;
        bgmAudioSource.Play();
        yield return FadeBgmVolume(0f, bgmVolume);
        bgmFade = null;
    }

    /// <summary>
    /// BGMの音量をフェードする
    /// </summary>
    IEnumerator FadeBgmVolume(float start, float end)
    {
        float elapsed = 0f;
        while(elapsed < bgmFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            bgmAudioSource.volume = Mathf.Lerp(start, end, elapsed / bgmFadeDuration);
            yield return null;
        }

        bgmAudioSource.volume = end;
    }

    public void HomeBgm()
    {
        PlayBGM(SceneChangeManager.SceneName.Home, "Home_"+currentHomeBgm);
        currentHomeBgm++;
        if(currentHomeBgm >= homeBgmCount) currentHomeBgm = 0;
    }

    public void BattleBgm()
    {
        PlayBGM(SceneChangeManager.SceneName.Game, "Battle");
    }

    public void ResultBgm()
    {
        PlayBGM(SceneChangeManager.SceneName.Game, "Result");
    }

    public void BossSpawnBgm()
    {
        PlayBGM(SceneChangeManager.SceneName.Game, "BossSpawn");
    }

    public void StopBgm()
    {
        if(bgmFade != null)
        {
            StopCoroutine(bgmFade);
            bgmFade = null;
        }
        bgmAudioSource.Stop();
        bgmAudioSource.volume = bgmVolume;
        playingBgm = BgmKind.Other;
        requestedBgm = BgmKind.Other;
        battleBgmPosition = null;
    }

    public void StopSe()
    {
        seAudioSource.Stop();
        countUpAudioSource.Stop();
    }

    /// <summary>
    /// リザルト画面のカウントアップ音再生切替
    /// </summary>
    /// <param name="playing"></param>
    public void CountUpIsPlaying(bool playing)
    {
        if(playing) countUpAudioSource.Play();
        else countUpAudioSource.Stop();
    }

    /// <summary>
    /// リザルト画面でスクラップカウントアップ終了音再生
    /// </summary>
    public void ScrapCountUpEnd() 
    {
        PlaySE(SceneChangeManager.SceneName.Game, "スクラップ表示終了");
        CountUpIsPlaying(false);
    }

    /// <summary>
    /// リザルト画面で主人公が画面にぶつかった音再生
    /// </summary>
    public void PlayerFaceCollide()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "主人公が画面にぶつかる");
    }

    /// <summary>
    /// 敵のカウントが0になった音再生
    /// </summary>
    public void TimeUp()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "爆発寸前");
    }

    /// <summary>
    /// 敵カウント0TimeUp()終了時に再生
    /// </summary>
    public void BombBigExplosion()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "大爆発");
    }

    public void BossSpawn()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "ボス出現");
    }

    public void BossDie()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "ボス撃破");
    }

    /// <summary>
    /// プレイヤーが投擲した爆弾の爆発音再生
    /// </summary>
    public void BombExplosion()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "Explosion");
    }
    
    /// <summary>
    /// 通常のボタンクリック
    /// </summary>
    public void ButtonClick()
    {
        PlaySE(SceneChangeManager.SceneName.Home, "ButtonClick");
    }

    /// <summary>
    /// キャンセルボタンクリック
    /// </summary>
    public void CancelClick()
    {
        PlaySE(SceneChangeManager.SceneName.Home, "CancelClick");
    }

    /// <summary>
    /// 出撃ボタンをクリックした際の音
    /// </summary>
    public void GoToBattle()
    {
        PlaySE(SceneChangeManager.SceneName.Home, "GoToBattle");
    }

    /// <summary>
    /// 爆弾特性の研究に成功したときの音
    /// </summary>
    public void ReleaseButtonClick()
    {
        PlaySE(SceneChangeManager.SceneName.Home, "ReleaseButtonClick");
    }

    /// <summary>
    /// 爆弾のアップグレード音
    /// </summary>
    public void UpgradeButtonClick()
    {
        PlaySE(SceneChangeManager.SceneName.Home, "UpgradeButtonClick");
    }

    public void SkillReroll()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "SkillReroll");
    }

    public void OtomoSkillLevelUp()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "LevelUp");
    }

    public void SkillSelected()
    {
        PlaySE(SceneChangeManager.SceneName.Game, "SkillSelected");
    }

}