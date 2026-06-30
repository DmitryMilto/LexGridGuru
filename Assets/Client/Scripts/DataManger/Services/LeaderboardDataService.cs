using System;
using System.Collections.Generic;
using Client.DataManger.AppDataProvider;
using Client.Extensions;
using Client.Routing;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data;
using Client.Scripts.Data.Leaderboard;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.Game;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Services;
using Client.Store;
using ClientMigration.Scripts.UI.Elements.Leaderboard;
using ClientMigration.Scripts.UI.Windows;
using Cysharp.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using JetBrains.Annotations;
using Severex.Ads;
using Severex.Core.Audio;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class LeaderboardDataService : IDisposable, IGlobalReInitable, INewDayInRealTimeObserver
	{
		private const int MAX_BOTS = 9;
		private const string NAME_BOT = "bot_{0}";

		private readonly WindowsManager _windowsManager;
		private readonly UserDataService _userDataService;
		private readonly ProgressDataService _progressDataService;
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		private readonly LeaderboardProgressDataService _leaderboardProgressDataService;
		private readonly BotsDataProvider _botsDataProvider;
		private readonly ThemesDataService _themesDataService;
		private readonly SettingsService _settingsService;
		private readonly SubscriptionService _subscriptionService;
		private readonly IapController _iapController;
		private readonly ShopService _shopService;
		private readonly GameplayRouting _gameplayRouting;
		private readonly AlertPopupsBehaviorService _alertPopupsBehaviorService;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;
		private readonly AudioManager _audioManager;
		private readonly IAdsController AdsController;

		private bool _isAnimated;
		private event Action<string> OnUpdatedUserName;
		public event Action OnBackToMenuButtonClicked;

		private long _level;
		private bool _isProgress;
		private LeaderboardWindow _leaderboardWindow;

		private LeaderBoardDataProgress ProgressData
		{
			get => _leaderboardProgressDataService.LeaderboardData;
			set => _leaderboardProgressDataService.LeaderboardData = value;
		}

		private List<LeaderboardPlayerData> _cacheBotsData = new();

		public LeaderboardDataService(WindowsManager windowsManager, UserDataService userDataService,
									  ProgressDataService progressDataService,
									  CurrentLevelProgressDataService currentLevelProgressDataService,
									  LeaderboardProgressDataService leaderboardProgressDataService,
									  BotsDataProvider botsDataProvider,
									  ThemesDataService themesDataService,
									  SettingsService settingsService, SubscriptionService subscriptionService,
									  ShopService shopService, IapController iapController,
									  GameplayRouting gameplayRouting,
									  AlertPopupsBehaviorService alertPopupsBehaviorService,
									  WindowsAnalyticsService windowsAnalyticsService,
									  AudioManager audioManager, IAdsController adsController)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
			_progressDataService = progressDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_leaderboardProgressDataService = leaderboardProgressDataService;
			_botsDataProvider = botsDataProvider;
			_themesDataService = themesDataService;
			_settingsService = settingsService;
			_subscriptionService = subscriptionService;
			_shopService = shopService;
			_iapController = iapController;
			_gameplayRouting = gameplayRouting;
			_windowsAnalyticsService = windowsAnalyticsService;
			_alertPopupsBehaviorService = alertPopupsBehaviorService;
			_audioManager = audioManager;
			AdsController = adsController;
		}

		public void AddListener()
		{
			_themesDataService.OnCompletedTheme += CompletedTheme;
		}

		public void Dispose()
		{
			_themesDataService.OnCompletedTheme -= CompletedTheme;
		}

		public void LoadData()
		{
			GlobalReinitService.AddReinitableEntity(this);
			ProgressData.User ??= new LeaderBoardUserData();

			StartNewDay();
		}

		public UniTask ReInit(SystemLanguageSeverex language)
		{
			ProgressData.User ??= new LeaderBoardUserData();

			StartNewDay();

			return UniTask.CompletedTask;
		}

		public void StartNewDayIfRequired() => StartNewDay();

		/// <summary>
		/// Получить данные игрока в таблице лидеров с анимацией
		/// </summary>
		/// <returns></returns>
		public PlaceLeaderboardPanel.ViewData GetPlaceUser()
		{
			var user = ProgressData.User;

			var currentTopics = user.CurrentTopics;
			var lastCurrentTopics = _isAnimated ? currentTopics - 1 : currentTopics;

			var result = new PlaceLeaderboardPanel.ViewData
			{
				IsAnimated = _isAnimated,
				TargetScore = ProgressData.User.Score,
				TargetPlace = (int)currentTopics.GetRankByTopics(),

				LastScore = lastCurrentTopics == 0
								? 0
								: ProgressData.User.Score - GetScore(ProgressData.User.CurrentTopics),
				LastPlace = (int)lastCurrentTopics.GetRankByTopics(),
			};

			_isAnimated = false;

			return result;
		}

		private void StartNewDay()
		{
			var today = DateTime.Today;
			var lastUpdate = ProgressData.LastUpdateLocal.Date;

			if (today != lastUpdate)
			{
				DDebug.Log($"[LeaderboardDataService] Reset leaderboard for new day: {today}");

				ProgressData = new LeaderBoardDataProgress
				{
					User = new LeaderBoardUserData(),
					LastUpdateLocal = today,
				};
			}

			if (ProgressData.Bots.Count == 0)
			{
				GenerateNewBots();
			}

			_cacheBotsData = AddBotsInTable();
			SaveLeaderboardProgressAsync().Forget();
		}

		public void HandleNewDayInRealTime()
		{
			DDebug.Log($"[LeaderboardDataService] New day started: {DateTime.Now.Date}");
			StartNewDay();
		}

		private void CompletedTheme()
		{
			ProgressData.User.CurrentTopics += 1;
			ProgressData.User.Rank = ProgressData.User.CurrentTopics.GetRankByTopics();

			ProgressData.User.Score +=
				ProgressData.User.CurrentTopics == 0 ? 0 : GetScore(ProgressData.User.CurrentTopics);

			_isAnimated = true;

			if (IsNeededMoveBots())
			{
				MoveBots();
			}

			SaveLeaderboardProgressAsync().Forget();
		}

