using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Ready, Playing, Paused, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event Action<GameState> OnStateChanged;

    [SerializeField] int startingLives = 3;
    public int Lives { get; private set; }
    public GameState State { get; private set; } = GameState.Ready;

    void Awake()
    {
        Instance = this;
        Lives = startingLives;
        Time.timeScale = 1f;
    }

    public void StartGame() => ChangeState(GameState.Playing);

    public void LoseLife()
    {
        if (State != GameState.Playing) return;
        Lives--;
        if (Lives <= 0) ChangeState(GameState.GameOver);
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;
        Time.timeScale = 0f;
        ChangeState(GameState.Paused);
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;
        Time.timeScale = 1f;
        ChangeState(GameState.Playing);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ChangeState(GameState newState)
    {
        State = newState;
        OnStateChanged?.Invoke(newState);
    }
}
