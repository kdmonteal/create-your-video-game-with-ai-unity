using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class Navigation : MonoBehaviour
{
    public static Navigation Instance { get; private set; }
    [SerializeField] float duration = 0.35f;
    CanvasGroup group;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    public void GoToGame() => StartCoroutine(Change("Game"));
    public void GoToMenu() => StartCoroutine(Change("Menu"));

    IEnumerator Change(string scene)
    {
        group.blocksRaycasts = true;          // nobody touches anything
        yield return Fade(0f, 1f);
        Time.timeScale = 1f;
        yield return SceneManager.LoadSceneAsync(scene);
        yield return Fade(1f, 0f);
        group.blocksRaycasts = false;
    }

    IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
        {
            group.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }
        group.alpha = to;
    }
}