#region Window

		/// <summary>
		/// Отктыть окно таблицы лидеров
		/// </summary>
		/// <param name="isProgress"> есть ли прогресс для уровня</param>
		public void OpenLeaderboardWindow(Place place, bool isProgress, Action openPreviousWindow = null,
										  LeaderboardAnalyticsParams analyticsParams = default)
		{
			_level = _progressDataService.ProgressData.TotalCompletedThemesLevels + 1;
			_isProgress = isProgress;

			_leaderboardWindow = _windowsManager.GetWindow<LeaderboardWindow>();
			InitializeLeaderboardWindow(place, openPreviousWindow);

			var viewParams = GetViewParams();
			_leaderboardWindow.Initialize(viewParams);
			_windowsManager.ReplaceCurrent(_leaderboardWindow);

			if (place == Place.MenuWindow)
				_windowsAnalyticsService.SendLeaderboardWindowShowWithoutThemeParams(place,
					viewParams.userRank, viewParams.placeInRank, GetUserThroughPlace(viewParams));
			else
				_windowsAnalyticsService.SendLeaderboardWindowShowWithThemeParams(analyticsParams,
					place, viewParams.userRank,
					viewParams.placeInRank, GetUserThroughPlace(viewParams));
		}

		private void SendButtonTouchAnalytics()
		{
			var analyticParams = _themesDataService.GetParamsForAnalytics();

			var type = _currentLevelProgressDataService.WasProgressCurrentLevel() ? "game_continue" : "game_start";

			_windowsAnalyticsService.SendGameStartTouch(analyticParams.themeName, analyticParams.themeID,
				analyticParams.levelID, analyticParams.level, type, "leaderboard");
		}

		private void OnClickPlayButton()
		{
			PlayAudioClickSfx();

			if (!NetworkConnectionChecker.IsConnected)
			{
				_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.Leaderboard);

				return;
			}

			var isNewGame = !_currentLevelProgressDataService.WasProgressCurrentLevel();

			_gameplayRouting.StartGame(isNewGame,
				GameConstants.Analytics.PlacementNames.LeaderboardScreen);
		}

		private void InitializeLeaderboardWindow(Place place, Action openPreviousWindow = null)
		{
			_leaderboardWindow.OnChangeNameButtonClick += PlayAudioClickSfx;
			_leaderboardWindow.OnChangeNameButtonClick += OpenChangeNameWindow;
			_leaderboardWindow.PlayButton.onClick.AddListener(SendButtonTouchAnalytics);
			_leaderboardWindow.PlayButton.onClick.AddListener(OnClickPlayButton);
			_leaderboardWindow.GetExpertPassButton.onClick.AddListener(OpenExpertPass);
			_leaderboardWindow.OnSystemBackButtonClick += HandleCloseLeaderboardWindowFromSystemBack;

			switch (place)
			{
				case Place.LeaderboardInGameplayFlow:
					_leaderboardWindow.AdsButton.gameObject.SetActive(!_shopService.IsNoAds);
					_leaderboardWindow.AdsButton.onClick.AddListener(BuyNoAds);
					_iapController.OnNoAdsChanged += HandleBuyNoAdsChanged;

					_leaderboardWindow.TopPanel.BackButton.gameObject.SetActive(false);
					_leaderboardWindow.TopPanel.SettingsButton.onClick.AddListener(OpenSettingsFromGameplayFlow);

					break;
				default:
					_leaderboardWindow.AdsButton.gameObject.SetActive(false);
					_leaderboardWindow.TopPanel.BackButton.onClick.AddListener(HandleCloseLeaderboardWindow);
					_leaderboardWindow.TopPanel.SettingsButton.onClick.AddListener(OpenSettingsWindow);

					break;
			}

			_leaderboardWindow.ChangeButtonExpertPassState(_subscriptionService.IsActiveSubscription);
			_subscriptionService.OnChangeSubscription += _leaderboardWindow.ChangeButtonExpertPassState;
			OnUpdatedUserName += _leaderboardWindow.UpdateView;

			_leaderboardWindow.OnClosed += HandleDestroyLeaderboardWindow;
			_leaderboardWindow.OnDestroyed += HandleDestroyLeaderboardWindow;

			void HandleCloseLeaderboardWindowFromSystemBack()
			{
				if (place == Place.LeaderboardInGameplayFlow) return;
				HandleCloseLeaderboardWindow();
			}

			void HandleCloseLeaderboardWindow()
			{
				if (place == Place.MenuWindow)
				{
					AdsController.ShowInterstitial(GameConstants.AdsPlacement.Main);
				}

				PlayAudioClickSfx();
				openPreviousWindow?.Invoke();
				_windowsManager.Close(_leaderboardWindow);
			}
		}

		private void PlayAudioClickSfx() => _audioManager.Sfx.Play(AudioKeys.click);

		private void BuyNoAds()
		{
			PlayAudioClickSfx();
			_shopService.BuyNoAds(GameConstants.PurchasePlacement.Leaderboard);
		}

		private void CallOnBackToMenuButtonClicked() => OnBackToMenuButtonClicked?.Invoke();

		private void HandleDestroyLeaderboardWindow()
		{
			_iapController.OnNoAdsChanged -= HandleBuyNoAdsChanged;

			_leaderboardWindow.PlayButton.onClick.RemoveAllListeners();
			_leaderboardWindow.GetExpertPassButton.onClick.RemoveAllListeners();
			_leaderboardWindow.AdsButton.onClick.RemoveAllListeners();
			_leaderboardWindow.TopPanel.BackButton.onClick.RemoveAllListeners();
			_leaderboardWindow.TopPanel.SettingsButton.onClick.RemoveAllListeners();

			OnBackToMenuButtonClicked = null;

			_subscriptionService.OnChangeSubscription -= _leaderboardWindow.ChangeButtonExpertPassState;
			OnUpdatedUserName -= _leaderboardWindow.UpdateView;
			_leaderboardWindow.OnClosed -= HandleDestroyLeaderboardWindow;
			_leaderboardWindow.OnDestroyed -= HandleDestroyLeaderboardWindow;
		}

		private void HandleBuyNoAdsChanged(bool isNoAds) => _leaderboardWindow.AdsButton.gameObject.SetActive(!isNoAds);

		private void OpenExpertPass()
		{
			PlayAudioClickSfx();
			_subscriptionService.OpenSubscriptionWindow("leaderboard");
		}

		private void OpenSettingsWindow()
		{
			PlayAudioClickSfx();
			_settingsService.OpenSettingsWindow(Place.Leaderboard);
		}

		private void OpenSettingsFromGameplayFlow()
		{
			PlayAudioClickSfx();

			_settingsService.OnBackToMenuButtonClicked +=
				CallOnBackToMenuButtonClicked; // unsubscribe in settings close

			_settingsService.OpenSettingsWindow(Place.LeaderboardInGameplayFlow);
		}

		private void OpenChangeNameWindow()
		{
			DDebug.Log($"[LeaderboardDataService] OpenChangeNameWindow with {_userDataService.UserName}");
			var leaderboardChangeNamePopup = _windowsManager.GetWindow<ChangeUserNamePopup>();

			leaderboardChangeNamePopup.CloseButtonClicked += SendCloseAnalytics;
			leaderboardChangeNamePopup.OnChangeName += ChangeUserName;
			leaderboardChangeNamePopup.Initialize(_userDataService.UserName);
			_windowsManager.Open(leaderboardChangeNamePopup);
			_windowsAnalyticsService.SendChangeNamePopupShow(_userDataService.UserName);
		}

		private void SendCloseAnalytics() =>
			_windowsAnalyticsService.SendChangeNamePopupAction(_userDataService.UserName, "close");

		private void ChangeUserName(string name)
		{
			DDebug.Log($"[LeaderboardDataService] Get UserName {name}");
			_userDataService.UserName = name;
			_windowsAnalyticsService.SendChangeNamePopupAction(name, "save");
			OnUpdatedUserName?.Invoke(name);
		}

		private LeaderboardWindow.ViewParams GetViewParams()
		{
			DDebug.Log($"[LeaderboardDataService] GetViewParams is called.");
			var bots = GetLeaderboardBots();
			var user = GetUserRankAndInfo();

			var botsData = GetSortedLeaderboardData(bots, user);

			var userRank = ProgressData.User.Rank;

			var placeUser = botsData[userRank]
								.FindIndex(x => x.PlayerName == _userDataService.UserName && !x.IsBot) + 1;

			return new LeaderboardWindow.ViewParams
			{
				currentLevel = _level,
				wasStarted = _isProgress,
				leaderboardData = botsData,
				userRank = userRank,
				placeInRank = placeUser,
				IsSubscription = _subscriptionService.IsActiveSubscription,
			};
		}

		private Dictionary<RankType, List<LeaderboardPlayerData>> GetSortedLeaderboardData(
			List<LeaderboardPlayerData> bots,
			LeaderboardPlayerData user)
		{
			var botsData = new Dictionary<RankType, List<LeaderboardPlayerData>>
			{
				{ RankType.RangGold, new List<LeaderboardPlayerData>() },
				{ RankType.RangSilver, new List<LeaderboardPlayerData>() },
				{ RankType.RangBronze, new List<LeaderboardPlayerData>() }
			};

			// Добавляем пользователя
			var userRank = ProgressData.User.Rank;
			botsData[userRank].Add(user);

			// Добавляем ботов по их рангам
			foreach (var bot in bots)
			{
				var botRank = bot.CurrentTopics switch
				{
					>= 4 => RankType.RangGold,
					>= 3 => RankType.RangSilver,
					_ => RankType.RangBronze
				};

				botsData[botRank].Add(bot);
			}

			// Сортируем каждый ранг
			SortLeaderboardData(ref botsData);

			// Присваиваем места
			AssignUniquePlacesToLeaderboard(ref botsData);

			return botsData;
		}

		private int GetUserThroughPlace(LeaderboardWindow.ViewParams viewParams)
		{
			// Проходим по рангам в порядке сквозной нумерации и ищем пользователя
			var rankOrder = new[] { RankType.RangGold, RankType.RangSilver, RankType.RangBronze };
			var userName = _userDataService.UserName;

			foreach (var rank in rankOrder)
			{
				if (viewParams.leaderboardData.TryGetValue(rank, out var list) && list != null)
				{
					for (var i = 0; i < list.Count; i++)
					{
						var player = list[i];

						if (player.PlayerName == userName)
						{
							return player.Place;
						}
					}
				}
			}

			return 0;
		}

