using System;
using System.Collections;
using UnityEngine;

#if GOOGLE_MOBILE_ADS && UNITY_IOS
using GoogleMobileAds.Api;
#endif

namespace PopDash
{
    /// <summary>
    /// AdMob interstitial + rewarded ads (iOS). Stubs in Editor / when GOOGLE_MOBILE_ADS is undefined.
    /// Add Scripting Define Symbol GOOGLE_MOBILE_ADS after installing Google Mobile Ads SDK.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        [Header("Ad Unit IDs (production — used in Release builds only)")]
        [SerializeField] private string interstitialAdUnitId = MonetizationSettings.InterstitialAdUnitId;
        [SerializeField] private string rewardedAdUnitId = MonetizationSettings.RewardedAdUnitId;

        public bool UsingTestAdUnits => MonetizationSettings.UseGoogleTestAdUnits;

        public bool IsRewardedReady { get; private set; }
        public bool IsInterstitialReady { get; private set; }

        public event Action OnAdsRemoved;

#if GOOGLE_MOBILE_ADS && UNITY_IOS
        private InterstitialAd _interstitialAd;
        private RewardedAd _rewardedAd;
#endif

        private Action _pendingRewardCallback;
        private Action _pendingInterstitialClosed;
        private Coroutine _showInterstitialRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
#if GOOGLE_MOBILE_ADS && UNITY_IOS
            StartCoroutine(InitializeAdsAfterAtt());
#else
            Debug.Log("[AdManager] AdMob stub active — mock ad UI will show in Play mode. Install Google Mobile Ads SDK + GOOGLE_MOBILE_ADS for real iOS ads.");
#endif
        }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
        private IEnumerator InitializeAdsAfterAtt()
        {
            yield return IosAppTrackingTransparency.RequestIfNeeded();

            Debug.Log($"[AdManager] {MonetizationSettings.ActiveAdModeLabel} | App ID: {MonetizationSettings.ActiveAdMobAppId}");
            MobileAds.Initialize(_ =>
            {
                LoadInterstitial();
                LoadRewardedVideo();
            });
        }
#endif

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (_showInterstitialRoutine != null)
            {
                StopCoroutine(_showInterstitialRoutine);
                _showInterstitialRoutine = null;
            }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
            DestroyInterstitial();
            DestroyRewarded();
#endif
        }

        public void LoadInterstitial()
        {
            if (MonetizationSettings.HasRemovedAds)
            {
                IsInterstitialReady = false;
                return;
            }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
            DestroyInterstitial();
            var unitId = ResolveInterstitialId();
            InterstitialAd.Load(unitId, BuildRequest(), (ad, error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"[AdManager] Interstitial load failed: {error}");
                    IsInterstitialReady = false;
                    return;
                }

                _interstitialAd = ad;
                IsInterstitialReady = true;
                RegisterInterstitialEvents(ad);
                Debug.Log($"[AdManager] Interstitial loaded ({MonetizationSettings.ActiveAdModeLabel})");
            });
#else
            IsInterstitialReady = true;
#endif
        }

        public void LoadRewardedVideo()
        {
            if (MonetizationSettings.HasRemovedAds)
            {
                IsRewardedReady = false;
                return;
            }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
            DestroyRewarded();
            var unitId = ResolveRewardedId();
            RewardedAd.Load(unitId, BuildRequest(), (ad, error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"[AdManager] Rewarded load failed: {error}");
                    IsRewardedReady = false;
                    return;
                }

                _rewardedAd = ad;
                IsRewardedReady = true;
                RegisterRewardedEvents(ad);
                Debug.Log($"[AdManager] Rewarded loaded ({MonetizationSettings.ActiveAdModeLabel})");
            });
#else
            IsRewardedReady = true;
#endif
        }

        public void ShowInterstitial(Action onClosed = null, Action onFailed = null)
        {
            if (PlayerPrefs.GetInt(MonetizationSettings.RemovedAdsPrefsKey, 0) == 1
                || MonetizationSettings.HasRemovedAds)
            {
                onClosed?.Invoke();
                return;
            }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
            if (_showInterstitialRoutine != null)
                StopCoroutine(_showInterstitialRoutine);

            _showInterstitialRoutine = StartCoroutine(ShowInterstitialWhenReady(onClosed, onFailed));
#else
            if (AdMockOverlay.IsStubMode && AdMockOverlay.Instance != null)
            {
                AdMockOverlay.Instance.ShowInterstitial(onClosed);
                return;
            }

            Debug.Log("[AdManager] Stub interstitial shown.");
            onClosed?.Invoke();
#if UNITY_IOS
            LoadInterstitial();
#endif
#endif
        }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
        private IEnumerator ShowInterstitialWhenReady(Action onClosed, Action onFailed)
        {
            if (TryShowLoadedInterstitial(onClosed))
            {
                _showInterstitialRoutine = null;
                yield break;
            }

            LoadInterstitial();

            const float maxWaitSeconds = 2f;
            const float pollSeconds = 0.25f;
            float waited = 0f;
            float nextReloadAt = 2f;

            while (waited < maxWaitSeconds)
            {
                yield return new WaitForSecondsRealtime(pollSeconds);
                waited += pollSeconds;

                if (TryShowLoadedInterstitial(onClosed))
                {
                    _showInterstitialRoutine = null;
                    yield break;
                }

                if (waited >= nextReloadAt)
                {
                    LoadInterstitial();
                    nextReloadAt += 2f;
                }
            }

            _showInterstitialRoutine = null;
            Debug.LogWarning("[AdManager] Interstitial not ready — staying on Game Over.");
            onFailed?.Invoke();
        }

        private bool TryShowLoadedInterstitial(Action onClosed)
        {
            if (_interstitialAd == null || !_interstitialAd.CanShowAd())
                return false;

            _pendingInterstitialClosed = onClosed;
            _interstitialAd.Show();
            return true;
        }
