using UnityEngine;

public class Effects : MonoBehaviour
{
    public static Effects Instance { get; private set; }
    [SerializeField] ParticleSystem sparksPrefab;

    void Awake() { Instance = this; }

    public void Sparks(Vector3 position)
    {
        // Stop Action = Destroy: it removes itself when it finishes
        Instantiate(sparksPrefab, position, Quaternion.identity);
    }
}
