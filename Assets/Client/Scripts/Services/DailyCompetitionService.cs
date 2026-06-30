using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Routing;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Audio;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using VContainer;

namespace Client.Scripts.Services
{
	public class DailyCompetitionService
	{
		private WindowsManager _windowsManager;
		private SettingsService _settingsService;
		private DailyCompetitionWindow _dailyCompetitionWindow;
		private ThemesDataService _themesDataService;
		private LeaderboardDataService _leaderboardDataService;
		private DailyChallengeProgressDataService _dailyChallengeProgressDataService;
		private CurrentLevelProgressDataService _currentLevelProgressDataService;
		private ProgressDataService _progressDataService;
		private SubscriptionService _subscriptionService;
		private ThemeImagesDataService _themeImagesDataService;
		private StatisticsDataService _statisticsDataService;
		private ShopService _shopService;
		private AudioManager _audioManager;
		private GameplayRouting _gameplayRouting;
		private AlertPopupsBehaviorService _alertPopupsBehaviorService;
		private Action _openMenuWindow;
		private StartArgs? _startArgs;
		private WindowsAnalyticsService _windowsAnalyticsService;

		[Inject]
		public void Construct(WindowsManager windowsManager, SettingsService settingsService,
							  ThemesDataService themesDataService, LeaderboardDataService leaderboardDataService,
							  DailyChallengeProgressDataService dailyChallengeProgressDataService,
							  CurrentLevelProgressDataService currentLevelProgressDataService,
							  ProgressDataService progressDataService, SubscriptionService subscriptionService,
							  ThemeImagesDataService themeImagesDataService, StatisticsDataService statisticsService,
							  ShopService shopService, AudioManager audioManager,
							  GameplayRouting gameplayRouting, AlertPopupsBehaviorService alertPopupsBehaviorService,
							  WindowsAnalyticsService windowsAnalyticsService)
		{
			_windowsManager = windowsManager;
			_settingsService = settingsService;
			_themesDataService = themesDataService;
			_leaderboardDataService = leaderboardDataService;
			_dailyChallengeProgressDataService = dailyChallengeProgressDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_progressDataService = progressDataService;
			_subscriptionService = subscriptionService;
			_themeImagesDataService = themeImagesDataService;
			_statisticsDataService = statisticsService;
			_shopService = shopService;
			_audioManager = audioManager;
			_gameplayRouting = gameplayRouting;
			_alertPopupsBehaviorService = alertPopupsBehaviorService;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void SetOpenMenuCallback(Action openMenuWindow) =>
			_openMenuWindow = openMenuWindow; // misstake of architecture, sorry :(

		public void OpenDailyCompetitionWindow(StartArgs? args = null, bool isAnimationRequired = true)
		{
			_startArgs = args ?? _startArgs;
			_themesDataService.CheckLastUpdateOfCurrentThemeAsync().Forget();
			_dailyCompetitionWindow = _windowsManager.GetWindow<DailyCompetitionWindow>();
			_dailyCompetitionWindow.MainTopPanel.NoAdsButton.gameObject.SetActive(!_shopService.IsNoAds);

			var currentThemeLevelIndex = _themesDataService.CurrentThemeLevelIndex;

			var data =
				CreateData(_themesDataService.CachedThemes, _themesDataService.CompletedThemes, currentThemeLevelIndex);

			var title = _dailyChallengeProgressDataService.DailyChallengeProgress is { TodayCompletedThemes: >= 4 }
							? LockitKey.TODAY_GOALS_OVER.Translate()
							: LockitKey.CHALLENGE_OF_THE_DAY.Translate();

			_dailyCompetitionWindow.Initialize(data, _progressDataService.ProgressData.TotalCompletedThemesLevels + 1, title, isAnimationRequired);

			SetThemeIconsAsync(_dailyCompetitionWindow).Forget();

			_dailyCompetitionWindow.MainTopPanel.LeaderboardPanel.Initialize(_leaderboardDataService.GetPlaceUser());

			AddListeners();
			_dailyCompetitionWindow.MainTopPanel.LivesCurrencyPanel.OnActivate();

			_windowsManager.ReplaceCurrent(_dailyCompetitionWindow);
		}

		private void OpenDailyCompetitionWindowWithoutAnimation() =>
			OpenDailyCompetitionWindow(isAnimationRequired: false);

		private void AddListeners()
		{ 
			// @formatter:off
			_dailyCompetitionWindow.MainTopPanel.OnClick += PlayAudioClickSfx;
			_dailyCompetitionWindow.StartButton.onClick.AddListener(TryOpenLeaderboardWindow); // auto remove listeneres in destroy
			_dailyCompetitionWindow.MainTopPanel.LeaderboardPanel.LeaderboardButton.onClick.AddListener(OpenLeaderboardWindow); // auto remove listeneres in destroy
			_dailyCompetitionWindow.MainTopPanel.SettingsButton.onClick.AddListener(OpenSettingsFromDailyCompetition); // auto remove listeneres in destroy
			_dailyCompetitionWindow.MainTopPanel.StatisticsButton.onClick.AddListener(_statisticsDataService.OpenWindowStatistics); // auto remove listeneres in destroy
			_dailyCompetitionWindow.MainTopPanel.NoAdsButton.onClick.AddListener(BuyNoAds); // auto remove listeneres in destroy
			// @formatter:on

			_shopService.OnChangedNoAds += ChangeNoAdsButtonState;

			_themeImagesDataService.OnAppConfigFetched +=
				EnableLoaders; // unsubscribe in RemoveAllListenersOnLoadingEvent 

			_dailyCompetitionWindow.StartHide += RemoveListeners; // auto remove listeneres in destroy

			_dailyCompetitionWindow.OnPlaySound += PlayAudioSfx; // auto remove listeneres in destroy

			_dailyCompetitionWindow.Destroyed += _themeImagesDataService.UnloadSmallImages;
		}

		private void BuyNoAds()
		{
			_shopService.BuyNoAds(GameConstants.PurchasePlacement.RemoveAdsChallengeButton);
		}

		private void RemoveListeners()
		{
			_dailyCompetitionWindow.StartHide -= RemoveListeners;
			_dailyCompetitionWindow.OnPlaySound -= PlayAudioSfx;
			_shopService.OnChangedNoAds -= ChangeNoAdsButtonState;
			_themeImagesDataService.RemoveAllListenersOnLoadingEvent(); // OnAppConfigFetched и OnSomeImageLoaded
			_dailyCompetitionWindow?.MainTopPanel?.LivesCurrencyPanel?.OnDeactivate();
		}

		private void ChangeNoAdsButtonState(bool isNoAds)
		{
			_dailyCompetitionWindow.MainTopPanel.NoAdsButton.gameObject.SetActive(!isNoAds);
		}

		private void EnableLoaders()
		{
			foreach (var dailyCompetitionTheme in _dailyCompetitionWindow.ThemeViews)
			{
				dailyCompetitionTheme.EnableLoader();
			}
		}

		private void TryOpenLeaderboardWindow()
		{
			PlayAudioClickSfx();

			if (_progressDataService.ProgressData.CurrentThemeLevelIndex == 0)
			{
				_leaderboardDataService.OnBackToMenuButtonClicked +=
					_openMenuWindow; // unsubscribe after close leaderboard

				if (_startArgs != null)
				{
					var leaderboardAnalyticsParams = new LeaderboardAnalyticsParams()
					{
						ThemeID = _startArgs.Value.ThemeId,
						ThemeName = _startArgs.Value.ThemeName,
						LevelID = _startArgs.Value.LevelId,
						Level = _startArgs.Value.LevelIndex,
						LevelTotalMode = _startArgs.Value.LevelTotalMode,
					};

					_leaderboardDataService.OpenLeaderboardWindow(Place.LeaderboardInGameplayFlow, false,
						analyticsParams: leaderboardAnalyticsParams);
				}
				else
					_leaderboardDataService.OpenLeaderboardWindow(Place.LeaderboardInGameplayFlow, false);

				return;
			}

			CallPlayButtonClicked();
		}

		private void SendButtonTouchAnalytics()
		{
			var analyticParams = _themesDataService.GetParamsForAnalytics();

			var type = _currentLevelProgressDataService.WasProgressCurrentLevel() ? "game_continue" : "game_start";

			_windowsAnalyticsService.SendGameStartTouch(analyticParams.themeName, analyticParams.themeID,
				analyticParams.levelID, analyticParams.level, type, "challenge_screen");
		}

		private async UniTask SetThemeIconsAsync(DailyCompetitionWindow dailyCompetitionWindow)
		{
			foreach (var themeView in dailyCompetitionWindow.ThemeViews)
			{
				var image = await _themeImagesDataService.GetSmallImage(themeView.ThemeKey);
				if (dailyCompetitionWindow == null || !dailyCompetitionWindow) return;
				if (themeView == null || !themeView) continue;

				if (image)
				{
					themeView.SetIcon(image);
					themeView.DisableLoader();

					continue;
				}

				var currentView = themeView;
				_themeImagesDataService.OnSomeImageLoaded += HandleImagesLoading;

				continue;

				void HandleImagesLoading(long themeKey) => HandleImagesLoadingAsync(themeKey).Forget();

				async UniTask HandleImagesLoadingAsync(long themeKey)
				{
					if (themeKey != currentView.ThemeKey) return;
					var smallImage = await _themeImagesDataService.GetSmallImage(themeKey);

					if (smallImage == null || currentView == null || dailyCompetitionWindow == null ||
						currentView == null) return;

					currentView.SetIcon(smallImage);
					currentView.DisableLoader();
					_themeImagesDataService.OnSomeImageLoaded -= HandleImagesLoading;
				}
			}
		}

		private void PlayAudioClickSfx() => PlayAudioSfx(AudioKeys.click);
		private void PlayAudioSfx(string audioKey) => _audioManager?.Sfx.Play(audioKey);

		private void OpenSettingsFromDailyCompetition()
		{
			_settingsService.OpenSettingsWindow(Place.DailyChallengeWindow);

			_settingsService.OnBackToMenuButtonClicked +=
				CallBackButtonClicked; // Auto unsubscribe in _settingsPopupDestroy
		}

		private void CallBackButtonClicked()
		{
			_openMenuWindow?.Invoke();
			_windowsManager.CloseFast(_dailyCompetitionWindow);
		}

		private void CallPlayButtonClicked()
		{
			SendButtonTouchAnalytics();

			if (!NetworkConnectionChecker.IsConnected)
			{
				_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.DailyChallenge);

				return;
			}

			_gameplayRouting.StartGame(true,
				GameConstants.Analytics.PlacementNames.TodayChallengeScreen,
				widgetsForForward: _dailyCompetitionWindow.MainTopPanel.WidgetForFront);
		}

