using System;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public enum Type
    {
        PerfectStreak, LevelsWon, LevelWithoutLosingLives
    }

    [Serializable]
    public class Achievement
    {
        public string id, title, description;
        public Type type;
        public int goal;
    }

    public static AchievementManager Instance { get; private set; }
    public event Action<Achievement> OnUnlocked;
    [SerializeField] Achievement[] achievements;

    int streak;
    SaveData D => SaveManager.Instance.Data;

    void Awake() { Instance = this; }

    public void Perfect()
    {
        streak++;
        Check(Type.PerfectStreak, streak);
    }
    public void Miss()     { streak = 0; }

    public void LevelWon(bool noLivesLost)
    {
        Check(Type.LevelsWon, D.maxLevel);
        if (noLivesLost) Check(Type.LevelWithoutLosingLives, 1);
    }

    void Check(Type type, int value)
    {
        foreach (var a in achievements)
        {
            if (a.type != type || value < a.goal) continue;
            if (D.achievements.Contains(a.id)) continue;
            D.achievements.Add(a.id);
            SaveManager.Instance.Save();
            OnUnlocked?.Invoke(a);
        }
    }
}
