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

    public void ChangeScene(SceneName name)
    {
        FadeScreen.Instance.StartFadeInToFadeOut(() => SceneManager.LoadScene(ScenePaths[name]));
    }
}