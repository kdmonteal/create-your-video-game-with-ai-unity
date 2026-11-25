// This script needs the Google Mobile Ads SDK (see exercise 43).
// So the project compiles without the SDK, the code is only enabled when
// you add the ADMOB symbol in Project Settings > Player > Scripting Define Symbols.
#if ADMOB
using UnityEngine;

public class AdPacing : MonoBehaviour
{
    [SerializeField] float minutesBetweenInterstitials = 3f;
    [SerializeField] float graceMinutes = 5f; // at the start of the session

    float lastInterstitial = -9999f;

    public bool CanShowInterstitial()
    {
        float now = Time.realtimeSinceStartup;
        bool graceOver = now > graceMinutes * 60f;
        float wait = minutesBetweenInterstitials * 60f;
        bool waitOver = now - lastInterstitial > wait;
        return graceOver && waitOver;
    }

    public void OnLevelFinished()
    {
        if (!CanShowInterstitial()) return;
        lastInterstitial = Time.realtimeSinceStartup;
        AdManager.Instance.ShowInterstitial();
    }
}
#endif
