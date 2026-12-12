using UnityEngine;

public enum GameState { None = -1, Playing, Paused, Result }
public class GameManager : SceneSingleton<GameManager>
{
    [SerializeField] PlayerDataSO player;
    public GameState State { get; private set; }
    public UpgradeRunCalculator RunCalculator { get; private set; }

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
    }
}