#endregion

#region Generation bots and Updated leaderboard data

		private List<LeaderboardPlayerData> GetLeaderboardBots()
		{
			DDebug.Log($"[LeaderboardDataService] GetLeaderboardBots is called.");

			if (!IsNeededMoveBots())
			{
				DDebug.Log($"[LeaderboardDataService] No need to move bots.");

				return _cacheBotsData;
			}

			DDebug.Log($"[LeaderboardDataService] Need to move bots.");
			MoveBots();
			_cacheBotsData = AddBotsInTable();
			SaveLeaderboardProgressAsync().Forget();

			return _cacheBotsData;
		}

		private bool IsNeededMoveBots() =>
			_botsDataProvider.IsNeededMoveBots(ProgressData.LastUpdateLocal, ProgressData.Bots);

		private void MoveBots()
		{
			ProgressData.LastUpdateLocal = DateTime.Now;
			_botsDataProvider.UpdateBotsProgress(ProgressData.Bots, ProgressData.User.CurrentTopics);
		}

		private void GenerateNewBots()
		{
			DDebug.Log("[LeaderboardDataService] Генерируем новых.");
			var bots = _botsDataProvider.CreateBots(MAX_BOTS, ProgressData.User.CurrentTopics);
			ProgressData.Bots.AddRange(bots);
		}

		private LeaderboardPlayerData GetUserRankAndInfo()
		{
			var playerName = _userDataService.UserName;

			var playerData = new LeaderboardPlayerData
			{
				CurrentTopics = ProgressData.User.CurrentTopics,
				PlayerName = playerName,
				PlayerScore = ProgressData.User.Score,
				IsBot = false
			};

			return playerData;
		}

		private List<LeaderboardPlayerData> AddBotsInTable()
		{
			var tableBots = new List<LeaderboardPlayerData>();

			foreach (var bot in ProgressData.Bots)
			{
				var botData = new LeaderboardPlayerData
				{
					CurrentTopics = bot.CurrentTopics,
					PlayerName = GetLocalizedBotName(bot.Id),
					PlayerScore = GetScoreForTopics(bot.CurrentTopics),
					IsBot = true
				};

				tableBots.Add(botData);
			}

			return tableBots;
		}

		private void SortLeaderboardData(ref Dictionary<RankType, List<LeaderboardPlayerData>> botsData)
		{
			foreach (var key in botsData.Keys)
			{
				botsData[key].Sort(CompareLeaderboardPlayers);
			}
		}

		private int CompareLeaderboardPlayers(LeaderboardPlayerData x, LeaderboardPlayerData y)
		{
			var scoreComparison = y.PlayerScore.CompareTo(x.PlayerScore);

			if (scoreComparison != 0)
				return scoreComparison;

			return x.IsBot switch
			{
				false when y.IsBot => -1,
				true when !y.IsBot => 1,
				_ => 0
			};
		}

		private void AssignUniquePlacesToLeaderboard(ref Dictionary<RankType, List<LeaderboardPlayerData>> botsData)
		{
			var place = 1;
			var rankOrder = new[] { RankType.RangGold, RankType.RangSilver, RankType.RangBronze };

			foreach (var rank in rankOrder)
			{
				if (botsData.TryGetValue(rank, out var list))
				{
					foreach (var item in list)
					{
						item.Place = place++;
					}
				}
			}
		}

