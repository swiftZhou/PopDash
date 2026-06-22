using System;
using System.Collections;
using UnityEngine;

#if UNITY_PURCHASING
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif

namespace PopDash
{
    /// <summary>
    /// Remove-ads non-consumable IAP. Requires com.unity.purchasing package (UNITY_PURCHASING define).
    /// </summary>
    public class IAPManager : MonoBehaviour
#if UNITY_PURCHASING
        , IDetailedStoreListener
#endif
    {
        public static IAPManager Instance { get; private set; }

        public event Action OnRemoveAdsPurchased;
        public event Action OnPurchaseFlowStarted;
        public event Action OnPurchaseFlowSucceeded;
        public event Action<string> OnPurchaseFlowFailed;

        /// <summary>True when the store finished initializing and purchases can be attempted.</summary>
        public bool IsInitialized { get; private set; }

        public bool IsPurchaseInProgress { get; private set; }

#if UNITY_PURCHASING
        private IStoreController _storeController;
        private IExtensionProvider _extensionProvider;
        private bool _pendingBuyRequest;
        private bool _isInitializing;
        private Coroutine _waitForStoreRoutine;
        private string _lastInitFailureMessage;
#endif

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
#if UNITY_PURCHASING
            if (MonetizationSettings.HasRemovedAds)
            {
                IsInitialized = true;
                return;
            }

            InitializeStore();
#else
            Debug.Log("[IAPManager] Unity IAP package not installed. Add com.unity.purchasing via Package Manager.");
#endif
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

#if UNITY_PURCHASING
            if (_waitForStoreRoutine != null)
            {
                StopCoroutine(_waitForStoreRoutine);
                _waitForStoreRoutine = null;
            }
#endif
        }

        public void BuyRemoveAds()
        {
            if (MonetizationSettings.HasRemovedAds || IsPurchaseInProgress)
                return;

#if UNITY_PURCHASING
            _pendingBuyRequest = true;
            BeginPurchaseFlowUi();

            if (IsInitialized && _storeController != null)
            {
                TryInitiatePurchase();
                return;
            }

            if (_waitForStoreRoutine != null)
                StopCoroutine(_waitForStoreRoutine);

            _waitForStoreRoutine = StartCoroutine(WaitForStoreThenPurchase());
#else
            BeginPurchaseFlowUi();
            FailPurchaseFlow(UITexts.StoreUnavailable);
#endif
        }

        public void RestorePurchases()
        {
            if (MonetizationSettings.HasRemovedAds || IsPurchaseInProgress)
                return;

#if UNITY_PURCHASING
            if (_storeController == null || _extensionProvider == null)
            {
                Debug.LogWarning("[IAPManager] Store not ready — cannot restore.");
                return;
            }

#if UNITY_IOS
            var apple = _extensionProvider.GetExtension<IAppleExtensions>();
            apple.RestoreTransactions((success, error) =>
            {
                if (!success)
                    Debug.LogWarning($"[IAPManager] Restore failed: {error}");
            });
#else
            Debug.LogWarning("[IAPManager] Restore is only supported on iOS.");
#endif
#else
            Debug.Log("[IAPManager] Stub restore — no prior purchase.");
#endif
        }

        /// <summary>Editor menu: apply purchase without going through the store.</summary>
        public void DebugSimulatePurchase()
        {
#if UNITY_EDITOR
            if (MonetizationSettings.HasRemovedAds)
            {
                Debug.Log("[IAPManager] Already purchased.");
                return;
            }

            Debug.Log("[IAPManager] Debug simulate purchase — applying remove ads.");
            ApplyRemoveAds();
#else
            Debug.LogWarning("[IAPManager] DebugSimulatePurchase is Editor-only.");
#endif
        }

