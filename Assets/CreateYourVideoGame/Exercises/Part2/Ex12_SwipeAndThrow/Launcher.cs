using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Launcher : MonoBehaviour
{
    [SerializeField] float multiplier = 0.6f;
    [SerializeField] float maxForce = 12f;
    [SerializeField] float minDistance = 0.3f; // in world units

    Rigidbody2D rb;
    Camera cam;
    Vector2 start;
    float startTime;
    bool launched;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void Update()
    {
        var p = Pointer.current;
        if (launched || p == null) return;

        Vector2 finger = cam.ScreenToWorldPoint(p.position.ReadValue());

        if (p.press.wasPressedThisFrame)
        {
            start = finger;
            startTime = Time.time;
        }
        else if (p.press.wasReleasedThisFrame)
        {
            Vector2 swipe = finger - start;
            if (swipe.magnitude < minDistance) return; // it was a tap

            float duration = Mathf.Max(Time.time - startTime, 0.05f);
            float force = swipe.magnitude / duration * multiplier;
            force = Mathf.Min(force, maxForce);

            rb.AddForce(swipe.normalized * force, ForceMode2D.Impulse);
            launched = true;
        }
    }
}
