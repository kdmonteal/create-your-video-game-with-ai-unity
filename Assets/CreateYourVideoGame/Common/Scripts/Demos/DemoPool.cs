using UnityEngine;

// Exercise 41: counts how many fruits really exist thanks to the pool
public class DemoPool : MonoBehaviour
{
    void OnGUI()
    {
        var all = FindObjectsByType<PooledFruit>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int active = 0;
        foreach (var f in all) if (f.gameObject.activeSelf) active++;
        DemoGui.Area(() =>
        {
            DemoGui.Label($"Total fruits created: {all.Length}\nOn screen: {active} · Stored in the pool: {all.Length - active}");
        }, 0.75f);
    }
}
