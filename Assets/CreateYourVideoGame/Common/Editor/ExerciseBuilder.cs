// Builds the playable exercise scenes from code.
// They already come built in the repository: you only need this menu if you delete
// or break a scene and want to get it back (Book > Maintenance > Rebuild scenes).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ExerciseBuilder
{
    const string R = ExerciseCatalog.Root;
    const string SPR = R + "/Common/Sprites/";
    const string PRE = R + "/Common/Prefabs/";
    const string MAT = R + "/Common/Materials/";
    static readonly Color BACKGROUND = new Color(0.08f, 0.19f, 0.29f);
    static readonly Color SKY = new Color(0.47f, 0.73f, 0.87f);
    static readonly Color YELLOW = new Color(0.90f, 0.90f, 0.06f);
    static readonly Color EARTH = new Color(0.36f, 0.25f, 0.17f);
    const int FRUIT_LAYER = 8, CRATE_LAYER = 9;

    static Exercise current;
    static Camera cam;
    static readonly List<string> scenes = new List<string>();

    [MenuItem("Book/Maintenance/Rebuild scenes", priority = 100)]
    public static void Rebuild()
    {
        if (!EditorUtility.DisplayDialog("Rebuild scenes",
            "All the exercise scenes will be created again. Any changes you made to them will be lost. Continue?",
            "Rebuild", "Cancel")) return;
        Build();
    }

    public static void Build()
    {
        scenes.Clear();
        Prepare();
        Directory.CreateDirectory(PRE);
        Directory.CreateDirectory(MAT);
        AssetDatabase.Refresh();

        var steps = new (int, Action)[]
        {
            (2, Ex02), (4, Ex04), (5, Ex05), (9, Ex09), (10, Ex10),
            (11, Ex11), (12, Ex12), (13, Ex13), (14, Ex14), (15, Ex15),
            (16, Ex16), (17, Ex17), (18, Ex18), (19, Ex19), (20, Ex20),
            (24, Ex24), (25, Ex25), (26, Ex26), (27, Ex27), (28, Ex28), (29, Ex29),
            (34, Ex34), (35, Ex35), (36, Ex36), (37, Ex37), (38, Ex38),
            (41, Ex41), (45, Ex45),
        };
        var errors = new List<string>();
        foreach (var (n, step) in steps)
        {
            current = ExerciseCatalog.All.First(e => e.number == n);
            EditorUtility.DisplayProgressBar("Building scenes", $"Exercise {n}", n / 50f);
            try { step(); }
            catch (Exception ex) { errors.Add($"Ex{n}: {ex.Message}"); Debug.LogException(ex); }
        }
        EditorUtility.ClearProgressBar();

        EditorBuildSettings.scenes = scenes.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
        AssetDatabase.SaveAssets();
        OpenFirst();
        string msg = $"[Book] {scenes.Count} scenes built." +
                     (errors.Count > 0 ? " Errors: " + string.Join(" | ", errors) : " No errors.");
        Debug.Log(msg);
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/builder.txt", msg);
    }

    static void OpenFirst()
    {
        if (scenes.Count > 0) EditorSceneManager.OpenScene(scenes[0]);
    }

    // ------------------------------------------------------------ preparation
    static void Prepare()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { R + "/Common/Sprites" }))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            if (ti.textureType == TextureImporterType.Sprite && ti.spritePixelsPerUnit == 100) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.alphaIsTransparency = true;
            ti.SaveAndReimport();
        }
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        bool found = false;
        for (int i = 0; i < tags.arraySize; i++) if (tags.GetArrayElementAtIndex(i).stringValue == "Fruit") found = true;
        if (!found)
        {
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = "Fruit";
        }
        var layers = tm.FindProperty("layers");
        layers.GetArrayElementAtIndex(FRUIT_LAYER).stringValue = "Fruit";
        layers.GetArrayElementAtIndex(CRATE_LAYER).stringValue = "Crate";
        tm.ApplyModifiedPropertiesWithoutUndo();
    }

    // --------------------------------------------------------------- scenes
    static void Ex02()
    {
        Scene();
        var go = Sprite("Square", "Square", new Vector3(0, -0.5f, 0), 1.6f);
        go.GetComponent<SpriteRenderer>().color = SKY;
        go.AddComponent<Spinner>();
        Save(go);
    }

    static void Ex04()
    {
        Scene();
        Floor();
        var f = Fruit("Apple", new Vector3(0, 1.5f, 0), 0.8f, false);
        f.name = "Fruit";
        Save(f);
    }

    static void Ex05()
    {
        Scene();
        var a = Sprite("Arepa", "Arepa", new Vector3(0, -0.5f, 0), 0.55f);
        a.AddComponent<Counter>();
        Save(a);
    }

    static void Ex09()
    {
        Scene();
        var sp = new GameObject("Spawner");
        sp.transform.position = new Vector3(0, 6, 0);
        var s = sp.AddComponent<FruitSpawner>();
        Assign(s, "fruitPrefab", FruitPrefab("Apple"));
        Save(sp);
    }

    static void Ex10()
    {
        Scene();
        var sp = new GameObject("Spawner");
        sp.transform.position = new Vector3(0, 6, 0);
        var s = sp.AddComponent<FruitSpawner>();
        Assign(s, "fruitPrefab", FruitPrefab("Apple"));
        SetFloat(s, "interval", 1.2f);
        var b = Sprite("Basket", "Basket", new Vector3(0, -3.3f, 0), 0.5f);
        var bc = b.AddComponent<BoxCollider2D>(); bc.isTrigger = true;
        b.AddComponent<Basket>();
        Save(b);
    }

    static void Ex11()
    {
        Scene();
        var b = Sprite("Basket", "Basket", new Vector3(0, -2.5f, 0), 0.5f);
        b.AddComponent<RelativeDrag>();
        Save(b);
    }

    static void Ex12()
    {
        Scene(new Color(0.29f, 0.18f, 0.12f));
        Walls();
        var court = Sprite("Court", "Square", new Vector3(0, 0.9f, 0), 1f);
        court.transform.localScale = new Vector3(2.0f, 1.4f, 1);
        court.GetComponent<SpriteRenderer>().color = new Color(0.55f, 0.40f, 0.26f);
        court.GetComponent<SpriteRenderer>().sortingOrder = -1;
        Vector3[] pos = { new(-0.9f, 1.3f), new(0.9f, 1.2f), new(0, 0.4f) };
        for (int i = 0; i < 3; i++)
        {
            var t = Sprite("Target " + (i + 1), "Target", pos[i], 0.45f);
            t.AddComponent<CircleCollider2D>();
        }
        var puck = Sprite("Puck", "Puck", new Vector3(0, -3.4f, 0), 0.4f);
        var rb = puck.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0; rb.linearDamping = 1.2f; rb.angularDamping = 2f;
        puck.AddComponent<CircleCollider2D>();
        puck.AddComponent<Launcher>();
        Save(puck);
    }

    static void Ex13()
    {
        Scene();
        Floor();
        var b = Sprite("Ball", "Ball", new Vector3(0, -3, 0), 0.4f);
        b.AddComponent<Rigidbody2D>();
        b.AddComponent<CircleCollider2D>();
        b.AddComponent<Jump>();
        Save(b);
    }

    static void Ex14()
    {
        Scene();
        Floor();
        var zone = Sprite("Apple (trigger)", "Apple", new Vector3(0, -1.6f, 0), 0.35f);
        var cc = zone.AddComponent<CircleCollider2D>(); cc.isTrigger = true;
        zone.tag = "Fruit";
        var b = Sprite("Ball", "Ball", new Vector3(0, -3.5f, 0), 0.35f);
        b.AddComponent<Rigidbody2D>();
        b.AddComponent<CircleCollider2D>();
        b.AddComponent<Jump>();
        b.AddComponent<Impact>();
        Save(b);
    }

    static void Ex15()
    {
        Scene();
        Sprite("Arepa", "GoldenArepa", new Vector3(0, -1.2f, 0), 0.5f);
        var sm = new GameObject("ScoreManager");
        sm.AddComponent<ScoreManager>();
        sm.AddComponent<DemoAddPoints>();
        var t = Text("0", new Vector2(0, 260), 200, Color.white);
        t.fontStyle = FontStyles.Bold;
        t.gameObject.AddComponent<ScoreText>();
        Save(sm);
    }

    static void Ex16()
    {
        Scene();
        Sprite("Arepa", "Arepa", new Vector3(0, -2.2f, 0), 0.45f);
        var countdown = Text("", new Vector2(0, 40), 360, YELLOW);
        countdown.fontStyle = FontStyles.Bold;
        var timer = Text("0:20", new Vector2(0, 330), 110, Color.white);
        var go = new GameObject("GameTimer");
        var gt = go.AddComponent<GameTimer>();
        Assign(gt, "countdownText", countdown);
        Assign(gt, "timerText", timer);
        SetFloat(gt, "matchDuration", 20f);
        Save(go);
    }

    static void Ex17()
    {
        Scene();
        Sprite("Grill", "Grill", new Vector3(0, -1.6f, 0), 0.55f).GetComponent<SpriteRenderer>().sortingOrder = -1;
        var a = Sprite("Arepa", "Arepa", new Vector3(0, 0.2f, 0), 0.5f);
        a.AddComponent<ArepaCooking>();
        Save(a);
    }

    static void Ex18()
    {
        Scene();
        var sp = new GameObject("Spawner");
        sp.transform.position = new Vector3(0, 6, 0);
        var ws = sp.AddComponent<WeightedSpawner>();
        var so = new SerializedObject(ws);
        var e = so.FindProperty("entries");
        GameObject[] pre = { FruitPrefab("Apple"), FruitPrefab("Orange"), FruitPrefab("GoldenArepa") };
        int[] weights = { 70, 25, 5 };
        e.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            e.GetArrayElementAtIndex(i).FindPropertyRelative("prefab").objectReferenceValue = pre[i];
            e.GetArrayElementAtIndex(i).FindPropertyRelative("weight").intValue = weights[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        Save(sp);
    }

    static void Ex19()
    {
        Scene();
        Sprite("Arepa", "GoldenArepa", new Vector3(0, 0.6f, 0), 0.4f);
        var go = new GameObject("GameManager");
        go.AddComponent<GameManager>();
        go.AddComponent<DemoGameManager>();
        Save(go);
    }

    static void Ex20()
    {
        Scene(new Color(0.33f, 0.22f, 0.15f));
        var sm = new GameObject("ScoreManager");
        sm.AddComponent<ScoreManager>();
        var t = Text("0", new Vector2(0, 430), 110, Color.white);
        t.fontStyle = FontStyles.Bold;
        t.gameObject.AddComponent<ScoreText>();
        string[] types = { "Apple", "Banana", "Watermelon" };
        string[] crates = { "RedCrate", "YellowCrate", "GreenCrate" };
        Color[] tints = { new Color(1f, 0.55f, 0.55f), new Color(1f, 0.95f, 0.45f), new Color(0.55f, 1f, 0.55f) };
        for (int i = 0; i < 3; i++)
        {
            var cr = Sprite("Crate " + types[i], crates[i], new Vector3(-1.8f + i * 1.8f, -3.3f, 0), 0.4f);
            cr.GetComponent<SpriteRenderer>().color = tints[i];
            cr.layer = CRATE_LAYER;
            cr.AddComponent<BoxCollider2D>();
            cr.AddComponent<Crate>().type = types[i].ToLower();
        }
        var rnd = new System.Random(4);
        for (int i = 0; i < 9; i++)
        {
            var pos = new Vector3(-1.7f + (i % 3) * 1.7f + (float)rnd.NextDouble() * 0.3f, 1.0f - (i / 3) * 1.1f, 0);
            var f = Sprite("Fruit " + types[i % 3], types[i % 3], pos, 0.38f);
            f.layer = FRUIT_LAYER;
            f.GetComponent<SpriteRenderer>().sortingOrder = 2;
            f.AddComponent<CircleCollider2D>();
            var df = f.AddComponent<DraggableFruit>();
            var so = new SerializedObject(df);
            so.FindProperty("type").stringValue = types[i % 3].ToLower();
            so.FindProperty("fruitLayer").intValue = 1 << FRUIT_LAYER;
            so.FindProperty("crateLayer").intValue = 1 << CRATE_LAYER;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        Save(sm);
    }

    static void Ex24()
    {
        Scene();
        string folder = Folder();
        // Flip clip: the Y scale goes from 1 to -1 and back to 1
        var clip = new AnimationClip { name = "Flip" };
        var curve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.15f, -1), new Keyframe(0.3f, 1));
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), curve);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.x"), AnimationCurve.Constant(0, 0.3f, 1));
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.z"), AnimationCurve.Constant(0, 0.3f, 1));
        AssetDatabase.DeleteAsset(folder + "/Flip.anim");
        AssetDatabase.CreateAsset(clip, folder + "/Flip.anim");

        AssetDatabase.DeleteAsset(folder + "/Arepa.controller");
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(folder + "/Arepa.controller");
        ctrl.AddParameter("Flip", AnimatorControllerParameterType.Trigger);
        var sm = ctrl.layers[0].stateMachine;
        var idle = sm.AddState("Idle");
        var flipping = sm.AddState("Flipping");
        flipping.motion = clip;
        sm.defaultState = idle;
        var go = idle.AddTransition(flipping);
        go.AddCondition(AnimatorConditionMode.If, 0, "Flip");
        go.hasExitTime = false; go.duration = 0;
        var back = flipping.AddTransition(idle);
        back.hasExitTime = true; back.exitTime = 1; back.duration = 0;

        // The arepa's scale goes on the child so the animation doesn't change it
        var arepa = new GameObject("Arepa");
        arepa.transform.position = new Vector3(0, -0.5f, 0);
        var spr = Sprite("Sprite", "GoldenArepa", Vector3.zero, 0.5f);
        spr.transform.SetParent(arepa.transform, false);
        arepa.AddComponent<Animator>().runtimeAnimatorController = ctrl;
        var anim = arepa.AddComponent<ArepaAnimator>();
        var demo = arepa.AddComponent<DemoActionOnTap>();
        UnityEventTools.AddPersistentListener(demo.onTap, anim.PlayFlip);
        Save(arepa);
    }

    static void Ex25()
    {
        Scene();
        var a = Sprite("Arepa", "GoldenArepa", new Vector3(0, -0.5f, 0), 0.5f);
        var b = a.AddComponent<Bounce>();
        var demo = a.AddComponent<DemoActionOnTap>();
        UnityEventTools.AddPersistentListener(demo.onTap, b.Hit);
        Save(a);
    }

    static void Ex26()
    {
        Scene();
        var a = Sprite("Arepa", "GoldenArepa", new Vector3(0, -0.5f, 0), 0.5f);
        a.AddComponent<DemoParticles>();
        var fx = new GameObject("Effects");
        Assign(fx.AddComponent<Effects>(), "sparksPrefab", SparksPrefab());
        Save(fx);
    }

    static void Ex27()
    {
        Scene();
        cam.gameObject.AddComponent<ImpactFX>();
        var a = Sprite("Arepa", "GoldenArepa", new Vector3(0, 0.6f, 0), 0.45f);
        var b = a.AddComponent<Bounce>();
        var demo = new GameObject("Demo");
        Assign(demo.AddComponent<DemoImpacts>(), "arepa", b);
        Save(cam.gameObject);
    }

    static void Ex28()
    {
        Scene();
        var go = new GameObject("AudioManager");
        var music = go.AddComponent<AudioSource>(); music.loop = true; music.playOnAwake = false;
        var sfx = go.AddComponent<AudioSource>(); sfx.playOnAwake = false;
        var am = go.AddComponent<AudioManager>();
        Assign(am, "musicSource", music);
        Assign(am, "sfxSource", sfx);
        go.AddComponent<DemoAudio>();
        Save(go);
    }

    static void Ex29()
    {
        Scene();
        var c = GetCanvas();
        var zone = new GameObject("SafeArea", typeof(RectTransform), typeof(Image));
        zone.transform.SetParent(c.transform, false);
        zone.GetComponent<Image>().color = new Color(SKY.r, SKY.g, SKY.b, 0.35f);
        zone.AddComponent<SafeAreaFitter>();
        var t = Text("Safe area", Vector2.zero, 90, Color.white, zone.transform);
        t.fontStyle = FontStyles.Bold;
        Save(zone);
    }

    static void Ex34()
    {
        Scene();
        string folder = Folder() + "/Levels";
        Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
        var levels = new LevelData[3];
        float[] perfect = { 3f, 2.5f, 2f }, margin = { 0.4f, 0.3f, 0.2f }, burn = { 5f, 4f, 3.2f };
        int[] target = { 300, 500, 800 };
        for (int i = 0; i < 3; i++)
        {
            string p = $"{folder}/Level0{i + 1}.asset";
            var n = AssetDatabase.LoadAssetAtPath<LevelData>(p);
            if (n == null) { n = ScriptableObject.CreateInstance<LevelData>(); AssetDatabase.CreateAsset(n, p); }
            n.levelName = "Level " + (i + 1); n.perfectTime = perfect[i]; n.perfectMargin = margin[i];
            n.goodMargin = margin[i] * 2.5f; n.burnTime = burn[i]; n.targetScore = target[i];
            n.simultaneousArepas = i == 2 ? 2 : 1;
            EditorUtility.SetDirty(n);
            levels[i] = n;
        }
        Sprite("Arepa", "GoldenArepa", new Vector3(0, 0.4f, 0), 0.4f);
        var go = new GameObject("LevelManager");
        var lm = go.AddComponent<LevelManager>();
        var so = new SerializedObject(lm);
        var arr = so.FindProperty("levels"); arr.arraySize = 3;
        for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        go.AddComponent<DemoLevels>();
        Save(go);
    }

    static void Ex35()
    {
        // Menu scene: title, Play button and the Navigation object
        Scene(null, "Menu");
        Sprite("Grill", "Grill", new Vector3(0, -1.2f, 0), 0.45f);
        Sprite("Arepa", "GoldenArepa", new Vector3(0.2f, 0.4f, 0), 0.35f).transform.rotation = Quaternion.Euler(0, 0, -15);
        Text("MY FIRST GAME", new Vector2(0, 300), 120, YELLOW).fontStyle = FontStyles.Bold;

        var nav = new GameObject("Navigation", typeof(RectTransform));
        var canvas = nav.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
        nav.AddComponent<CanvasGroup>();
        var black = new GameObject("Black", typeof(RectTransform), typeof(Image));
        black.transform.SetParent(nav.transform, false);
        var rt = (RectTransform)black.transform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        black.GetComponent<Image>().color = Color.black;
        nav.AddComponent<Navigation>();
        new GameObject("Buttons").AddComponent<DemoNavigation>();
        Save(nav);

        // Game scene
        Scene(null, "Game");
        var panel = UnityEngine.Object.FindFirstObjectByType<ExercisePanel>();
        panel.instructions = "This is the Game scene. Flip the arepa, try the pause and go back to the menu. " +
                             "To see the full transition, start from the Menu scene.";
        Sprite("Grill", "Grill", new Vector3(0, -1.6f, 0), 0.55f).GetComponent<SpriteRenderer>().sortingOrder = -1;
        Sprite("Arepa", "Arepa", new Vector3(0, 0.2f, 0), 0.5f).AddComponent<ArepaCooking>();
        var b = new GameObject("Buttons");
        var dn = b.AddComponent<DemoNavigation>();
        var so = new SerializedObject(dn); so.FindProperty("isMenu").boolValue = false; so.ApplyModifiedPropertiesWithoutUndo();
        Save(b);
    }

    static SaveManager NewSaveManager()
    {
        return new GameObject("SaveManager").AddComponent<SaveManager>();
    }

    static void Ex36()
    {
        Scene();
        Sprite("FruitBowl", "FruitBowl", new Vector3(0, 0.9f, 0), 0.35f);
        var sm = NewSaveManager();
        sm.gameObject.AddComponent<DemoSave>();
        Save(sm.gameObject);
    }

    static void Ex37()
    {
        Scene();
        string folder = Folder() + "/Items";
        Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
        string[] ids = { "classic", "cheese", "sweetcorn" }, names = { "Classic", "Cheese", "Sweet Corn" };
        int[] prices = { 0, 300, 600 };
        var items = new ShopItem[3];
        for (int i = 0; i < 3; i++)
        {
            string p = $"{folder}/{ids[i]}.asset";
            var it = AssetDatabase.LoadAssetAtPath<ShopItem>(p);
            if (it == null) { it = ScriptableObject.CreateInstance<ShopItem>(); AssetDatabase.CreateAsset(it, p); }
            it.id = ids[i]; it.itemName = names[i]; it.price = prices[i];
            it.sprite = AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>(SPR + "Arepa.png");
            EditorUtility.SetDirty(it);
            items[i] = it;
        }
        var arepa = Sprite("Arepa", "Arepa", new Vector3(0, 0.9f, 0), 0.4f);
        NewSaveManager();
        var go = new GameObject("Shop");
        var shop = go.AddComponent<Shop>();
        var demo = go.AddComponent<DemoShop>();
        var so = new SerializedObject(demo);
        so.FindProperty("shop").objectReferenceValue = shop;
        so.FindProperty("arepa").objectReferenceValue = arepa.GetComponent<SpriteRenderer>();
        var arr = so.FindProperty("items"); arr.arraySize = 3;
        var col = so.FindProperty("colors"); col.arraySize = 3;
        Color[] colors = { Color.white, new Color(1f, 0.95f, 0.55f), new Color(0.95f, 0.8f, 0.3f) };
        for (int i = 0; i < 3; i++)
        {
            arr.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            col.GetArrayElementAtIndex(i).colorValue = colors[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        Save(go);
    }

    static void Ex38()
    {
        Scene();
        Sprite("Arepa", "GoldenArepa", new Vector3(0, 1.0f, 0), 0.35f);
        var sm = NewSaveManager();
        var am = sm.gameObject.AddComponent<AchievementManager>();
        var so = new SerializedObject(am);
        var arr = so.FindProperty("achievements");
        var data = new (string id, string title, string desc, int type, int goal)[]
        {
            ("streak3", "On a roll", "3 perfect arepas in a row", 0, 3),
            ("streak10", "Grill master", "10 perfect arepas in a row", 0, 10),
            ("level1", "First level", "Win a level", 1, 1),
            ("flawless", "Flawless", "Win a level without losing lives", 2, 1),
        };
        arr.arraySize = data.Length;
        for (int i = 0; i < data.Length; i++)
        {
            var el = arr.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("id").stringValue = data[i].id;
            el.FindPropertyRelative("title").stringValue = data[i].title;
            el.FindPropertyRelative("description").stringValue = data[i].desc;
            el.FindPropertyRelative("type").enumValueIndex = data[i].type;
            el.FindPropertyRelative("goal").intValue = data[i].goal;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        sm.gameObject.AddComponent<DemoAchievements>();
        Save(sm.gameObject);
    }

    static void Ex41()
    {
        Scene();
        var f = Sprite("PooledFruit", "Orange", Vector3.zero, 0.38f);
        f.AddComponent<CircleCollider2D>();
        f.AddComponent<Rigidbody2D>();
        f.AddComponent<PooledFruit>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(f, PRE + "PooledFruit.prefab");
        UnityEngine.Object.DestroyImmediate(f);
        var sp = new GameObject("PooledSpawner");
        sp.transform.position = new Vector3(0, 6, 0);
        var ps = sp.AddComponent<PooledSpawner>();
        Assign(ps, "prefab", prefab.GetComponent<PooledFruit>());
        SetFloat(ps, "interval", 0.3f);
        sp.AddComponent<DemoPool>();
        Save(sp);
    }

    static void Ex45()
    {
        Scene();
        Sprite("Arepa", "GoldenArepa", new Vector3(0, 1.0f, 0), 0.35f);
        var go = new GameObject("Analytics (demo)");
        go.AddComponent<DemoAnalytics>();
        Save(go);
    }

    // ------------------------------------------------------------- utilities
    static string Folder()
    {
        string f = $"{R}/Exercises/{current.folder}";
        Directory.CreateDirectory(f);
        return f;
    }

    static string currentPath;

    static void Scene(Color? background = null, string name = null)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var c = new GameObject("Main Camera") { tag = "MainCamera" };
        cam = c.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = background ?? BACKGROUND;
        c.transform.position = new Vector3(0, 0, -10);
        c.AddComponent<AudioListener>();
        var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;

        var p = new GameObject("Exercise panel").AddComponent<ExercisePanel>();
        p.number = current.number; p.title = current.title;
        p.instructions = current.instructions; p.scripts = current.scripts;

        currentPath = $"{Folder()}/{name ?? $"Ex{current.number:00}"}.unity";
        canvas = null;
    }

    static void Save(GameObject selection)
    {
        var scene = SceneManager.GetActiveScene();
        EditorSceneManager.SaveScene(scene, currentPath);
        scenes.Add(currentPath);
        if (selection != null) Selection.activeGameObject = selection;
    }

    static GameObject Sprite(string name, string sprite, Vector3 pos, float scale)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>(SPR + sprite + ".png");
        if (sr.sprite == null) throw new Exception("Missing sprite " + sprite);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * scale;
        return go;
    }

    static void Floor()
    {
        var f = Sprite("Floor", "Square", new Vector3(0, -4.6f, 0), 1f);
        f.transform.localScale = new Vector3(6f, 0.4f, 1);
        f.GetComponent<SpriteRenderer>().color = EARTH;
        f.AddComponent<BoxCollider2D>();
    }

    static void Walls()
    {
        var w = new GameObject("Walls");
        void Wall(Vector2 pos, Vector2 size)
        {
            var b = w.AddComponent<BoxCollider2D>();
            b.offset = pos; b.size = size;
        }
        Wall(new Vector2(-3.4f, 0), new Vector2(0.5f, 12));
        Wall(new Vector2(3.4f, 0), new Vector2(0.5f, 12));
        Wall(new Vector2(0, 5.3f), new Vector2(8, 0.5f));
        Wall(new Vector2(0, -5.3f), new Vector2(8, 0.5f));
    }

    static GameObject Fruit(string sprite, Vector3 pos, float scale, bool withBounds)
    {
        var f = Sprite("Fruit" + sprite, sprite, pos, scale);
        f.tag = "Fruit";
        f.AddComponent<CircleCollider2D>();
        f.AddComponent<Rigidbody2D>();
        if (withBounds) f.AddComponent<FruitBounds>();
        return f;
    }

    static GameObject FruitPrefab(string sprite)
    {
        string path = PRE + "Fruit" + sprite + ".prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;
        var f = Fruit(sprite, Vector3.zero, sprite == "GoldenArepa" ? 0.22f : 0.38f, true);
        var prefab = PrefabUtility.SaveAsPrefabAsset(f, path);
        UnityEngine.Object.DestroyImmediate(f);
        return prefab;
    }

    static ParticleSystem SparksPrefab()
    {
        string path = PRE + "Sparks.prefab";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(MAT + "Sparks.mat");
        if (mat == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            mat = new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            AssetDatabase.CreateAsset(mat, MAT + "Sparks.mat");
        }
        var go = new GameObject("Sparks");
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = false; main.duration = 0.5f; main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.26f);
        main.startColor = new ParticleSystem.MinMaxGradient(YELLOW, new Color(1f, 0.65f, 0.15f));
        main.gravityModifier = 0.6f;
        main.stopAction = ParticleSystemStopAction.Destroy;
        var em = ps.emission; em.rateOverTime = 0; em.SetBursts(new[] { new ParticleSystem.Burst(0f, 40) });
        var sh2 = ps.shape; sh2.shapeType = ParticleSystemShapeType.Circle; sh2.radius = 0.5f;
        var rend = go.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = mat; rend.sortingOrder = 10;
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<ParticleSystem>();
    }

    static void Assign(UnityEngine.Object obj, string field, UnityEngine.Object value)
    {
        var so = new SerializedObject(obj);
        var prop = so.FindProperty(field) ?? throw new Exception($"{obj.GetType().Name} has no field {field}");
        prop.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetFloat(UnityEngine.Object obj, string field, float value)
    {
        var so = new SerializedObject(obj);
        var prop = so.FindProperty(field) ?? throw new Exception($"{obj.GetType().Name} has no field {field}");
        prop.floatValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Canvas canvas;

    static Canvas GetCanvas()
    {
        if (canvas != null) return canvas;
        var go = new GameObject("Canvas", typeof(RectTransform));
        canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1080, 1920); cs.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    static TextMeshProUGUI Text(string text, Vector2 pos, float size, Color color, Transform parent = null)
    {
        var go = new GameObject("Text " + text, typeof(RectTransform));
        go.transform.SetParent(parent != null ? parent : GetCanvas().transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1000, size * 1.3f);
        rt.anchoredPosition = pos;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }
}
