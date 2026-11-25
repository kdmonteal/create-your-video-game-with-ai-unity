using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class ArepaCooking : MonoBehaviour
{
    [Header("Times (seconds)")]
    [SerializeField] float perfectTime = 3f;      // ideal moment
    [SerializeField] float perfectMargin = 0.3f;  // ± for "Perfect!"
    [SerializeField] float goodMargin = 0.8f;     // ± for "Good"
    [SerializeField] float burnTime = 5f;
    [SerializeField] float flipDuration = 0.3f;

    [Header("Colors")]
    [SerializeField] Color rawColor = new Color(0.96f, 0.91f, 0.76f);
    [SerializeField] Color goldenColor = new Color(0.86f, 0.60f, 0.26f);
    [SerializeField] Color burntColor = new Color(0.25f, 0.15f, 0.10f);

    SpriteRenderer sr;
    float cookTime;    // seconds since this side started
    bool flipping;     // blocks taps during the animation

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        if (flipping) return;

        cookTime += Time.deltaTime;             // 1. the clock
        sr.color = ColorForTime(cookTime);      // 2. the color

        bool tapped = Pointer.current != null &&
                      Pointer.current.press.wasPressedThisFrame;
        if (tapped || cookTime >= burnTime)
            StartCoroutine(Flip(Rate(cookTime)));
    }

    Color ColorForTime(float t)
    {
        if (t <= perfectTime)
            return Color.Lerp(rawColor, goldenColor, t / perfectTime);
        float progress = (t - perfectTime) / (burnTime - perfectTime);
        return Color.Lerp(goldenColor, burntColor, progress);
    }

    // 3. The rating: distance to the ideal moment, never ==
    string Rate(float t)
    {
        if (t >= burnTime) return "Burnt";
        float difference = Mathf.Abs(t - perfectTime);
        if (difference <= perfectMargin) return "Perfect!";
        if (difference <= goodMargin) return "Good";
        return t < perfectTime ? "Raw" : "Overdone";
    }

    // 4. The flip: the Y scale goes from 1 to -1 and back to 1
    IEnumerator Flip(string result)
    {
        flipping = true;
        Debug.Log(result);

        Vector3 scale = transform.localScale;
        float t = 0f;
        while (t < flipDuration)
        {
            t += Time.deltaTime;
            float turn = Mathf.Cos(t / flipDuration * Mathf.PI * 2f);
            transform.localScale =
                new Vector3(scale.x, scale.y * turn, scale.z);
            yield return null; // wait for the next frame
        }
        transform.localScale = scale;

        cookTime = 0f;     // the other side starts
        flipping = false;
    }
}