		private List<DailyCompetitionThemeData> CreateData(ActualThemesList loadedThemes,
														   Queue<ThemeData> completedThemes,
														   int currentThemeLevelIndex)
		{
#if RT_DEV
			if (loadedThemes.Count + completedThemes?.Count < 4)
				DDebug.LogError("Not enough themes loaded for daily competition");
#endif

			var dataList = new List<DailyCompetitionThemeData>(4);

			var counter = 0;

			// var score = 
			if (completedThemes != null)
			{
				foreach (var completedTheme in completedThemes)
				{
					var data = new DailyCompetitionThemeData()
					{
						ThemeKey = completedTheme.Key,
						ThemeName = completedTheme.Name,
						LevelsCount = completedTheme.Levels.Count == 4 ? 5 : completedTheme.Levels.Count,
						CurrentLevelInTheme = -1,
						Score = GetScore(counter, true),
						Status = ThemeStatus.Completed,
					};

					dataList.Add(data);
					counter++;
				}
			}

			var isFirst = true;

			foreach (var loadedTheme in loadedThemes.ThemesData)
			{
				if (counter >= 4) break;

				var currentLevelInTheme = isFirst
											  ? currentThemeLevelIndex
											  : -1;

				var status = isFirst
								 ? ThemeStatus.Active
								 : ThemeStatus.Closed;

				if (isFirst) isFirst = false;

				var data = new DailyCompetitionThemeData()
				{
					ThemeKey = loadedTheme.Key,
					ThemeName = loadedTheme.Name,
					LevelsCount = loadedTheme.Levels.Count == 4 ? 5 : loadedTheme.Levels.Count,
					CurrentLevelInTheme = loadedTheme.Levels.Count == 4
											  ? currentLevelInTheme + 1
											  : currentLevelInTheme,
					Score = GetScore(counter),
					Status = status
				};

				dataList.Add(data);
				counter++;
			}

			return dataList;
		}

