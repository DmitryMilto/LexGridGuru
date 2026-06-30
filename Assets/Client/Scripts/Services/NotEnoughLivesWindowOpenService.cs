using System;
using System.Collections.Generic;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Windows.Popovers;
using Client.Windows;
using JetBrains.Annotations;
using Severex.Ads;
using Severex.Analytics.Services;
using Severex.Core.Lives;
using Severex.Core.Purchasing.API;
using Severex.Core.Tools;
using Severex.Core.Windows;

namespace Client.Scripts.Services
{
	[UsedImplicitly]
	public class NotEnoughLivesWindowOpenService
	{
		private readonly LivesController _livesController;
		private readonly ShopService _shopService;
		private readonly GameEconomyAnalytics _gameEconomyAnalytics;
		private readonly IAdsController _adsController;
		private readonly WindowsManager _windowsManager;
		private readonly LevelProgressionAnalytics _levelProgressionAnalytics;
		private readonly ProgressDataService _progressDataService;
		private readonly ThemesDataService _themesDataService;
		private readonly AlertPopupsBehaviorService _alertPopupsBehaviorService;

		private NotEnoughLivesWindow _notEnoughPopup;
		private string _placement;

		private Action _onClosed;
		private Action _onRestoreAllLives;
		private Action _onRewarded;
		private bool _isClosingByAction;
		private bool _isWindowLifecycleInProgress;

		public NotEnoughLivesWindowOpenService(LivesController livesController,
											   ShopService shopService,
											   GameEconomyAnalytics gameEconomyAnalytics,
											   IAdsController adsController,
											   WindowsManager windowsManager,
											   LevelProgressionAnalytics levelProgressionAnalytics,
											   ProgressDataService progressDataService,
											   ThemesDataService themesDataService,
											   AlertPopupsBehaviorService alertPopupsBehaviorService)
		{
			_livesController = livesController;
			_shopService = shopService;
			_gameEconomyAnalytics = gameEconomyAnalytics;
			_adsController = adsController;
			_windowsManager = windowsManager;
			_levelProgressionAnalytics = levelProgressionAnalytics;
			_progressDataService = progressDataService;
			_themesDataService = themesDataService;
			_alertPopupsBehaviorService = alertPopupsBehaviorService;
		}

		public void OpenNotEnoughLivesWindow(GameConstants.Analytics.Placements windowPlacement,
											 Action onClosed = null,
											 Action onRestoreAllLives = null, Action onRewarded = null,
											 ForwardedWidgetsProxy widgetsForForward = null)
		{
			OpenNotEnoughLivesWindow(GameConstants.Analytics.GetPlacementByWindow(windowPlacement), onClosed,
				onRestoreAllLives, onRewarded, widgetsForForward);
		}

		public void OpenNotEnoughLivesWindow(string windowPlacement, Action onClosed = null,
											 Action onRestoreAllLives = null, Action onRewarded = null,
											 ForwardedWidgetsProxy widgetsForForward = null)
		{
			if (_isWindowLifecycleInProgress) return;

			_isWindowLifecycleInProgress = true;
			_placement = windowPlacement;
			SetData(onClosed, onRestoreAllLives, onRewarded);
			_notEnoughPopup = _windowsManager.Open<NotEnoughLivesWindow>();
			_notEnoughPopup.SetWidgetsForForward(widgetsForForward);

			_notEnoughPopup.Initialize(HandleWindowClosed);

			InitAfterOpen(_notEnoughPopup);
		}

		private void SetData(Action onClosed = null, Action onRestoreAllLives = null, Action onRewarded = null)
		{
			_onClosed = onClosed;
			_onRestoreAllLives = onRestoreAllLives;
			_onRewarded = onRewarded;
			_isClosingByAction = false;
		}

		private void InitAfterOpen(NotEnoughLivesWindow window)
		{
			SendShowEvent();
			window.BuyButton.onClick.AddListener(OnClickBuyByMoney);
			window.RewardButton.onClick.AddListener(OnRewardBtnClick);
			window.OnDestroyed += ClearCallbacks;
		}

		private void SendShowEvent()
		{
			var additionalAnalyticsParams = GetAdditionalAnalyticsParams();
			_levelProgressionAnalytics.SendOutOfLivesPopupShow(additionalAnalyticsParams);
		}

