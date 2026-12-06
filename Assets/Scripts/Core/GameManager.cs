using UnityEngine;

public enum GameState { None = -1, Playing, Paused }
public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }
    public GameState State { get; private set; }

    void Awake()
    {
        if(I == null) I = this;
    }

    public void ChangeState(GameState newState)
    {
        State = newState;
    }
}