#endif

        public void ShowRewardedVideo(Action onUserEarnedReward = null)
        {
            if (PlayerPrefs.GetInt(MonetizationSettings.RemovedAdsPrefsKey, 0) == 1
                || MonetizationSettings.HasRemovedAds)
            {
                onUserEarnedReward?.Invoke();
                GameManager.Instance?.RevivePlayer();
                return;
            }

            _pendingRewardCallback = onUserEarnedReward;

#if GOOGLE_MOBILE_ADS && UNITY_IOS
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                _rewardedAd.Show(_ => OnUserEarnedReward());
                return;
            }

            Debug.LogWarning("[AdManager] Rewarded ad not ready.");
            _pendingRewardCallback = null;
#else
            if (AdMockOverlay.IsStubMode && AdMockOverlay.Instance != null)
            {
                AdMockOverlay.Instance.ShowRewarded(OnUserEarnedReward);
                return;
            }

            Debug.Log("[AdManager] Stub rewarded ad — granting revive.");
            OnUserEarnedReward();
#endif
        }

        public void NotifyAdsRemoved()
        {
            IsInterstitialReady = false;
            IsRewardedReady = false;
#if GOOGLE_MOBILE_ADS && UNITY_IOS
            DestroyInterstitial();
            DestroyRewarded();
#endif
            OnAdsRemoved?.Invoke();
        }

        private void OnUserEarnedReward()
        {
            var callback = _pendingRewardCallback;
            _pendingRewardCallback = null;
            callback?.Invoke();
            GameManager.Instance?.RevivePlayer();
        }

        private string ResolveInterstitialId()
        {
            if (MonetizationSettings.UseGoogleTestAdUnits)
                return MonetizationSettings.TestInterstitialAdUnitId;

            return string.IsNullOrEmpty(interstitialAdUnitId)
                ? MonetizationSettings.InterstitialAdUnitId
                : interstitialAdUnitId;
        }

        private string ResolveRewardedId()
        {
            if (MonetizationSettings.UseGoogleTestAdUnits)
                return MonetizationSettings.TestRewardedAdUnitId;

            return string.IsNullOrEmpty(rewardedAdUnitId)
                ? MonetizationSettings.RewardedAdUnitId
                : rewardedAdUnitId;
        }

#if GOOGLE_MOBILE_ADS && UNITY_IOS
        private static AdRequest BuildRequest() => new AdRequest();

        private void RegisterInterstitialEvents(InterstitialAd ad)
        {
            ad.OnAdFullScreenContentClosed += () =>
            {
                IsInterstitialReady = false;
                var closed = _pendingInterstitialClosed;
                _pendingInterstitialClosed = null;
                closed?.Invoke();
                LoadInterstitial();
            };
            ad.OnAdFullScreenContentFailed += _ =>
            {
                IsInterstitialReady = false;
                var closed = _pendingInterstitialClosed;
                _pendingInterstitialClosed = null;
                closed?.Invoke();
                LoadInterstitial();
            };
        }

        private void RegisterRewardedEvents(RewardedAd ad)
        {
            ad.OnAdFullScreenContentClosed += () =>
            {
                IsRewardedReady = false;
                _pendingRewardCallback = null;
                LoadRewardedVideo();
            };
            ad.OnAdFullScreenContentFailed += _ =>
            {
                IsRewardedReady = false;
                _pendingRewardCallback = null;
                LoadRewardedVideo();
            };
        }

        private void DestroyInterstitial()
        {
            if (_interstitialAd == null)
                return;

            _interstitialAd.Destroy();
            _interstitialAd = null;
            IsInterstitialReady = false;
        }

        private void DestroyRewarded()
        {
            if (_rewardedAd == null)
                return;

            _rewardedAd.Destroy();
            _rewardedAd = null;
            IsRewardedReady = false;
        }
#endif
    }
}
