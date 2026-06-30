using System;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game.Loadings;
using Client.Windows;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;

namespace Client.Scripts.DataManger
{
	[UsedImplicitly]
	public class AlertPopupsBehaviorService
	{
		private readonly WindowsManager _windowsManager;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;

		public AlertPopupsBehaviorService(WindowsManager windowsManager,
										  WindowsAnalyticsService windowsAnalyticsService)
		{
			_windowsManager = windowsManager;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void ShowNoInternet(NoInternetPlace place, Action tryAgainClick = null)
		{
			_windowsAnalyticsService.SendNoConnectionShow(place);
			var noInternetConnectionWindow = _windowsManager.GetWindow<NoInternetConnectionWindow>();
			var description = GetDescriptionByPLace(place);
			noInternetConnectionWindow.SetDescription(description);
			noInternetConnectionWindow.OnTryAgainClick += ClickTryOnClick;
			_windowsManager.ReplaceCurrent(noInternetConnectionWindow);

			return;

			void ClickTryOnClick()
			{
				noInternetConnectionWindow.OnTryAgainClick -= ClickTryOnClick;
				tryAgainClick?.Invoke();
			}
		}

		public void ShowNoVideoAvailableWindow(NoInternetPlace place)
		{
			_windowsAnalyticsService.SendCustomNoConnectionShow(place, "ad_download");
			_windowsManager.Open<NoVideoAvailableWindow>();
		}

		public LoadingLevelPopup ShowLoadingLevelsPopup(NoInternetPlace place, Action onClose = null)
		{
			_windowsAnalyticsService.SendCustomNoConnectionShow(place, "no_levels");
			var loadingLevelsPopup = _windowsManager.GetWindow<LoadingLevelPopup>();
			loadingLevelsPopup.OnClose += CloseCallback;
			_windowsManager.ReplaceCurrent(loadingLevelsPopup);

			return loadingLevelsPopup;

			void CloseCallback()
			{
				onClose?.Invoke();
			}
		}

		private string GetDescriptionByPLace(NoInternetPlace noInternetPlace)
		{
			switch (noInternetPlace)
			{
				case NoInternetPlace.ChangeLanguage:
					return LockitKey.NO_CONNECTION_LANGUAGE_TEXT.Translate();
				case NoInternetPlace.StartLevel:
				case NoInternetPlace.WinWindow:
				case NoInternetPlace.AfterTutorial:
				case NoInternetPlace.DailyChallenge:
				case NoInternetPlace.Leaderboard:
					return LockitKey.NO_CONNECTION_LEVELS_TEXT.Translate();
				case NoInternetPlace.Hint:
				case NoInternetPlace.CantGetReward:
					return LockitKey.NO_CONNECTION_HINT_TEXT.Translate();
				case NoInternetPlace.DeleteAccount:
					return LockitKey.NO_CONNECTION_DELETE_TEXT.Translate();
				default:
					return LockitKey.CONNECTION_TEXT.Translate();
			}
		}
	}

	public enum NoInternetPlace
	{
		StartLevel,
		WinWindow,
		AfterTutorial,
		DailyChallenge,
		Leaderboard,
		Hint,
		CantGetReward,
		ChangeLanguage,
		DeleteAccount,
		Shop,
		SpecialOffer,
		Main,
		ExpertPass,
		Default,
	}
}
