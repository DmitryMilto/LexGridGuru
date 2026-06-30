using System;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Game;
using Client.Scripts.Game.Loadings;
using Client.Store;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Audio;
using Severex.Core.Purchasing.API;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using UnityEngine;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class SubscriptionService : IDisposable
	{
		private readonly WindowsManager _windowsManager;
		private readonly IapController _iapController;
		private readonly DefaultHintCurrencyManager _hintCurrencyManager;
		private readonly AudioManager _audioManager;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;

		public const int BONUS_HINTS = 20;
		public const int BONUS_HINTS_EVERY_DAY = 5;

		private bool _isSubscribed { get; set; } = false;
		private bool _isBuyingInProgress;

		public bool IsActiveSubscription => _isSubscribed;

		public event Action<bool> OnChangeSubscription;
		public event Action OnClosePopup;

		public SubscriptionService(WindowsManager windowsManager, IapController iapController,
								   AudioManager audioManager,
								   DefaultHintCurrencyManager hintCurrencyManager,
								   WindowsAnalyticsService windowsAnalyticsService)
		{
			_windowsManager = windowsManager;
			_iapController = iapController;
			_hintCurrencyManager = hintCurrencyManager;
			_windowsAnalyticsService = windowsAnalyticsService;
			_audioManager = audioManager;
		}

		public async UniTask LoadData()
		{
			await UniTask.WaitUntil(() => _iapController.IsInitialized);
			_isSubscribed = _iapController.IsSubscribed;
			DDebug.Log($"[SubscriptionService] LoadData: is subscribed {_isSubscribed}");
#if RT_DEV && CHEATS
			LoadData_Cheat();
#endif
		}

		public void AddListener()
		{
			_iapController.OnSubscriptionChanged += HearerSubscriptionChanged;
		}

		private void HearerSubscriptionChanged(bool isSubscribed)
		{
			DDebug.Log(
				$"[SubscriptionService] HearerSubscriptionChanged: isSubscribed {isSubscribed} and current {_isSubscribed}");

			if (_isSubscribed == isSubscribed) return;
			_isSubscribed = isSubscribed;
			OnChangeSubscription?.Invoke(isSubscribed);
			DDebug.Log($"[SubscriptionService] HearerSubscriptionChanged: is subscribed {_isSubscribed}");
		}

		public void Dispose()
		{
			_iapController.OnSubscriptionChanged -= HearerSubscriptionChanged;
		}

		public bool TryGiveHintsForSubscription()
		{
			if (!IsActiveSubscription)
			{
				DDebug.Log($"[SubscriptionService] TryGiveHintsForSubscription: no active subscription");

				return false;
			}

			if (!IsSubscriptionHintAvailable()) return false;

			PlayerPrefsExtensions.SetDate(GameConstants.PlayerPrefsKeys.SubscriptionLastDateGiveHints, DateTime.Today);

			var userHints = _hintCurrencyManager.Get();
			
			if (userHints >= BONUS_HINTS_EVERY_DAY)
			{
				DDebug.Log($"[SubscriptionService] TryGiveHintsForSubscription: already have enough hints");

				return false;
			}
			
			var giveHints = BONUS_HINTS_EVERY_DAY - userHints;
			OpenPopupGiveHints(giveHints);

			return true;
		}

		private bool IsSubscriptionHintAvailable()
		{
			var lastDate = PlayerPrefsExtensions.GetDate(GameConstants.PlayerPrefsKeys.SubscriptionLastDateGiveHints,
				DateTime.MinValue);

			var daysDiff = (DateTime.Now.Date - lastDate.Date).TotalDays;

			DDebug.Log(
				$"[SubscriptionService] IsSubscriptionHintAvailable: checking availability. Last date give hints: {lastDate} and daysDiff: {daysDiff}");

			if (daysDiff <= 0)
			{
				DDebug.Log($"[SubscriptionService] TryGiveHintsForSubscription: already given today");

				return false;
			}

			return true;
		}

		private void OpenPopupGiveHints(int hintsCount)
		{
			var popup = _windowsManager.GetWindow<SubscriptionHintsPopover>();
			popup.OnClaimReward += ClaimReward;
			popup.Initialize(hintsCount);
			_windowsAnalyticsService.SendDailyBonusShow();
			_windowsManager.ReplaceCurrent(popup);
		}

		private void ClaimReward()
		{
			var userHints = _hintCurrencyManager.Get();
			var giveHints = BONUS_HINTS_EVERY_DAY - userHints;
			_windowsAnalyticsService.SendDailyBonusAction();
			DDebug.Log($"[SubscriptionService] ClaimReward: giving hints {giveHints}");
			_hintCurrencyManager.Add(giveHints, GameConstants.Analytics.Params.ShopKey, "subscription_hint");
		}

		private void ClosePopup()
		{
			// add analytics
		}

		public void OpenSubscriptionWindow(string placement)
		{
			_windowsAnalyticsService.SendSubscriptionWindowOpen(placement);
			var popup = _windowsManager.GetWindow<ExpertPassPopover>();

			var data = new ExpertPassPopover.ViewData()
			{
				GiveHintsNow = BONUS_HINTS,
				GiveHintsEveryDay = BONUS_HINTS_EVERY_DAY,
				IsBuyAds = _iapController.IsNoAds,
				Price = _iapController.GetPriceString(GameConstants.Products.ExpertPass_Weekly)
			};

			popup.Initialize(data);

			popup.Destroyed += DestroyPopup;
			OnClosePopup += popup.ClosePopup;
			popup.OnContinueButtonClick += BuySubscription;
			popup.OnPlaySound += HandlerPlaySound;
			popup.CloseButtonClicked += SendCloseActionAnalytics;
			_windowsManager.ReplaceCurrent(popup);

			return;

			void DestroyPopup()
			{
				OnClosePopup -= popup.ClosePopup;
				popup.Destroyed -= DestroyPopup;
				popup.OnContinueButtonClick -= BuySubscription;
				popup.CloseButtonClicked -= SendCloseActionAnalytics;
			}

			void BuySubscription()
			{
				if (_isBuyingInProgress) return;

				_windowsAnalyticsService.SendSubscriptionAction(placement, "subscribe");

				if (!NetworkConnectionChecker.IsConnected)
					_windowsAnalyticsService.SendCustomNoConnectionShow(NoInternetPlace.ExpertPass, "no_internet");

				_isBuyingInProgress = true;
				_windowsManager.Open<NativeWindowLoadingPopup>();
				_iapController.BuyProduct(GameConstants.Products.ExpertPass_Weekly, placement, new BuyProductSink(),
					null, OnBuySubscription);
			}

			void SendCloseActionAnalytics() => _windowsAnalyticsService.SendSubscriptionAction(placement, "close");
		}

		private void HandlerPlaySound()
		{
			_audioManager.Sfx.Play(AudioKeys.click);
		}

		// private void BuySubscription()
		// {
		// 	_iapController.BuyProduct(GameConstants.Products.ExpertPass_Weekly, "expert_pass", new BuyProductSink(),
		// 		null, OnBuySubscription);
		// }

		private void OnBuySubscription(bool isBuy)
		{
			_windowsManager.Close<NativeWindowLoadingPopup>();
			_isBuyingInProgress = false;

			if (!isBuy)
			{
				DDebug.Log($"[SubscriptionService] OnBuySubscription: not buyed");

				return;
			}

			OnClosePopup?.Invoke();
			DDebug.Log("[SubscriptionService] OnBuySubscription: success buyed");
			PlayerPrefsExtensions.SetDate(GameConstants.PlayerPrefsKeys.SubscriptionLastDateGiveHints, DateTime.Today);
		}

#if CHEATS && RT_DEV

		private const string SUBSCRIPTION_CHEAT_KEY = "sscrch";

		public string GetDateEndSubscription_Cheat()
		{
			var endDate = PlayerPrefsExtensions.GetDate(SUBSCRIPTION_CHEAT_KEY, DateTime.MinValue);

			return endDate == DateTime.MinValue ? "No active" : endDate.ToString("G");
		}

		private void LoadData_Cheat()
		{
			if (_isSubscribed) return;
			if (_iapController.IsNoAds) return;
			var endDate = PlayerPrefsExtensions.GetDate(SUBSCRIPTION_CHEAT_KEY, DateTime.MinValue);

			var active = endDate > DateTime.Now;
			_isSubscribed = active;
			OnChangeSubscription?.Invoke(IsActiveSubscription);
			DDebug.Log($"[SubscriptionService][Cheat] Subscription active: {active}, until: {endDate}");
		}

		public void ActivatedSubscriptionForDay_Cheat()
		{
			var endData = DateTime.Now.AddDays(2);
			PlayerPrefsExtensions.SetDate(SUBSCRIPTION_CHEAT_KEY, endData);
			_isSubscribed = true;
			OnChangeSubscription?.Invoke(IsActiveSubscription);
			DDebug.Log($"[SubscriptionService][Cheat] Subscription active until {endData}");
		}

		public void DeactivatedSubscriptionForDay_Cheat()
		{
			PlayerPrefs.DeleteKey(SUBSCRIPTION_CHEAT_KEY);
			_isSubscribed = false;

			DDebug.Log($"[SubscriptionService][Cheat] Subscription deactivated");
		}

#endif
	}
}
