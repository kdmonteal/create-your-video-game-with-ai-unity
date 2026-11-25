using UnityEngine;
using UnityEngine.Pool;

public class PooledFruit : MonoBehaviour
{
    public IObjectPool<PooledFruit> Pool { get; set; }
    [SerializeField] float limitY = -6f;
    Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void OnEnable() { if (rb != null) rb.linearVelocity = Vector2.zero; }

    void Update()
    {
        if (transform.position.y < limitY) Pool.Release(this);
    }
}
