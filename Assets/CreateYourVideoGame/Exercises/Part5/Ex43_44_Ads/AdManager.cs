// This script needs the Google Mobile Ads SDK (see exercise 43).
// So the project compiles without the SDK, the code is only enabled when
// you add the ADMOB symbol in Project Settings > Player > Scripting Define Symbols.
#if ADMOB
using System;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    // Google's public TEST IDs (they don't belong to any real game).
    // Replace them with your own AdMob account's IDs only when publishing.
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";

    InterstitialAd interstitial;
    RewardedAd rewarded;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(_ =>
        {
            LoadInterstitial();
            LoadRewarded();
        });
    }

    void LoadInterstitial()
    {
        interstitial?.Destroy();
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null) { Debug.Log(error); return; }
            interstitial = ad;
            ad.OnAdFullScreenContentClosed += LoadInterstitial;
        });
    }

    void LoadRewarded()
    {
        rewarded?.Destroy();
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null) { Debug.Log(error); return; }
            rewarded = ad;
            ad.OnAdFullScreenContentClosed += LoadRewarded;
        });
    }

    public void ShowInterstitial()
    {
        if (interstitial != null && interstitial.CanShowAd())
            interstitial.Show();
    }

    public bool RewardedReady =>
        rewarded != null && rewarded.CanShowAd();

    public void ShowRewarded(Action onEarned)
    {
        if (!RewardedReady) return;
        rewarded.Show(_ => onEarned?.Invoke());
    }
}
#endif
