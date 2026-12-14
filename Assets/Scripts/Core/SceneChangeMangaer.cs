using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneChangeManager : SceneSingleton<SceneChangeManager>
{
    public enum SceneName { Home, Game, Upgrade }

    static readonly Dictionary<SceneName, string> ScenePaths = new Dictionary<SceneName, string>()
    {
        { SceneName.Home, "HomeScene" },
        { SceneName.Game, "GameScene" },
        { SceneName.Upgrade, "UpgradeScene" }
    };

    void Start()
    {
        string current = SceneManager.GetActiveScene().name;
        foreach (var kv in ScenePaths)
        {
            if (kv.Value == current)
            {
                SceneInitialize(kv.Key);
            }
        }
    }

    public void ChangeScene(SceneName name)
    {
        StartCoroutine(LoadScene(name));
    }

    IEnumerator LoadScene(SceneName name)
    {
        GameManager.Instance.ChangeState(GameState.SceneChange);
        bool battleBgmStarted = false;
        yield return FadeScreen.Instance.FadeInToFadeOut(() =>
        {
            SceneManager.LoadScene(ScenePaths[name]);
            if(name == SceneName.Game)
            {
                AudioManager.Instance.StopBgm();
                AudioManager.Instance.StopSe();
                AudioManager.Instance.BattleBgm();
                battleBgmStarted = true;
            }
        });
        SceneInitialize(name, battleBgmStarted);
    }

    void SceneInitialize(SceneName name, bool battleBgmStarted = false)
    {
        switch (name)
        {
            case SceneName.Home:
                GameManager.Instance.ChangeState(GameState.None);
                GameManager.Instance.RunCalculator.Reset();
                AudioManager.Instance.StopSe();
                AudioManager.Instance.HomeBgm();
                break;
            case SceneName.Game:
                GameManager.Instance.SaveDataLoadBlock();       // セーブデータ読み込みブロック
                GameManager.Instance.ChangeState(GameState.Playing);
                AudioManager.Instance.StopSe();
                if(!battleBgmStarted) AudioManager.Instance.BattleBgm();
                break;
            case SceneName.Upgrade:
                GameManager.Instance.ChangeState(GameState.None);
                break;
        }
    }
}