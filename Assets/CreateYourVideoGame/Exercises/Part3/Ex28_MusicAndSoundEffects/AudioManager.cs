using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] AudioMixer mixer;
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    void Awake() { Instance = this; }

    public void PlaySfx(AudioClip clip)
    {
        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(clip);
    }

    public void MusicVolume(float value) => SetVolume("MusicVol", value);
    public void SfxVolume(float value)   => SetVolume("SfxVol", value);

    void SetVolume(string parameter, float value)
    {
        // The ear hears on a logarithmic scale: 0..1 → decibels
        float db = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        mixer.SetFloat(parameter, db);
    }
}
