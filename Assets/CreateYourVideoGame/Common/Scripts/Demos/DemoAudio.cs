using UnityEngine;

// Exercise 28: generates a short sound in code to test AudioManager.PlaySfx
// without having to import audio files.
public class DemoAudio : MonoBehaviour
{
    AudioClip pop;

    void Start()
    {
        const int frequency = 44100;
        int samples = frequency / 8;
        pop = AudioClip.Create("Pop", samples, 1, frequency, false);
        var data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / frequency;
            float pitch = Mathf.Lerp(880f, 440f, (float)i / samples);
            data[i] = Mathf.Sin(2f * Mathf.PI * pitch * t) * (1f - (float)i / samples) * 0.5f;
        }
        pop.SetData(data, 0);
    }

    void OnGUI()
    {
        DemoGui.Area(() =>
        {
            if (DemoGui.Button("Play sound effect (with pitch variation)"))
                AudioManager.Instance.PlaySfx(pop);
            DemoGui.Label("The volumes need an Audio Mixer: follow the steps in exercise 28.");
        }, 0.62f);
    }
}
