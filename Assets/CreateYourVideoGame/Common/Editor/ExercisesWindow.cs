// Welcome window with the book's 50 exercises.
// It opens by itself the first time and from the menu Book > Book exercises.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public class ExercisesWindow : EditorWindow
{
    const string ShowKey = "CreateYourVideoGame.ShowOnStartup";
    Vector2 scroll;
    int openPart = 0;
    GUIStyle sTitle, sNum, sDesc, sInfo;

    static ExercisesWindow()
    {
        EditorApplication.delayCall += () =>
        {
            // If the scenes are missing (for example, they were deleted), they are built again
            if (!EditorApplication.isPlayingOrWillChangePlaymode &&
                AssetDatabase.LoadAssetAtPath<SceneAsset>(ExerciseCatalog.Root +
                    "/Exercises/Part1/Ex02_SpinningSquare/Ex02.unity") == null &&
                AssetDatabase.IsValidFolder(ExerciseCatalog.Root + "/Common/Sprites"))
            {
                ExerciseBuilder.Build();
            }
            if (SessionState.GetBool("CreateYourVideoGame.Shown", false)) return;
            SessionState.SetBool("CreateYourVideoGame.Shown", true);
            if (EditorPrefs.GetBool(ShowKey, true)) Open();
        };
    }

    [MenuItem("Book/Book exercises %#e", priority = 0)]
    public static void Open()
    {
        var w = GetWindow<ExercisesWindow>("Book exercises");
        w.minSize = new Vector2(420, 480);
        w.Show();
    }

    void Styles()
    {
        if (sTitle != null) return;
        sTitle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 17, wordWrap = true };
        sNum = new GUIStyle(EditorStyles.boldLabel) { fontSize = 12, wordWrap = true };
        sDesc = new GUIStyle(EditorStyles.wordWrappedMiniLabel) { fontSize = 11 };
        sInfo = new GUIStyle(EditorStyles.wordWrappedLabel) { fontSize = 12, richText = true };
    }

    void OnGUI()
    {
        Styles();
        GUILayout.Space(8);
        GUILayout.Label("Create Your Video Game with AI in Unity", sTitle);
        GUILayout.Label(
            "<b>How to use this project</b>\n" +
            "1. Choose an exercise and press <b>Play</b>: its scene opens and Play mode starts.\n" +
            "2. Read the panel at the top of the <b>Game</b> view: it tells you what to do and what to watch.\n" +
            "3. Press <b>Script</b> to open the code and compare it with the book.\n" +
            "To exit Play mode, press the ▶ button at the top again.", sInfo);
        GUILayout.Space(6);

        openPart = GUILayout.Toolbar(openPart, new[] { "Part 1", "Part 2", "Part 3", "Part 4", "Part 5" });
        GUILayout.Label(ExerciseCatalog.Parts[openPart], EditorStyles.boldLabel);

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var e in ExerciseCatalog.All)
        {
            if (e.Part != openPart + 1) continue;
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label($"Exercise {e.number} · {e.title}", sNum);
            if (e.HasScene)
            {
                GUILayout.Label(e.instructions, sDesc);
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("▶  Play", GUILayout.Height(24))) Play(e);
                if (GUILayout.Button("Open scene", GUILayout.Height(24))) OpenScene(e);
                if (!string.IsNullOrEmpty(e.scripts) && GUILayout.Button("Script", GUILayout.Height(24))) OpenScript(e);
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                GUILayout.Label("No scene: " + e.instructions, sDesc);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

        GUILayout.Space(4);
        bool show = EditorPrefs.GetBool(ShowKey, true);
        bool changed = EditorGUILayout.ToggleLeft("Show this window when the project opens", show);
        if (changed != show) EditorPrefs.SetBool(ShowKey, changed);
        GUILayout.Label("Book by Kelly Daniella Marín · https://www.kdmonteal.studio", EditorStyles.centeredGreyMiniLabel);
        GUILayout.Space(4);
    }

    static bool OpenScene(Exercise e)
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Play mode", "Exit Play mode (the ▶ button at the top) and try again.", "OK");
            return false;
        }
        string path = ExerciseCatalog.Scene(e);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
        {
            EditorUtility.DisplayDialog("Scene not found", "I couldn't find " + path, "OK");
            return false;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
        EditorSceneManager.OpenScene(path);
        return true;
    }

    static void Play(Exercise e)
    {
        if (EditorApplication.isPlaying)
        {
            // Exit Play mode and, once it has exited, open the new scene
            pending = e;
            EditorApplication.playModeStateChanged -= OnModeChanged;
            EditorApplication.playModeStateChanged += OnModeChanged;
            EditorApplication.isPlaying = false;
            return;
        }
        if (OpenScene(e)) EditorApplication.isPlaying = true;
    }

    static Exercise pending;

    static void OnModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode) return;
        EditorApplication.playModeStateChanged -= OnModeChanged;
        var e = pending;
        pending = null;
        if (e != null) Play(e);
    }

    static void OpenScript(Exercise e)
    {
        string first = e.scripts.Split(',')[0].Split(' ')[0].Trim();
        string folder = $"{ExerciseCatalog.Root}/Exercises/{e.folder}";
        foreach (string guid in AssetDatabase.FindAssets("t:MonoScript", new[] { ExerciseCatalog.Root + "/Exercises" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith("/" + first))
            {
                var script = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
                Selection.activeObject = script;
                EditorGUIUtility.PingObject(script);
                AssetDatabase.OpenAsset(script);
                return;
            }
        }
        EditorUtility.RevealInFinder(folder);
    }
}
