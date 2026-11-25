using UnityEngine;

// Exercise 27: compares a hit without juice with one with shake and pause
public class DemoImpacts : MonoBehaviour
{
    [SerializeField] Bounce arepa;

    void OnGUI()
    {
        DemoGui.Area(() =>
        {
            if (DemoGui.Button("Soft hit (short shake)"))
            {
                ImpactFX.Instance.Shake(0.12f, 0.15f);
                if (arepa) arepa.Hit();
            }
            if (DemoGui.Button("Perfect hit (shake + pause)"))
            {
                ImpactFX.Instance.HitStop(0.08f);
                ImpactFX.Instance.Shake(0.35f, 0.3f);
                if (arepa) arepa.Hit();
            }
        }, 0.62f);
    }
}
