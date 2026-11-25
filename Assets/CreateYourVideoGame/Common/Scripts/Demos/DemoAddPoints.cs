using UnityEngine;

// Exercise 15: adds points with a tap to see how the text updates
public class DemoAddPoints : MonoBehaviour
{
    [SerializeField] int pointsPerTap = 10;

    void Update()
    {
        if (DemoGui.Tapped()) ScoreManager.Instance.Add(pointsPerTap);
    }

    void OnGUI()
    {
        DemoGui.Area(() =>
        {
            if (DemoGui.Button("Reset score")) ScoreManager.Instance.ResetScore();
        }, 0.72f);
    }
}
