// Panel that appears in each exercise scene while you play.
// It shows what to do, what to watch and the latest Console messages.
// It is not part of the book's code: it is just a helper for using the project.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ExercisePanel : MonoBehaviour
{
    public int number;
    public string title;
    [TextArea(3, 10)] public string instructions;
    public string scripts;

    bool visible = true;
    readonly List<string> messages = new List<string>();
    GUIStyle sTitle, sText, sConsole, sButton, sBox;
    Texture2D background;

    void OnEnable()  { Application.logMessageReceived += OnMessage; }
    void OnDisable() { Application.logMessageReceived -= OnMessage; }

    void OnMessage(string text, string stack, LogType type)
    {
        string prefix = type == LogType.Error || type == LogType.Exception ? "ERROR: " :
                        type == LogType.Warning ? "Warning: " : "";
        messages.Add(prefix + text);
        if (messages.Count > 4) messages.RemoveAt(0);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.hKey.wasPressedThisFrame) visible = !visible;
        if (k.rKey.wasPressedThisFrame) Restart();
    }

    void Restart()
    {
        Time.timeScale = 1f;
        var scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
        // In the editor it works even if the scene is not in the Build Profiles list
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
            scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(scene.buildIndex);
#endif
    }

    void Styles(float scale)
    {
        if (background == null)
        {
            background = new Texture2D(1, 1);
            background.SetPixel(0, 0, new Color(0.04f, 0.10f, 0.16f, 0.88f));
            background.Apply();
        }
        sBox = new GUIStyle { normal = { background = background } };
        sTitle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(24 * scale), fontStyle = FontStyle.Bold, wordWrap = true,
            normal = { textColor = new Color(0.90f, 0.90f, 0.06f) }
        };
        sText = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(18 * scale), wordWrap = true, richText = true,
            normal = { textColor = Color.white }
        };
        sConsole = new GUIStyle(sText)
        {
            fontSize = Mathf.RoundToInt(16 * scale),
            normal = { textColor = new Color(0.62f, 0.85f, 1f) }
        };
        sButton = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(16 * scale) };
    }

    void OnGUI()
    {
        float scale = Mathf.Clamp(Mathf.Min(Screen.width / 520f, Screen.height / 820f), 0.8f, 3f);
        Styles(scale);
        float m = 10 * scale;
        float width = Screen.width - 2 * m;
        float bw = 130 * scale, bh = 30 * scale;

        if (!visible)
        {
            if (GUI.Button(new Rect(m, m, bw * 1.4f, bh), "Show instructions (H)", sButton)) visible = true;
            return;
        }

        // Top panel: title and instructions
        string header = $"Exercise {number} · {title}";
        string body = instructions + (string.IsNullOrEmpty(scripts) ? "" :
                      $"\n<color=#9FD6FF>Book script: {scripts}</color>");
        float hT = sTitle.CalcHeight(new GUIContent(header), width - 2 * m);
        float hB = sText.CalcHeight(new GUIContent(body), width - 2 * m);
        float height = hT + hB + bh + 4 * m;
        GUI.Box(new Rect(m, m, width, height), GUIContent.none, sBox);
        GUI.Label(new Rect(2 * m, 2 * m, width - 2 * m, hT), header, sTitle);
        GUI.Label(new Rect(2 * m, 2 * m + hT + m * 0.4f, width - 2 * m, hB), body, sText);
        float yb = 2 * m + hT + hB + m;
        if (GUI.Button(new Rect(2 * m, yb, bw, bh), "Restart (R)", sButton)) Restart();
        if (GUI.Button(new Rect(2 * m + bw + m, yb, bw, bh), "Hide (H)", sButton)) visible = false;

        // Bottom panel: what the code writes to the Console
        if (messages.Count > 0)
        {
            string txt = "Console:\n" + string.Join("\n", messages);
            float hm = sConsole.CalcHeight(new GUIContent(txt), width - 2 * m) + 2 * m;
            GUI.Box(new Rect(m, Screen.height - hm - m, width, hm), GUIContent.none, sBox);
            GUI.Label(new Rect(2 * m, Screen.height - hm, width - 2 * m, hm - m), txt, sConsole);
        }
    }
}
