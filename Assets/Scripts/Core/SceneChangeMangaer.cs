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
        if(SceneManager.GetActiveScene().name == "HomeScene") AudioManager.Instance.HomeBgm();
    }

    public void ChangeScene(SceneName name)
    {
        FadeScreen.Instance.StartFadeInToFadeOut(() => SceneManager.LoadScene(ScenePaths[name]));

        switch(name)
        {
            case SceneName.Home:
                AudioManager.Instance.HomeBgm();
                break;
            case SceneName.Game:
                AudioManager.Instance.BattleBgm();
                break;
        }
    }
}