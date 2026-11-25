using System.Collections;
using UnityEngine;

public class ImpactFX : MonoBehaviour
{
    public static ImpactFX Instance { get; private set; }
    Vector3 basePos;
    bool inHitStop;
    Coroutine shake;

    void Awake() { Instance = this; basePos = transform.localPosition; }

    public void Shake(float intensity, float duration)
    {
        // Restart only the shake; a hit stop in progress is left alone
        if (shake != null) StopCoroutine(shake);
        transform.localPosition = basePos;
        shake = StartCoroutine(ShakeRoutine(intensity, duration));
    }

    IEnumerator ShakeRoutine(float intensity, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float strength = intensity * (1f - t / duration); // fades out
            Vector3 offset = Random.insideUnitCircle * strength;
            transform.localPosition = basePos + offset;
            yield return null;
        }
        transform.localPosition = basePos;
    }

    public void HitStop(float duration)
    {
        if (!inHitStop) StartCoroutine(HitStopRoutine(duration));
    }

    IEnumerator HitStopRoutine(float duration)
    {
        inHitStop = true;
        float previous = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = previous;
        inHitStop = false;
    }
}
