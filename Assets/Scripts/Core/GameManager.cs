using UnityEngine;

public enum GameState { None = -1, Playing, Paused, Result, SceneChange }
public class GameManager : SceneSingleton<GameManager>
{
    [SerializeField] PlayerDataSO player;
    [SerializeField] CursorController cursor;
    public GameState State { get; private set; }
    public UpgradeRunCalculator RunCalculator { get; private set; }

    public bool IsGamePaused => State != GameState.Playing;

    protected override void OnSingletonAwake()
    {
        if(RunCalculator == null)
        {
            RunCalculator = player.InitializeUpgrader();
        }

        ScrapResource.Add(10000);
    }

    public void ChangeState(GameState newState)
    {
        State = newState;
        bool isVisible = !(State == GameState.Playing || State == GameState.Result || State == GameState.SceneChange);
        cursor.SetVisibility(isVisible);
    }
}