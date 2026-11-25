using UnityEngine;

// Exercise 38: simulates plays to unlock achievements
public class DemoAchievements : MonoBehaviour
{
    void Start()
    {
        AchievementManager.Instance.OnUnlocked += a => Debug.Log($"Achievement unlocked! {a.title}: {a.description}");
    }

    void OnGUI()
    {
        var am = AchievementManager.Instance;
        var d = SaveManager.Instance.Data;
        DemoGui.Area(() =>
        {
            DemoGui.Label($"Achievements unlocked: {d.achievements.Count}");
            if (DemoGui.Button("Perfect arepa")) am.Perfect();
            if (DemoGui.Button("Failed arepa (breaks the streak)")) am.Miss();
            if (DemoGui.Button("Win a level without losing lives")) { d.maxLevel++; am.LevelWon(true); }
            if (DemoGui.Button("Reset achievements")) { d.achievements.Clear(); SaveManager.Instance.Save(); }
        }, 0.45f);
    }
}
