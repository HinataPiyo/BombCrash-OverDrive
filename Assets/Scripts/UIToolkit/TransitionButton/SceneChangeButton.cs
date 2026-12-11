using System;
using UnityEngine;

public class SceneChangeButton : TransitionButtonBase
{
    [SerializeField] SceneChangeManager.SceneName targetScene;
    [SerializeField] bool isGoToBattle;
    protected override void ButtonOnClick()
    {
        if(isGoToBattle) AudioManager.Instance.GoToBattle();
        else AudioManager.Instance.ButtonClick();
        SceneChangeManager.Instance.ChangeScene(targetScene);
    }
}