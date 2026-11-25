using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    RectTransform rect;
    Rect lastArea;

    void Awake() { rect = GetComponent<RectTransform>(); Apply(); }

    void Update()
    {
        if (Screen.safeArea != lastArea) Apply(); // rotation or change
    }

    void Apply()
    {
        lastArea = Screen.safeArea;
        Vector2 min = lastArea.position;
        Vector2 max = lastArea.position + lastArea.size;
        min.x /= Screen.width;  min.y /= Screen.height;
        max.x /= Screen.width;  max.y /= Screen.height;
        rect.anchorMin = min;
        rect.anchorMax = max;
    }
}
