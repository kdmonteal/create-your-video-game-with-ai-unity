using UnityEngine;

public class FruitBounds : MonoBehaviour
{
    [SerializeField] float limitY = -6f;

    void Update()
    {
        // If it falls below the screen, it disappears
        if (transform.position.y < limitY)
            Destroy(gameObject);
    }
}
