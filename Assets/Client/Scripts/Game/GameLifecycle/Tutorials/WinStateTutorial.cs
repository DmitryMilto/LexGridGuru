using Client.GameLifecycle.AStates;
using Client.GameLifecycle.Data;
using Client.Managers;
using Client.Routing;
using Client.Scripts.Analytics;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game.Loadings;
using Severex.Analytics.Services;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.Purchasing.API;
using Severex.Core.Tools;
using Severex.Legal;
using VContainer;

namespace Client.GameLifecycle.Tutorials
{
	public class WinStateTutorial : ACommonWinState
	{
		[Inject] public AppRouting AppRouting;
		[Inject] public TutorialDataService _tutorialDataService;
		[Inject] public DefaultHintCurrencyManager DefaultHintCurrencyManager;
		[Inject] private ThemesDataService _themesDataService;
		[Inject] private LocalNotificationManager _localNotification;
		[Inject] private GameEconomyAnalytics _gameEconomyAnalytics;
		[Inject] private WindowsAnalyticsService _windowsAnalyticsService;
		[Inject] private AlertPopupsBehaviorService _alertPopupsBehaviorService;

		public WinStateTutorial(Scope scope) : base(scope) { }
		
		protected override void CheckConnectionAndOpenNextWindow()
		{
			SendButtonTouchAnalytics();

			if (!NetworkConnectionChecker.IsConnected)
			{
				AlertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.AfterTutorial,
					TryAgainNoInternetClickCallback);

				return;
			}

			OpenNextWindow();
		}

		private void SendButtonTouchAnalytics()
		{
			var analyticParams = _themesDataService.GetParamsForAnalytics();

			_windowsAnalyticsService.SendGameStartTouch(analyticParams.themeName, analyticParams.themeID,
				analyticParams.levelID, analyticParams.level, "game_start", "after_tutor");
		}

		protected override void OpenNextWindow()
		{
			if (!_themesDataService.IsThemeLoaded)
			{
				ShowLoadingLevelsPopup();

				return;
			}

			StartGame();
		}

		private void StartGame()
		{
			AdditionalParamsProvider.SetData(ModeType.Main);

			AppRouting.Gameplay.StartGame(true, GameConstants.Analytics.PlacementNames.WinScreen);
			GoToDisposeState();
		}

		private void ShowLoadingLevelsPopup()
		{
			_alertPopupsBehaviorService.ShowLoadingLevelsPopup(NoInternetPlace.WinWindow,
				LoadingLevelPopupClosedCallback);

			_themesDataService.OnFirstThemeLoaded += FirstThemeLoadedCallback;

			void FirstThemeLoadedCallback()
			{
				_themesDataService.OnFirstThemeLoaded -= FirstThemeLoadedCallback;
				WindowsManager.Close<LoadingLevelPopup>();
				StartGame();
			}

			void LoadingLevelPopupClosedCallback()
			{
				_themesDataService.OnFirstThemeLoaded -= FirstThemeLoadedCallback;
			}
		}

		private void GiveGift()
		{
			if (!NetworkConnectionChecker.IsConnected)
			{
				AlertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.WinWindow, ClickTryOnClick);
			}
			else
			{
				SendWinScreenActionAnalytics("continue");
			}

			return;
			void ClickTryOnClick() => WinWindow.SetBlockRaycasts(true);
		}

		protected override void ShowWinWindow(WinArgs payload)
		{
			var hintsCount = DefaultHintCurrencyManager.Get();

			SendSSValueGetAnalytics(hintsCount);

			base.ShowWinWindow(payload);
		}

		protected override void TryOpenRateUsOrInter()
		{
			_localNotification.CallPermissionEvent += HandlerPermissionNotification;
			_localNotification.InitializeNotification();
		}

		private void HandlerPermissionNotification()
		{
			_localNotification.CallPermissionEvent -= HandlerPermissionNotification;
			// AdsManager.ShowInterstitial(GameConstants.AdsPlacement.WinGame, ActivatingWindow);
			SeverexLegal.ShowConsent(ActivatingWindow);

			return;

			void ActivatingWindow(bool consentGiven)
			{
				WinWindow.SetBlockRaycasts(true);
			}
		}

#region Analytics

		private void SendSSValueGetAnalytics(int amount)
		{
			var source = new BuyProductSource("tutorial_hint", "hint", amount, GameConstants.Analytics.Params.UnitKey);
			_gameEconomyAnalytics.SendSSValueGet("level", source);
		}

#endregion
	}
}