		private void SendActionEvent(string action)
		{
			var additionalAnalyticsParams = GetAdditionalAnalyticsParams();
			_levelProgressionAnalytics.SendOutOfLivesPopupAction(action, additionalAnalyticsParams);
		}

		private void OnClickBuyByMoney()
		{
			SendActionEvent("buy");

			if (!NetworkConnectionChecker.IsConnected)
			{
				_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.Default);

				return;
			}

			var livesForRestore = _livesController.MaxLives - _livesController.Count;

			if (livesForRestore <= 0)
			{
				_isClosingByAction = true;
				_windowsManager.Close(_notEnoughPopup);
				_onRestoreAllLives?.Invoke();

				return;
			}

			_notEnoughPopup.BlockInput();
			if (_shopService.BuyRestoreAllLives(GameConstants.PurchasePlacement.NotEnoughLivesWindow, livesForRestore,
					BoughtAndSendAnalytics)) return;

			_notEnoughPopup.UnblockInput();

			return;

			void BoughtAndSendAnalytics(bool success)
			{
				OnBought(success);

				if (!success) return;

				var source = new BuyProductSource(GameConstants.Analytics.ProductIds.OutOfLivesPopupBuy,
					GameConstants.Analytics.Params.Live,
					livesForRestore, GameConstants.Analytics.Params.UnitKey);

				_gameEconomyAnalytics.SendSSValueGet(_placement, source);
			}
		}

		private void OnRewardBtnClick()
		{
			_notEnoughPopup.BlockInput();

			SendActionEvent("restore_1_life");

			_adsController.ShowRewardedOrInter(GameConstants.AdsPlacement.LifeRestore, result =>
			{
				_notEnoughPopup.UnblockInput();

				switch (result)
				{
					case RewardResult.NoInternet:
					{
						_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.Hint);

						return;
					}
					case RewardResult.NotReady:
					case RewardResult.NoRewardNoInter:
					{
						_alertPopupsBehaviorService.ShowNoVideoAvailableWindow(NoInternetPlace.Hint);

						return;
					}
					case not RewardResult.Finished:
						return;
				}

				OnRewardCompleted();
			});
		}

		private void OnRewardCompleted()
		{
			const int amount = 1;

			_livesController.Add(amount);

			var source = new BuyProductSource(GameConstants.Analytics.ProductIds.OutOfLivesPopupAd,
				GameConstants.Analytics.Params.Live,
				amount,
				GameConstants.Analytics.Params.UnitKey);

			_gameEconomyAnalytics.SendSSValueGet(_placement, source);

			_isClosingByAction = true;
			_onRewarded?.Invoke();
			_windowsManager.Close(_notEnoughPopup);
		}

		private void OnBought(bool success)
		{
			if (success)
			{
				_isClosingByAction = true;
				_onRestoreAllLives?.Invoke();
				_windowsManager.Close(_notEnoughPopup);

				_levelProgressionAnalytics.SendOutOfLivesPopupAction("restore_all_lives");
			}
			else
			{
				_notEnoughPopup.UnblockInput();
			}
		}

		private void HandleWindowClosed()
		{
			if (!_isClosingByAction)
			{
				_onClosed?.Invoke();
			}

			_isClosingByAction = false;
		}

		private void ClearCallbacks()
		{
			_notEnoughPopup = null;
			_placement = null;
			_onClosed = null;
			_onRestoreAllLives = null;
			_onRewarded = null;
			_isClosingByAction = false;
			_isWindowLifecycleInProgress = false;
		}

		private Dictionary<string, object> GetAdditionalAnalyticsParams()
		{
			var progressData = _progressDataService.ProgressData;
			var levelIndex = progressData?.CurrentThemeLevelIndex ?? 0;
			var theme = _themesDataService.GetCurrentLoadedTheme();

			var level = theme?.Levels != null && levelIndex >= 0 && levelIndex < theme.Levels.Count
							? theme.Levels[levelIndex]
							: null;

			var additionalParams = new Dictionary<string, object>
			{
				["themeName"] = theme?.Name,
				["theme_id"] = theme?.Key.ToString(),
				["level_id"] = level?.Key ?? 0,
				["level"] = levelIndex + 1,
				["level_total_mode"] = progressData?.TotalCompletedThemesLevels ?? 0
			};

			return additionalParams;
		}
	}
}
