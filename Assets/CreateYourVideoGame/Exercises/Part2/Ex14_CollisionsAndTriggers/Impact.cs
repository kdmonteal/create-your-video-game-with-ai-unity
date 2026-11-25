using UnityEngine;

public class Impact : MonoBehaviour
{
    [SerializeField] float hardHit = 5f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        float force = collision.relativeVelocity.magnitude;
        Debug.Log($"Hit {collision.gameObject.name}, force {force:F1}");

        if (force > hardHit)
            Debug.Log("Hard hit!"); // later: sound or particles
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fruit"))
            Debug.Log("Entered a fruit");
    }
}
