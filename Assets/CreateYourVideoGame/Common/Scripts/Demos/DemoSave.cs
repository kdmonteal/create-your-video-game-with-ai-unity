using UnityEngine;

// Exercise 36: change the data, exit Play mode and enter it again: it is still there
public class DemoSave : MonoBehaviour
{
    void OnGUI()
    {
        var sm = SaveManager.Instance;
        var d = sm.Data;
        DemoGui.Area(() =>
        {
            DemoGui.Label($"Coins: {d.coins}    High score: {d.highScore}    Max level: {d.maxLevel}");
            if (DemoGui.Button("+10 coins")) d.coins += 10;
            if (DemoGui.Button("New high score (+100)")) d.highScore += 100;
            if (DemoGui.Button("Save now")) { sm.Save(); Debug.Log("Saved to " + Application.persistentDataPath); }
            if (DemoGui.Button("Delete save")) { sm.DeleteSave(); Debug.Log("Save deleted"); }
        }, 0.45f);
    }
}
