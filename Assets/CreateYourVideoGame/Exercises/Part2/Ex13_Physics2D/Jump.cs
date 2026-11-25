using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Jump : MonoBehaviour
{
    [SerializeField] float jumpForce = 7f;
    Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Update()
    {
        var p = Pointer.current;
        bool tap = p != null && p.press.wasPressedThisFrame;
        bool key = Keyboard.current != null &&
                   Keyboard.current.spaceKey.wasPressedThisFrame;

        if (tap || key)
        {
            // Reset the vertical speed so every jump is the same
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