        public string GetRemoveAdsPriceString()
        {
#if UNITY_PURCHASING
            if (_storeController == null)
                return UITexts.RemoveAdsPriceFallback;

            var product = _storeController.products.WithID(MonetizationSettings.RemoveAdsProductId);
            if (product != null && product.availableToPurchase && !string.IsNullOrEmpty(product.metadata.localizedPriceString))
                return product.metadata.localizedPriceString;
#endif
            return UITexts.RemoveAdsPriceFallback;
        }

        private void ApplyRemoveAds()
        {
            if (MonetizationSettings.HasRemovedAds)
                return;

            PlayerPrefs.SetInt(MonetizationSettings.RemovedAdsPrefsKey, 1);
            PlayerPrefs.Save();
            AdManager.Instance?.NotifyAdsRemoved();
            OnRemoveAdsPurchased?.Invoke();
        }

        private void BeginPurchaseFlowUi()
        {
            if (IsPurchaseInProgress)
                return;

            IsPurchaseInProgress = true;
            OnPurchaseFlowStarted?.Invoke();
        }

        private void CompletePurchaseFlow(bool success, string errorMessage = null)
        {
#if UNITY_PURCHASING
            _pendingBuyRequest = false;
            _waitForStoreRoutine = null;
#endif
            IsPurchaseInProgress = false;

            if (success)
                OnPurchaseFlowSucceeded?.Invoke();
            else
                OnPurchaseFlowFailed?.Invoke(errorMessage ?? UITexts.PurchaseFailed);
        }

        private void FailPurchaseFlow(string message)
        {
            Debug.LogWarning($"[IAPManager] {message}");
            CompletePurchaseFlow(false, message);
        }

#if UNITY_PURCHASING
        private void InitializeStore()
        {
            if (_isInitializing || IsInitialized)
                return;

            _isInitializing = true;
            _lastInitFailureMessage = null;

            var module = StandardPurchasingModule.Instance();
#if UNITY_EDITOR
            module.useFakeStoreAlways = true;
#endif
            var builder = ConfigurationBuilder.Instance(module);

            var catalog = ProductCatalog.LoadDefaultCatalog();
            if (catalog != null && !catalog.IsEmpty())
            {
                IAPConfigurationHelper.PopulateConfigurationBuilder(ref builder, catalog);
                Debug.Log($"[IAPManager] Loaded IAP catalog ({catalog.allProducts.Count} products).");
            }
            else
            {
                builder.AddProduct(
                    MonetizationSettings.RemoveAdsProductId,
                    ProductType.NonConsumable);
                Debug.Log($"[IAPManager] Using manual product id: {MonetizationSettings.RemoveAdsProductId}");
            }

            Debug.Log($"[IAPManager] Initializing store… bundle={Application.identifier}");
            UnityPurchasing.Initialize(this, builder);
        }

        private IEnumerator WaitForStoreThenPurchase()
        {
            const float maxWaitSeconds = 20f;
            const float pollSeconds = 0.25f;
            float waited = 0f;
            float nextInitAttempt = 0f;

            if (!_isInitializing && !IsInitialized)
                InitializeStore();

            while (waited < maxWaitSeconds && _pendingBuyRequest)
            {
                if (IsInitialized && _storeController != null)
                {
                    _waitForStoreRoutine = null;
                    TryInitiatePurchase();
                    yield break;
                }

                if (!string.IsNullOrEmpty(_lastInitFailureMessage) && waited >= 1f)
                {
                    _waitForStoreRoutine = null;
                    FailPurchaseFlow(_lastInitFailureMessage);
                    yield break;
                }

                if (!IsInitialized && !_isInitializing && waited >= nextInitAttempt)
                {
                    InitializeStore();
                    nextInitAttempt = waited + 3f;
                }

                yield return new WaitForSecondsRealtime(pollSeconds);
                waited += pollSeconds;
            }

            _waitForStoreRoutine = null;

            if (IsInitialized && _storeController != null)
                TryInitiatePurchase();
            else
                FailPurchaseFlow(UITexts.StoreUnavailable);
        }

