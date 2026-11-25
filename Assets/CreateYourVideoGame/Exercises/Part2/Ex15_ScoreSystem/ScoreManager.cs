using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public event Action<int> OnChanged;   // sends the new score

    public int Score { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Add(int amount)
    {
        Score += amount;
        OnChanged?.Invoke(Score);
    }

    public void ResetScore()
    {
        Score = 0;
        OnChanged?.Invoke(Score);
    }
}
