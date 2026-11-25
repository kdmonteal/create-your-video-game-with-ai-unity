using UnityEngine;

// Exercise 34: shows the current level's data and lets you advance
public class DemoLevels : MonoBehaviour
{
    void OnGUI()
    {
        var n = LevelManager.Instance.Current;
        DemoGui.Area(() =>
        {
            DemoGui.Label($"{n.levelName}\nPerfect time: {n.perfectTime} s · Perfect margin: ±{n.perfectMargin} s\n" +
                          $"Burns at {n.burnTime} s · Target: {n.targetScore} points");
            if (LevelManager.Instance.HasNext)
            {
                if (DemoGui.Button("Next level")) LevelManager.Instance.Advance();
            }
            else DemoGui.Label("This is the last level. Create another one in the Levels folder.");
        }, 0.55f);
    }
}
