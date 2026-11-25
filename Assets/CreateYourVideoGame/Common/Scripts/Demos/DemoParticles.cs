using UnityEngine;

// Exercise 26: launches sparks where the arepa is on every tap
public class DemoParticles : MonoBehaviour
{
    void Update()
    {
        if (DemoGui.Tapped()) Effects.Instance.Sparks(transform.position);
    }
}
