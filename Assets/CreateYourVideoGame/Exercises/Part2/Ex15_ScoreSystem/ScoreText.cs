using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreText : MonoBehaviour
{
    TextMeshProUGUI label;

    void Awake() { label = GetComponent<TextMeshProUGUI>(); }

    void Start()
    {
        ScoreManager.Instance.OnChanged += Show;
        Show(ScoreManager.Instance.Score);
    }

    void OnDestroy()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnChanged -= Show;
    }

    void Show(int score) { label.text = score.ToString(); }
}
