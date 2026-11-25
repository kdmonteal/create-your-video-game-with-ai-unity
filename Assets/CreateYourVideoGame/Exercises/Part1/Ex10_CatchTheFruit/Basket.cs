using UnityEngine;
using UnityEngine.InputSystem;

public class Basket : MonoBehaviour
{
    [SerializeField] float limitX = 2.2f;
    [SerializeField] float smoothing = 15f;
    int score;
    Camera cam;

    void Start() { cam = Camera.main; }

    void Update()
    {
        var p = Pointer.current;
        if (p == null || !p.press.isPressed) return;

        // Convert the finger position (pixels) to world coordinates
        Vector2 screenPos = p.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

        float x = Mathf.Clamp(worldPos.x, -limitX, limitX);
        Vector3 target = new Vector3(x, transform.position.y, 0f);
        transform.position = Vector3.Lerp(transform.position, target,
                                          smoothing * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fruit"))
        {
            score++;
            Debug.Log("Score: " + score);
            Destroy(other.gameObject);
        }
    }
}
