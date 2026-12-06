using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeManager : SceneSingleton<SceneChangeManager>
{
    public enum SceneName { Home, Game }

    static readonly Dictionary<SceneName, string> ScenePaths = new Dictionary<SceneName, string>()
    {
        { SceneName.Home, "HomeScene" },
        { SceneName.Game, "GameScene" }
    };

    public void ChangeScene(SceneName name)
    {
        SceneManager.LoadScene(ScenePaths[name]);
    }
}