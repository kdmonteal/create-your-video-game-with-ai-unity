using System.Collections;
using UnityEngine;

public class Bounce : MonoBehaviour
{
    [SerializeField] float intensity = 0.25f;
    [SerializeField] float duration = 0.25f;
    [SerializeField] AnimationCurve shape = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.3f, -1f),
        new Keyframe(0.7f, 0.5f), new Keyframe(1f, 0f));

    Vector3 baseScale;
    Coroutine current;

    void Awake() { baseScale = transform.localScale; }

    public void Hit()
    {
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            float k = shape.Evaluate(t) * intensity;
            // If it squashes in Y (negative k), it widens in X
            transform.localScale = new Vector3(baseScale.x * (1f - k),
                                               baseScale.y * (1f + k),
                                               baseScale.z);
            yield return null;
        }
        transform.localScale = baseScale;
        current = null;
    }
}
