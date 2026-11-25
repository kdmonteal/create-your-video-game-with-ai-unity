using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    [SerializeField] LevelData[] levels;
    [SerializeField] int currentIndex = 0;

    public LevelData Current => levels[currentIndex];
    public bool HasNext => currentIndex < levels.Length - 1;

    void Awake() { Instance = this; }

    public void Advance() { if (HasNext) currentIndex++; }
}
