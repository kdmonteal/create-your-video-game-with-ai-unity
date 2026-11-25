using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DraggableFruit : MonoBehaviour
{
    [SerializeField] string type;
    [SerializeField] LayerMask fruitLayer;
    [SerializeField] LayerMask crateLayer;

    static DraggableFruit dragging; // only one fruit at a time
    Vector3 origin, offset;
    Camera cam;
    bool placed;

    void Start() { cam = Camera.main; origin = transform.position; }

    void Update()
    {
        var p = Pointer.current;
        if (p == null || placed) return;
        Vector2 finger = cam.ScreenToWorldPoint(p.position.ReadValue());

        if (p.press.wasPressedThisFrame && dragging == null)
        {
            var touched = Physics2D.OverlapPoint(finger, fruitLayer);
            if (touched != null && touched.gameObject == gameObject)
            {
                dragging = this;
                offset = transform.position - (Vector3)finger;
            }
        }
        else if (dragging == this && p.press.isPressed)
        {
            transform.position = (Vector3)finger + offset;
        }
        else if (dragging == this && p.press.wasReleasedThisFrame)
        {
            dragging = null;
            var col = Physics2D.OverlapPoint(transform.position, crateLayer);
            var crate = col != null ? col.GetComponent<Crate>() : null;

            if (crate != null && crate.type == type)
            {
                placed = true;
                transform.position = crate.transform.position;
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.Add(1);
            }
            else
            {
                StartCoroutine(ReturnHome());
            }
        }
    }

    IEnumerator ReturnHome()
    {
        Vector3 from = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime * 5f)
        {
            transform.position = Vector3.Lerp(from, origin, t);
            yield return null;
        }
        transform.position = origin;
    }
}
