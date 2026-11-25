using System.Collections.Generic;
using UnityEngine;

public static class AnalyticsEvents
{
    public static void Track(string eventName,
                             Dictionary<string, object> data = null)
    {
#if UNITY_EDITOR
        // In the editor we only show the event in the console
        string details = "";
        if (data != null)
            foreach (var d in data) details += $" {d.Key}={d.Value}";
        Debug.Log($"[Analytics] {eventName}{details}");
#else
        // This is where the call to the service you choose goes, for
        // example its SDK's method for logging events.
#endif
    }
}