#endregion

#region Bots

		private int GetScoreForTopics(int topics)
		{
			if (topics <= 0) return 0;
			if (topics == 1) return 100;
			if (topics == 2) return 200;
			if (topics == 3) return 400;

			return 400 + (topics - 3) * 500;
		}

		private int GetScore(int topics)
		{
			return topics switch
			{
				>= 4 => _subscriptionService.IsActiveSubscription ? 550 : 500,
				3 => _subscriptionService.IsActiveSubscription ? 250 : 200,
				_ => _subscriptionService.IsActiveSubscription ? 150 : 100,
			};
		}

		private string GetLocalizedBotName(int botId) => string.Format(NAME_BOT, botId).Translate();
		
#endregion

		private async UniTask SaveLeaderboardProgressAsync()
		{
			await _leaderboardProgressDataService.SaveLeaderboardDataAsync();
		}

#region Cheats

#if CHEATS

		public void CompletedTheme_Cheat() => CompleteSeveralTopics_Cheat(1);

		public void CompleteSeveralTopics_Cheat(int count)
		{
			ProgressData.User.CurrentTopics += count;
			ProgressData.User.Rank = ProgressData.User.CurrentTopics.GetRankByTopics();

			ProgressData.User.Score +=
				ProgressData.User.CurrentTopics == 0 ? 0 : GetScore(ProgressData.User.CurrentTopics);

			_isAnimated = true;
			SaveLeaderboardProgressAsync().Forget();
		}

		public void Reset_Cheat()
		{
			var today = DateTime.UtcNow.Date;

			ProgressData = new LeaderBoardDataProgress
			{
				User = new LeaderBoardUserData(),
				LastUpdate = today.ToTimestamp()
			};
		}

#endif

#endregion
	}

	public struct LeaderboardAnalyticsParams
	{
		public string ThemeName;
		public string ThemeID;
		public long LevelID;
		public int Level;
		public int LevelTotalMode;
	}
}
