using UnityEngine;
using UnityEngine.InputSystem;

public class RelativeDrag : MonoBehaviour
{
    [SerializeField] float limitX = 2.2f;
    [SerializeField] float sensitivity = 1f;

    Camera cam;
    Vector3 previousFinger;  // finger position in the previous frame (world)

    void Start() { cam = Camera.main; }

    void Update()
    {
        var p = Pointer.current;
        if (p == null) return;

        Vector3 finger = cam.ScreenToWorldPoint(p.position.ReadValue());

        if (p.press.wasPressedThisFrame)
        {
            previousFinger = finger;  // the drag starts: we only store it
        }
        else if (p.press.isPressed)
        {
            float delta = (finger.x - previousFinger.x) * sensitivity;
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + delta, -limitX, limitX);
            transform.position = pos;
            previousFinger = finger;
        }
    }
}