		private int GetScore(int count, bool isCompleted = false)
		{
			var index = count;
			const int countOfThemes = 3;

			var completedThemesLevels =
				_dailyChallengeProgressDataService.DailyChallengeProgress?.TodayCompletedThemes ?? 0;

			var additionalScore = _subscriptionService.IsActiveSubscription ? 50 : 0;

			var completedThemes = _dailyChallengeProgressDataService.DailyChallengeProgress?.CompletedThemes ?? null;

			if (completedThemes != null && completedThemes.Count > countOfThemes)
			{
				index = completedThemes.Count > countOfThemes
							? completedThemes.Count - countOfThemes + count
							: count;
			}

			if (completedThemesLevels >= 4)
			{
				var offset = completedThemesLevels - countOfThemes;
				count += offset;
			}

			if (isCompleted)
			{
				var completedTheme = completedThemes[index];

				var points = completedTheme?.RankPoints ?? GetBaseScore(count) + additionalScore;

				return points == 0 ? GetBaseScore(count) + additionalScore : points;
			}

			return GetBaseScore(count) + additionalScore;
		}

		private int GetBaseScore(int count)
		{
			return count switch
			{
				0 => 100,
				1 => 100,
				2 => 200,
				_ => 500
			};
		}

		private void OpenLeaderboardWindow()
		{
			PlayAudioClickSfx();

			if (_startArgs != null)
			{
				var leaderboardAnalyticsParams = new LeaderboardAnalyticsParams()
				{
					ThemeID = _startArgs.Value.ThemeId,
					ThemeName = _startArgs.Value.ThemeName,
					LevelID = _startArgs.Value.LevelId,
					Level = _startArgs.Value.LevelIndex,
					LevelTotalMode = _startArgs.Value.LevelTotalMode,
				};

				_leaderboardDataService.OpenLeaderboardWindow(Place.DailyChallengeWindow, false,
					OpenDailyCompetitionWindowWithoutAnimation, analyticsParams: leaderboardAnalyticsParams);
			}
			else
				_leaderboardDataService.OpenLeaderboardWindow(Place.DailyChallengeWindow, false,
					OpenDailyCompetitionWindowWithoutAnimation);
		}

		public enum ThemeStatus
		{
			Active,
			Closed,
			Completed
		}

		public struct DailyCompetitionThemeData
		{
			public long ThemeKey;
			public string ThemeName;
			public int LevelsCount;
			public int CurrentLevelInTheme;
			public int Score;
			public ThemeStatus Status;
		}
	}
}
