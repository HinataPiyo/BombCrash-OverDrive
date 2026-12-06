using UnityEngine;

public class SceneChangeButton : TransitionButtonBase
{
    [SerializeField] SceneChangeManager.SceneName targetScene;
    protected override void ButtonOnClick()
    {
        SceneChangeManager.Instance.ChangeScene(targetScene);
    }
}