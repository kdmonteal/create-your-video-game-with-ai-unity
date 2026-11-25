using UnityEngine;
using UnityEngine.Events;

// Calls an exercise function every time you tap the screen or press Space.
// The function is chosen in the Inspector, in the "On Tap" list.
public class DemoActionOnTap : MonoBehaviour
{
    public UnityEvent onTap = new UnityEvent();

    void Update()
    {
        if (DemoGui.Tapped()) onTap.Invoke();
    }
}
