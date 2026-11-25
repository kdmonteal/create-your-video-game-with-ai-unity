using UnityEngine;

// Exercise 19: buttons to try each GameManager state
public class DemoGameManager : MonoBehaviour
{
    void OnGUI()
    {
        var g = GameManager.Instance;
        DemoGui.Area(() =>
        {
            DemoGui.Label($"State: {g.State}    Lives: {g.Lives}    timeScale: {Time.timeScale}");
            switch (g.State)
            {
                case GameState.Ready:
                    if (DemoGui.Button("Start")) g.StartGame();
                    break;
                case GameState.Playing:
                    if (DemoGui.Button("Lose a life")) g.LoseLife();
                    if (DemoGui.Button("Pause")) g.Pause();
                    break;
                case GameState.Paused:
                    if (DemoGui.Button("Resume")) g.Resume();
                    break;
                case GameState.GameOver:
                    if (DemoGui.Button("Restart (reloads the scene)")) g.Restart();
                    break;
            }
        }, 0.5f);
    }
}
