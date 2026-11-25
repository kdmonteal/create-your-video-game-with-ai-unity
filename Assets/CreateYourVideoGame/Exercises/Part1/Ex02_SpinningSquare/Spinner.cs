using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float speed = 90f; // degrees per second

    void Update()
    {
        // Rotate a little every frame, around the Z axis
        transform.Rotate(0f, 0f, speed * Time.deltaTime);
    }
}
