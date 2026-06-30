using System;
using System.Collections.Generic;
using Client.RemoteConfig;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data.Shop;
using Client.Scripts.Game;
using Client.Scripts.Game.Loadings;
using Client.Scripts.Windows.Splashes;
using Client.Store;
using Client.UI.Buttons;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Audio;
using Severex.Core.Purchasing.API;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using Severex.RemoteConfig;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class ShopService : IDisposable
	{
		private readonly WindowsManager _windowsManager;
		private readonly UserDataService _userDataService;
		private readonly SubscriptionService _subscriptionService;
		private readonly IapController _iapController;
		private readonly DefaultHintCurrencyManager _defaultHintCurrencyManager;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;
		private readonly AudioManager _audioManager;

		private int _freeHintIntervalMinutes;
		private string _placement;
		private bool _isOpened;
		private bool _isBuyingInProgress;
		public bool IsFreeHintAvailable { get; private set; }
		public bool IsNoAds => _iapController.IsNoAds;

		public DateTime FreeHintLastAcceptDate { get; private set; }
		public event Action<bool> OnChangeFreeHint;
		public event Action<TimeSpan> OnTimerUpdated;
		public event Action<bool> OnChangedNoAds;
		public event Action<bool> OnChangeSubscription;
		public event Action Destroyed;

		public ShopService(WindowsManager windowsManager,
						   UserDataService userDataService, SubscriptionService subscriptionService,
						   IapController iapController,
						   DefaultHintCurrencyManager defaultHintCurrencyManager,
						   WindowsAnalyticsService windowsAnalyticsService,
						   AudioManager audioManager)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
			_subscriptionService = subscriptionService;
			_iapController = iapController;
			_defaultHintCurrencyManager = defaultHintCurrencyManager;
			_audioManager = audioManager;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void LoadData()
		{
			_freeHintIntervalMinutes = RemoteConfigManager.GetInt(RemoteKey.freeHintInterval);

			FreeHintLastAcceptDate = DateTimeOffset.FromUnixTimeMilliseconds(_userDataService.UserData.TimeGiveFreeHint)
												   .LocalDateTime;

			IsFreeHintAvailable = DateTime.Now >= FreeHintLastAcceptDate;
		}

		public void AddListeners()
		{
			MainTimer.EveryRealtimeSecondTime += CheckFreeHint;
			RemoteConfigManager.OnFetchComplete += OnRemoteFetchComplete;
			_iapController.OnNoAdsChanged += ChangedNoAds;
			_iapController.OnSubscriptionChanged += ChangeSubscription;
		}

		private void CheckFreeHint()
		{
			if (IsFreeHintAvailable) return;
			var timeLeft = FreeHintLastAcceptDate - DateTime.Now;

			if (timeLeft > TimeSpan.Zero) return;

			IsFreeHintAvailable = true;
			OnChangeFreeHint?.Invoke(IsFreeHintAvailable);
		}

		private void ChangedNoAds(bool isNoAds) => OnChangedNoAds?.Invoke(isNoAds);
		private void ChangeSubscription(bool isSubscribed) => OnChangeSubscription?.Invoke(isSubscribed);
		public string GetNoAdsPrice()=> _iapController.GetPriceString(GameConstants.Products.RemoveAdsKey);

		private void OnRemoteFetchComplete(bool success)
		{
			if (success) _freeHintIntervalMinutes = RemoteConfigManager.GetInt(RemoteKey.freeHintInterval);
		}

		public void OpenShopWindow(string placement)
		{
			if (_isOpened) return;

			_isOpened = true;
			_placement = placement;
			DDebug.Log($"[ShopService] OnAds {IsNoAds} and Subscription {_subscriptionService.IsActiveSubscription}");
			var shopPopover = _windowsManager.GetWindow<ShopPopover>();

			var expertData = new ExpertPassShopData
			{
				IsBought = _subscriptionService.IsActiveSubscription,
				Count = 20
			};

			var purchaseInfo = new List<PurchaseInfoData>
			{
				GetRemoveAdsInfo()
			};

			purchaseInfo.AddRange(GetAllHintsPacks());

			shopPopover.SetNoAdsButtonActive(_iapController.IsNoAds);
			shopPopover.SetExpertPassButtonActive(_subscriptionService.IsActiveSubscription);

			shopPopover.OnExpertPassClicked += OpenExpertPass;
			shopPopover.OnPurchasePacks += BuyProduct;
			shopPopover.OnGiftClicked += GiveUserFreeHint;
			shopPopover.OnClickAnywhere += PlaySoundClickWithPopup;
			shopPopover.Initialize(IsFreeHintAvailable, expertData, purchaseInfo);

			MainTimer.EveryRealtimeSecondTime += UpdateTimer;
			OnTimerUpdated += shopPopover.FreeHint.SetTimer;
			OnChangeFreeHint += shopPopover.SetFreeHintAvailable;
			OnChangedNoAds += shopPopover.SetNoAdsButtonActive;
			OnChangeSubscription += shopPopover.SetExpertPassButtonActive;

			shopPopover.OnDestroyEvent += HandleShopDestroy;
			shopPopover.CloseButtonClicked += SendCloseAnalyticsAction;

			UpdateTimer();
			_windowsManager.ReplaceCurrent(shopPopover);
			_windowsAnalyticsService.SendShopWindowOpen(placement);

			return;

			void HandleShopDestroy()
			{
				_isOpened = false;
				_placement = null;
				Destroyed?.Invoke();
				MainTimer.EveryRealtimeSecondTime -= UpdateTimer;
				OnTimerUpdated -= shopPopover.FreeHint.SetTimer;
				OnChangeFreeHint -= shopPopover.SetFreeHintAvailable;
				OnChangedNoAds -= shopPopover.SetNoAdsButtonActive;
				OnChangeSubscription -= shopPopover.SetExpertPassButtonActive;
				shopPopover.OnDestroyEvent -= HandleShopDestroy;
				shopPopover.CloseButtonClicked -= SendCloseAnalyticsAction;
				shopPopover = null;
			}
		}

		private void UpdateTimer()
		{
			var timeLeft = FreeHintLastAcceptDate - DateTime.Now;

			if (timeLeft < TimeSpan.Zero) return;
			OnTimerUpdated?.Invoke(timeLeft);
		}

		private void OpenExpertPass()
		{
			_windowsAnalyticsService.SendShopAction(_placement, "subscription", 1);
			_subscriptionService.OpenSubscriptionWindow(_placement);
		}

		public string GetRestoreAllLivesPrice() =>
			_iapController.GetPriceString(GameConstants.Products.RestoreAllLives);

		public void BuyNoAds(string placement)
		{
			if (_isBuyingInProgress) return;
			if (_iapController.IsNoAds) return;

			_isBuyingInProgress = true;
			var sink = GetSinkByProductId(GameConstants.Products.RemoveAdsKey);
			var source = GetSourcesByProductId(GameConstants.Products.RemoveAdsKey);

			if (!NetworkConnectionChecker.IsConnected)
				_windowsAnalyticsService.SendCustomNoConnectionShow(placement, "no_internet");

			_windowsManager.Open<NativeWindowLoadingPopup>();
			_iapController.BuyProduct(GameConstants.Products.RemoveAdsKey, placement, sink,
				source, BoughtProcess);

			return;

			void BoughtProcess(bool success)
			{
				_windowsManager.Close<NativeWindowLoadingPopup>();
				_isBuyingInProgress = false;
			}
		}

		public bool BuyRestoreAllLives(string placement, int livesForRestore, Action<bool> onBought)
		{
			if (_isBuyingInProgress) return false;

			if (livesForRestore <= 0)
			{
				onBought?.Invoke(true);

				return true;
			}

			_isBuyingInProgress = true;
			var sink = GetSinkByProductId(GameConstants.Products.RestoreAllLives);
			var source = GetSourcesByProductId(GameConstants.Products.RestoreAllLives, livesForRestore);

			if (!NetworkConnectionChecker.IsConnected)
				_windowsAnalyticsService.SendCustomNoConnectionShow(placement, "no_internet");

			_windowsManager.Open<NativeWindowLoadingPopup>();
			_iapController.BuyProduct(GameConstants.Products.RestoreAllLives, placement, sink, source, BoughtProcess);

			return true;

			void BoughtProcess(bool success)
			{
				_windowsManager.Close<NativeWindowLoadingPopup>();
				_isBuyingInProgress = false;
				onBought?.Invoke(success);
			}
		}

		private void BuyProduct(string productId)
		{
			if (_isBuyingInProgress) return;
			DDebug.Log($"[ShopService] BuyProduct: {productId}");
			SendShopWindowActionAnalytics(productId);

			var sink = GetSinkByProductId(productId);
			var source = GetSourcesByProductId(productId);
			_isBuyingInProgress = true;

			if (!NetworkConnectionChecker.IsConnected)
				_windowsAnalyticsService.SendCustomNoConnectionShow(NoInternetPlace.Shop, "no_internet");

			_windowsManager.Open<NativeWindowLoadingPopup>();
			_iapController.BuyProduct(productId, _placement, sink, source, BoughtProcess);

			return;

			void BoughtProcess(bool success)
			{
				_windowsManager.Close<NativeWindowLoadingPopup>();
				_isBuyingInProgress = false;
			}
		}

		private void GiveUserFreeHint()
		{
			if (!IsFreeHintAvailable) return;

			var nextGiveTime = DateTime.Now.AddMinutes(_freeHintIntervalMinutes);

			IsFreeHintAvailable = false;

			_userDataService.UserData.TimeGiveFreeHint = ((DateTimeOffset)nextGiveTime).ToUnixTimeMilliseconds();
			FreeHintLastAcceptDate = nextGiveTime;

			_userDataService.SaveUserDataAsync().Forget();

			_defaultHintCurrencyManager.Add(1, GameConstants.Analytics.Params.ShopKey,
				GameConstants.Analytics.ProductIds.ShopFreeHint);

			FreeHintLastAcceptDate = DateTimeOffset
									 .FromUnixTimeMilliseconds(_userDataService.UserData.TimeGiveFreeHint)
									 .LocalDateTime;

			OpenFreeGift();
			UpdateTimer();
			OnChangeFreeHint?.Invoke(IsFreeHintAvailable);

			_windowsAnalyticsService.SendShopAction(_placement, "reward_hint", 1);
			DDebug.Log($"[ShopService] GiveUserFreeHint. Next hint at: {nextGiveTime}");
		}

		private void OpenFreeGift()
		{
			var splash = _windowsManager.GetWindow<GiveShopsGiftSplash>();
			splash.OnPlatSoundSfx += PlaySoundSfx;
			splash.Initialize(1);
			_windowsManager.Open(splash);
		}

		private void PlaySoundSfx()
		{
			_audioManager.Sfx.Play(AudioKeys.shopHint);
		}

		private void PlaySoundClickWithPopup()
		{
			_audioManager.Sfx.Play(AudioKeys.click);
		}

		public void InitShopButton(ButtonWithBadge gameWindowShopButton)
		{
			if (IsFreeHintAvailable) gameWindowShopButton.EnableBadge();
			else gameWindowShopButton.DisableBadge();
		}

		public void Dispose()
		{
			MainTimer.EveryRealtimeSecondTime -= CheckFreeHint;
			RemoteConfigManager.OnFetchComplete -= OnRemoteFetchComplete;
		}

		private PurchaseInfoData GetRemoveAdsInfo()
		{
			var removeAdsInfo = new PurchaseInfoData
			{
				Type = PurchaseType.RemoveAds,
				Title = LockitKey.SETTINGS_NO_ADS.Translate(),
				Price = _iapController.GetPriceString(GameConstants.Products.RemoveAdsKey),
				ProductId = GameConstants.Products.RemoveAdsKey,
				IsActive = !_iapController.IsNoAds
			};

			return removeAdsInfo;
		}

		private List<PurchaseInfoData> GetAllHintsPacks()
		{
			var hintsPacks = new List<PurchaseInfoData>
			{
				new()
				{
					Type = PurchaseType.PacksHints_20,
					Title =
						string.Format(LockitKey.SUBSCRIBE_FROM_SHOP_DESC_3.Translate(), 20),
					Price = _iapController.GetPriceString(GameConstants.Products.HintPacks_20),
					ProductId = GameConstants.Products.HintPacks_20,
					IsActive = true
				},
				new()
				{
					Type = PurchaseType.PacksHints_50,
					Title = string.Format(LockitKey.SUBSCRIBE_FROM_SHOP_DESC_3.Translate(), 50),
					Price = _iapController.GetPriceString(GameConstants.Products.HintPacks_50),
					ProductId = GameConstants.Products.HintPacks_50,
					IsActive = true
				}
			};

			return hintsPacks;
		}

		private void SendShopWindowActionAnalytics(string productId)
		{
			var (action, amount) = WindowsAnalyticsService.SHOP_WINDOW_ACTIONS_AND_AMOUNTS[productId];
			_windowsAnalyticsService.SendShopAction(_placement, action, amount);
		}

		private void SendCloseAnalyticsAction() => _windowsAnalyticsService.SendShopAction(_placement, "close", 0);

		private BuyProductSink GetSinkByProductId(string productId)
		{
			var productInfo = _iapController.GetProductInfo(productId);
			var storeSpecificId = productInfo.ProductDefinition.StoreSpecificId;

			return new BuyProductSink(storeSpecificId, GameConstants.Analytics.Params.MoneyKey);
		}

		private BuyProductSource[] GetSourcesByProductId(string productId, int livesForRestore = 0)
		{
			var productInfo = _iapController.GetProductInfo(productId);
			var storeSpecificId = productInfo.ProductDefinition.StoreSpecificId;

			return productId switch
			{
				GameConstants.Products.RemoveAdsKey => new[]
				{
					new BuyProductSource(storeSpecificId, GameConstants.Analytics.Params.NoAdsKey, 1,
						GameConstants.Analytics.Params.UnitKey)
				},
				GameConstants.Products.HintPacks_20 => new[]
				{
					new BuyProductSource(storeSpecificId, GameConstants.Analytics.Params.HintKey, 20,
						GameConstants.Analytics.Params.UnitKey)
				},
				GameConstants.Products.HintPacks_50 => new[]
				{
					new BuyProductSource(storeSpecificId, GameConstants.Analytics.Params.HintKey, 50,
						GameConstants.Analytics.Params.UnitKey)
				},
				GameConstants.Products.RestoreAllLives => new[]
				{
					new BuyProductSource(storeSpecificId, GameConstants.Analytics.Params.Live, livesForRestore,
						GameConstants.Analytics.Params.UnitKey)
				},
				_ => Array.Empty<BuyProductSource>()
			};
		}

#if CHEATS && RT_DEV
		public void CheatResetTimerFreeGift()
		{
			FreeHintLastAcceptDate = DateTime.Now.Date;
		}

#endif
	}
}
