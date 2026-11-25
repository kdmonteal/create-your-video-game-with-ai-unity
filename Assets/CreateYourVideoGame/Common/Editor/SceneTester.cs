// Automatic test: opens each exercise scene, plays it for a few seconds
// and writes any errors that appear to Logs/scene_test.txt.
// Menu: Book > Maintenance > Test all scenes
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class SceneTester
{
    const string IndexKey = "CreateYourVideoGame.Test.Index";
    const string LogFile = "Logs/scene_test.txt";
    const double Seconds = 3.0;
    static double end;
    static int errors;

    static SceneTester()
    {
        EditorApplication.playModeStateChanged += OnModeChanged;
    }

    static string[] Scenes() =>
        EditorBuildSettings.scenes.Select(s => s.path).ToArray();

    [MenuItem("Book/Maintenance/Test all scenes", priority = 101)]
    public static void Test()
    {
        Directory.CreateDirectory("Logs");
        File.WriteAllText(LogFile, "Scene test\n");
        SessionState.SetInt(IndexKey, 0);
        Next();
    }

    static void Next()
    {
        int i = SessionState.GetInt(IndexKey, -1);
        var scenes = Scenes();
        if (i < 0) return;
        if (i >= scenes.Length)
        {
            SessionState.SetInt(IndexKey, -1);
            File.AppendAllText(LogFile, "END\n");
            Debug.Log("[Book] Test finished: " + LogFile);
            return;
        }
        EditorSceneManager.OpenScene(scenes[i]);
        EditorApplication.isPlaying = true;
    }

    static void OnModeChanged(PlayModeStateChange state)
    {
        int i = SessionState.GetInt(IndexKey, -1);
        if (i < 0) return;
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            errors = 0;
            Application.logMessageReceived += OnMessage;
            end = EditorApplication.timeSinceStartup + Seconds;
            EditorApplication.update += Wait;
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            File.AppendAllText(LogFile, $"{(errors == 0 ? "OK  " : "FAIL")} {Scenes()[i]}\n");
            SessionState.SetInt(IndexKey, i + 1);
            EditorApplication.delayCall += Next;
        }
    }

    static void OnMessage(string text, string stack, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
        errors++;
        File.AppendAllText(LogFile, $"   {type}: {text}\n   {stack.Split('\n').FirstOrDefault()}\n");
    }

    static void Wait()
    {
        if (EditorApplication.timeSinceStartup < end) return;
        EditorApplication.update -= Wait;
        Application.logMessageReceived -= OnMessage;
        EditorApplication.isPlaying = false;
    }
}