        private void TryInitiatePurchase()
        {
            if (!_pendingBuyRequest || _storeController == null)
                return;

            var product = _storeController.products.WithID(MonetizationSettings.RemoveAdsProductId);
            if (product == null)
            {
                Debug.LogWarning($"[IAPManager] Product missing from store: {MonetizationSettings.RemoveAdsProductId}");
                FailPurchaseFlow(UITexts.ProductUnavailable);
                return;
            }

            Debug.Log(
                $"[IAPManager] Product '{product.definition.id}' availableToPurchase={product.availableToPurchase}, " +
                $"price={product.metadata.localizedPriceString}, hasReceipt={product.hasReceipt}");

            if (!product.availableToPurchase)
            {
                FailPurchaseFlow(UITexts.ProductUnavailable);
                return;
            }

            _storeController.InitiatePurchase(MonetizationSettings.RemoveAdsProductId);
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _storeController = controller;
            _extensionProvider = extensions;
            _isInitializing = false;
            _lastInitFailureMessage = null;
            IsInitialized = true;

            Debug.Log($"[IAPManager] Store ready. Price: {GetRemoveAdsPriceString()}");

            var product = controller.products.WithID(MonetizationSettings.RemoveAdsProductId);
            if (product != null && product.hasReceipt)
                ApplyRemoveAds();

            if (_pendingBuyRequest)
            {
                if (MonetizationSettings.HasRemovedAds)
                    CompletePurchaseFlow(true);
                else
                    TryInitiatePurchase();
            }
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            HandleInitializeFailed(error, null);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            HandleInitializeFailed(error, message);
        }

        private void HandleInitializeFailed(InitializationFailureReason error, string message)
        {
            _isInitializing = false;
            IsInitialized = false;
            _storeController = null;
            _extensionProvider = null;
            _lastInitFailureMessage = BuildInitFailureMessage(error, message);

            Debug.LogWarning($"[IAPManager] Init failed: {error}" +
                             (string.IsNullOrEmpty(message) ? string.Empty : $" — {message}"));
        }

        private static string BuildInitFailureMessage(InitializationFailureReason error, string detail)
        {
            var baseMessage = error switch
            {
                InitializationFailureReason.AppNotKnown =>
                    "App not found in App Store Connect. Check Bundle ID matches your App record.",
                InitializationFailureReason.PurchasingUnavailable =>
                    "In-App Purchases are disabled on this device.",
                InitializationFailureReason.NoProductsAvailable =>
                    "Remove Ads product not available. Check App Store Connect IAP setup.",
                _ => UITexts.StoreUnavailable
            };

            if (string.IsNullOrEmpty(detail))
                return baseMessage;

            return $"{baseMessage} ({detail})";
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
        {
            if (purchaseEvent.purchasedProduct.definition.id == MonetizationSettings.RemoveAdsProductId)
            {
                ApplyRemoveAds();
                CompletePurchaseFlow(true);
            }

            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            HandlePurchaseFailed(product, failureReason, null);
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            if (failureDescription == null)
            {
                HandlePurchaseFailed(product, PurchaseFailureReason.Unknown, null);
                return;
            }

            HandlePurchaseFailed(product, failureDescription.reason, failureDescription.message);
        }

        private void HandlePurchaseFailed(Product product, PurchaseFailureReason failureReason, string detailMessage)
        {
            var message = failureReason == PurchaseFailureReason.UserCancelled
                ? UITexts.PurchaseCancelled
                : UITexts.PurchaseFailed;

            var productId = product != null ? product.definition.id : "unknown";
            if (!string.IsNullOrEmpty(detailMessage))
                Debug.LogWarning($"[IAPManager] Purchase failed: {productId} — {failureReason} ({detailMessage})");
            else
                Debug.LogWarning($"[IAPManager] Purchase failed: {productId} — {failureReason}");

            CompletePurchaseFlow(false, message);
        }
#endif
    }
}
