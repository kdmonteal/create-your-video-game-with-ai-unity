using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int maxLevel = 0;
    public int coins = 0;
    public int highScore = 0;
    public float musicVolume = 0.8f;
    public float sfxVolume = 0.8f;
    public List<string> skins = new List<string> { "classic" };
    public string currentSkin = "classic";
    // Fields added in exercise 38 (achievements and high scores)
    public List<string> achievements = new List<string>();
    public int bestPerfectStreak = 0;
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    public SaveData Data { get; private set; }

    string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Save()
    {
        File.WriteAllText(SavePath, JsonUtility.ToJson(Data));
    }

    void Load()
    {
        try
        {
            Data = File.Exists(SavePath)
                ? JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath))
                : new SaveData();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Corrupted save, starting over: " + e.Message);
            Data = new SaveData();
        }
        if (Data == null) Data = new SaveData();
    }

    public void DeleteSave()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
        Data = new SaveData();
    }

    // On mobile, the system can close the app without warning
    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() { Save(); }
}
