using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "My Game/Level")]
public class LevelData : ScriptableObject
{
    public string levelName = "Level 1";
    [Header("Cooking")]
    public float perfectTime = 3f;
    public float perfectMargin = 0.3f;
    public float goodMargin = 0.8f;
    public float burnTime = 5f;
    [Header("Challenge")]
    public int simultaneousArepas = 1;
    public int targetScore = 500;
}
