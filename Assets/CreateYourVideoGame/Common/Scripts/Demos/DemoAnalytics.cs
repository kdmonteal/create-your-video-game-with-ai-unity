using System.Collections.Generic;
using UnityEngine;

// Exercise 45: sends test events and shows them in the Console
public class DemoAnalytics : MonoBehaviour
{
    int level = 1;

    void OnGUI()
    {
        DemoGui.Area(() =>
        {
            if (DemoGui.Button($"Start level {level}"))
                AnalyticsEvents.Track("level_started", new Dictionary<string, object> { { "level", level } });
            if (DemoGui.Button($"Complete level {level}"))
            {
                AnalyticsEvents.Track("level_completed", new Dictionary<string, object> { { "level", level }, { "stars", 3 } });
                level++;
            }
            if (DemoGui.Button("Watch rewarded ad"))
                AnalyticsEvents.Track("rewarded_watched");
        }, 0.55f);
    }
}
