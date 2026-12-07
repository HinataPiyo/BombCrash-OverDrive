using UnityEngine;

public enum GameState { None = -1, Playing, Paused, Result }
public class GameManager : SceneSingleton<GameManager>
{
    public GameState State { get; private set; }
    
    public void ChangeState(GameState newState)
    {
        State = newState;
    }
}