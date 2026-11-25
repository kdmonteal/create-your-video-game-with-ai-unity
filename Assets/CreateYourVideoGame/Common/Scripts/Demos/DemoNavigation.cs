using UnityEngine;
using UnityEngine.SceneManagement;

// Exercise 35: buttons for the Menu scene and the Game scene
public class DemoNavigation : MonoBehaviour
{
    [SerializeField] bool isMenu = true;
    bool paused;

    void OnGUI()
    {
        DemoGui.Area(() =>
        {
            if (isMenu)
            {
                if (DemoGui.Button("Play")) GoTo("Game");
            }
            else
            {
                if (DemoGui.Button(paused ? "Resume" : "Pause"))
                {
                    paused = !paused;
                    Time.timeScale = paused ? 0f : 1f;
                }
                if (DemoGui.Button("Back to menu")) GoTo("Menu");
            }
        }, 0.68f);
    }

    void GoTo(string scene)
    {
        paused = false;
        if (Navigation.Instance != null)
        {
            if (scene == "Game") Navigation.Instance.GoToGame();
            else Navigation.Instance.GoToMenu();
        }
        else
        {
            // If you opened the Game scene directly, Navigation doesn't exist yet
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        }
    }
}
