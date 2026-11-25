using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countdownText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float matchDuration = 60f;

    public event Action OnFinished;
    float remaining;
    bool running;

    void Start() { StartCoroutine(Countdown()); }

    IEnumerator Countdown()
    {
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f); // ignores timeScale
        }
        countdownText.text = "Go!";
        yield return new WaitForSecondsRealtime(0.6f);
        countdownText.text = "";

        remaining = matchDuration;
        running = true;
    }

    void Update()
    {
        if (!running) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            running = false;
            OnFinished?.Invoke();
        }
        int total = Mathf.CeilToInt(remaining);
        timerText.text = $"{total / 60}:{total % 60:00}";
    }
}
