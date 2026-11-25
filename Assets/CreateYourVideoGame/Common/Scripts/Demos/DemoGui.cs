// Helpers for the buttons in the demo scenes (they are not part of the book).
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public static class DemoGui
{
    public static float Scale =>
        Mathf.Clamp(Mathf.Min(Screen.width / 520f, Screen.height / 820f), 0.8f, 3f);

    // Draws a column of buttons in the lower part of the screen
    public static void Area(Action content, float fromY = 0.56f)
    {
        float s = Scale;
        GUI.skin.button.fontSize = Mathf.RoundToInt(15 * s);
        GUI.skin.label.fontSize = Mathf.RoundToInt(15 * s);
        GUI.skin.label.wordWrap = true;
        float width = Mathf.Min(Screen.width - 40 * s, 360 * s);
        var r = new Rect((Screen.width - width) / 2f, Screen.height * fromY, width, Screen.height * 0.3f);
        GUILayout.BeginArea(r);
        content();
        GUILayout.EndArea();
    }

    public static bool Button(string text) =>
        GUILayout.Button(text, GUILayout.Height(32 * Scale));

    public static void Label(string text)
    {
        var s = new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };
        GUILayout.Label(text, s);
    }

    // Screen tap, click or space bar, ignoring clicks on the panel buttons
    public static bool Tapped()
    {
        var k = Keyboard.current;
        if (k != null && k.spaceKey.wasPressedThisFrame) return true;
        var p = Pointer.current;
        if (p == null || !p.press.wasPressedThisFrame) return false;
        // It only counts if the tap is in the middle band (the panels are at the top and bottom)
        float y = p.position.ReadValue().y / Screen.height;
        return y > 0.35f && y < 0.78f; // 0 = bottom, 1 = top
    }
}
