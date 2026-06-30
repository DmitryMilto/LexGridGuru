using Client.Routing;
using Client.Scripts.Analytics;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Game.Loadings;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Audio;
using Severex.Core.Signaling.Base;
using Severex.Core.Tools;
using Severex.Core.Windows;
using VContainer;

namespace Client.Scripts.Routing
{
	public class MenuRouting
	{
		private GameplayRouting _gameplay;
		private WindowsManager _windowsManager;
		private SettingsService _settingsService;
		private MenuWindow _menuWindow;
		private StatisticsDataService _statisticsDataService;
		private MainMenuOpenedSignalProducer _mainMenuOpened;
		private ThemesDataService _themesDataService;
		private LeaderboardDataService _leaderboardDataService;
		private AudioManager _audioManager;

		private int _nextLevelNumber;
		private ProgressDataService _progressDataService;
		private CurrentLevelProgressDataService _currentLevelProgressDataService;
		private FeaturesStateService _featuresStateService;
		private ShopService _shopService;
		private ThemeImagesDataService _themeImagesDataService;
		private AlertPopupsBehaviorService _alertPopupsBehaviorService;
		private SubscriptionService _subscriptionService;
		private AppReloadService _appReloadService;
		private WindowsAnalyticsService _windowsAnalyticsService;
		private long _currentThemeKey;

#if RT_DEV && CHEATS
		public static MenuRouting CheatInstance { get; private set; }
#endif

		[Inject]
		public void Construct(WindowsManager windowsManager, SettingsService settingsService, GameplayRouting gameplay,
							  StatisticsDataService statisticsDataService,
							  MainMenuOpenedSignalProducer mainMenuOpened, ThemesDataService themeDataService,
							  ProgressDataService progressDataService,
							  CurrentLevelProgressDataService currentLevelProgressDataService,
							  LeaderboardDataService leaderboardDataService,
							  FeaturesStateService featuresStateService, ShopService shopService,
							  ThemeImagesDataService themeImagesDataService,
							  AlertPopupsBehaviorService alertPopupsBehaviorService,
							  SubscriptionService subscriptionService,
							  AppReloadService appReloadService, WindowsAnalyticsService windowsAnalyticsService,
							  AudioManager audioManager)

		{
#if RT_DEV && CHEATS
			CheatInstance = this;
#endif
			_windowsManager = windowsManager;
			_settingsService = settingsService;
			_gameplay = gameplay;
			_statisticsDataService = statisticsDataService;
			_mainMenuOpened = mainMenuOpened;
			_themesDataService = themeDataService;
			_progressDataService = progressDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_leaderboardDataService = leaderboardDataService;
			_featuresStateService = featuresStateService;
			_shopService = shopService;
			_themeImagesDataService = themeImagesDataService;
			_alertPopupsBehaviorService = alertPopupsBehaviorService;
			_subscriptionService = subscriptionService;
			_appReloadService = appReloadService;
			_audioManager = audioManager;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void AddListenerForReinit()
		{
			_appReloadService.OnAppReInit += OpenMenuWindow;
		}

		public void OpenMenuWindow()
		{
			AdditionalParamsProvider.SetData(ModeType.Main);
			DDebug.Log("[MenuRouting] OpenMenuWindow is called");
			_themesDataService.CheckLastUpdateOfCurrentThemeAsync().Forget();
			DDebug.Log("[MenuRouting] GetThemeViewData is called");
			var currentMenuViewData = GetThemeViewData();
			_menuWindow = _windowsManager.GetWindow<MenuWindow>();
			_menuWindow.OnOpened += OpenPopupAfterOpenMenuWindow;
			_menuWindow.OnPlayClickSound += PlayAudioClick;
			_menuWindow.OnOpened += SendAnalyticsEvent;
			_windowsManager.ReplaceCurrent(_menuWindow);
			SetThemeEntryPointImageAsync(_currentThemeKey).Forget();
			var currentLevel = _progressDataService.ProgressData.TotalCompletedThemesLevels;

			_menuWindow.Initialize(currentMenuViewData, currentLevel + 1,
				_currentLevelProgressDataService.WasProgressCurrentLevel());

			ChangeBuyNoAds(_shopService.IsNoAds);

			_shopService.OnChangeFreeHint += InitShopButtons;
			_shopService.OnChangedNoAds += ChangeBuyNoAds;

			_menuWindow.MainTopPanel.OnClick += PlayAudioClick;
			_menuWindow.MainTopPanel.NoAdsButton.onClick.AddListener(BuyNoAdsTopPanel);

			_menuWindow.MainTopPanel.SettingsButton.onClick.AddListener(OnClickSettings);

			_menuWindow.PlayButton.onClick.AddListener(StartButtonTouchAnalyticsFromMenu);
			_menuWindow.PlayButton.onClick.AddListener(StartGameWithInternetChecking);
			_menuWindow.NoAdsButton.onClick.AddListener(BuyNoAds);
			_menuWindow.FreeGiftButton.onClick.AddListener(OpenShopFromFreeGift);
			_menuWindow.MainTopPanel.LeaderboardPanel.LeaderboardButton.onClick.AddListener(OnClickLeaderboard);
			_menuWindow.MainTopPanel.StatisticsButton.onClick.AddListener(OnClickStatistics);
			_menuWindow.ThemeEntryPointView.StartGame.onClick.AddListener(OmShowStartGame);
			_themeImagesDataService.OnAppConfigFetched += HandleFetchConfigInRealTime;

			if (string.IsNullOrEmpty(currentMenuViewData.MenuThemeViewData.ThemeName))
				_themesDataService.OnFirstThemeLoaded += UpdateInfoOnMain;

			_menuWindow.MainTopPanel.LeaderboardPanel.Initialize(_leaderboardDataService.GetPlaceUser());
			_menuWindow.ShopButton.onClick.AddListener(OpenShopFromMenu);

			_mainMenuOpened.SendSignal();
			_menuWindow.OnHidden += RemoveAllMenuListeners;
			_menuWindow.MainTopPanel.LivesCurrencyPanel.OnActivate();
		}

		private void BuyNoAdsTopPanel()
		{
			_shopService.BuyNoAds(GameConstants.PurchasePlacement.RemoveAdsMainButton);
		}

		private void BuyNoAds()
		{
			PlayAudioClick();
			_shopService.BuyNoAds(GameConstants.PurchasePlacement.RemoveAdsMainButton);
		}

		private void OpenShopFromFreeGift()
		{
			PlayAudioClick();
			_shopService.OpenShopWindow("main_free_gift");
		}

		private void OpenShopFromMenu()
		{
			PlayAudioClick();
			_shopService.OpenShopWindow("main");
		}

		private void PlayAudioClick()
		{
			_audioManager?.Sfx.Play(AudioKeys.click);
		}

		private void HandleFetchConfigInRealTime()
		{
			_menuWindow.ThemeEntryPointView.EnableLoader();

			_themesDataService.OnAllThemesLoaded += SetCurrentThemeKey;

			void SetCurrentThemeKey()
			{
				DDebug.Log("[MenuRouting] SetCurrentThemeKey after fetch config in real time");
				_currentThemeKey = _themesDataService.GetCurrentLoadedTheme().Key;
				_themesDataService.OnAllThemesLoaded -= SetCurrentThemeKey;
				SetThemeEntryPointImageAsync(_currentThemeKey).Forget();
			}
		}

		private void UpdateInfoOnMain()
		{
			var themeData = _themesDataService.GetCurrentLoadedTheme();

			DDebug.Log(themeData == null
						   ? "[MenuRouting] UpdateInfoOnMain theme is null"
						   : $"\n1.{themeData.Name}" +
							 $"\n2.key: {themeData.Key}" +
							 $"\n3. group key: {themeData.GroupKey}");

			_currentThemeKey = themeData.Key;
			_menuWindow.ThemeEntryPointView.SetTitle(themeData.Name);
		}

		private void HandleImagesLoading(long themeKey)
		{
			DDebug.Log(
				$"[MenuRouting] HandleImagesLoading for themeKey: {themeKey}, currentThemeKey: {_currentThemeKey}");

			if (themeKey != _currentThemeKey) return;
			TrySetImage().Forget();

			return;

			async UniTask TrySetImage()
			{
				var image = await _themeImagesDataService.GetBigImage(themeKey);

				if (image == null || _menuWindow == null) return;

				_menuWindow.ThemeEntryPointView.SetIcon(image);
				_menuWindow.ThemeEntryPointView.DisableLoader();
				_themeImagesDataService.OnSomeImageLoaded -= HandleImagesLoading;
			}
		}

		private async UniTask SetThemeEntryPointImageAsync(long themeKey)
		{
			var image = await _themeImagesDataService.GetBigImage(themeKey);

			DDebug.Log(
				$"[MenuRouting] SetThemeEntryPointImageAsync for themeKey: {themeKey}, image is null: {image == null}");

			if (!_menuWindow) return;

			if (image)
			{
				_menuWindow.ThemeEntryPointView.SetIcon(image);
				_menuWindow.ThemeEntryPointView.DisableLoader();

				DDebug.Log($"[MenuRouting] SetThemeEntryPointImageAsync image was set for {themeKey}");

				return;
			}

			_menuWindow.ThemeEntryPointView.EnableLoader();

			// second unsubscribe inside service method
			_themeImagesDataService.OnSomeImageLoaded += HandleImagesLoading;
		}

		private void OpenPopupAfterOpenMenuWindow()
		{
			_subscriptionService.TryGiveHintsForSubscription();
		}

		private void InitShopButtons(bool isFreeHintAvailable)
		{
			_menuWindow.FreeGiftButton.gameObject.SetActive(isFreeHintAvailable);
			_menuWindow.NoAdsButton.gameObject.SetActive(!isFreeHintAvailable && !_shopService.IsNoAds);
		}

		private void SendAnalyticsEvent()
		{
			_windowsAnalyticsService.SendOpenMenuWindow();
		}

		private void ChangeBuyNoAds(bool isNoAds)
		{
			DDebug.Log($"[MenuRouting] ChangeBuyNoAds: isNoAds = {isNoAds}");
			InitShopButtons(_shopService.IsFreeHintAvailable);

			var shouldHide = (isNoAds || _subscriptionService.IsActiveSubscription);
			_menuWindow.MainTopPanel.NoAdsButton.gameObject.SetActive(!shouldHide);

			DDebug.Log($"[MenuRouting] ChangeBuyNoAds: shouldHide = {shouldHide}, \n " +
					   $"No Ads: {isNoAds}, Subscription: {_subscriptionService.IsActiveSubscription})");
		}

		private void StartGameWithInternetChecking()
		{
			PlayAudioClick();
			LoadingLevelPopup loadingLevelPopup = null;

			if (!NetworkConnectionChecker.IsConnected)
			{
				_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.StartLevel);

				return;
			}

			if (!_themesDataService.IsThemeLoaded)
			{
				loadingLevelPopup =
					_alertPopupsBehaviorService.ShowLoadingLevelsPopup(NoInternetPlace.StartLevel,
						RemoveListenerFromLoad);

				_themesDataService.OnFirstThemeLoaded += SomethingLoaded;

				return;
			}

			StartGame();

			void RemoveListenerFromLoad()
			{
				_themesDataService.OnFirstThemeLoaded -= SomethingLoaded;
			}

			void SomethingLoaded()
			{
				if (loadingLevelPopup != null) _windowsManager.Close(loadingLevelPopup);
				_themesDataService.OnFirstThemeLoaded -= SomethingLoaded;
				StartGame();
			}
		}

		private void StartGame()
		{
			BlockRaycastForASecond().Forget();
			_gameplay.StartGame(!_currentLevelProgressDataService.WasProgressCurrentLevel(),
				GameConstants.Analytics.PlacementNames.MainScreen,
				widgetsForForward: _menuWindow.MainTopPanel.WidgetForFront);
		}

		private void OmShowStartGame()
		{
			PlayAudioClick();
			var popup = _windowsManager.GetWindow<StartGamePopup>();
			var currentLevel = _progressDataService.ProgressData.TotalCompletedThemesLevels;
			popup.StartGameButton.onClick.AddListener(StartButtonTouchAnalyticsFromPopup);
			popup.StartGameButton.onClick.AddListener(StartGameWithInternetChecking);
			popup.Initialize(currentLevel + 1, _currentLevelProgressDataService.WasProgressCurrentLevel());

			_windowsManager.Open(popup);
		}

		private void StartButtonTouchAnalyticsFromPopup() => SendButtonTouchAnalytics("start_game_popup");
		private void StartButtonTouchAnalyticsFromMenu() => SendButtonTouchAnalytics("main_screen");

		private void SendButtonTouchAnalytics(string placement)
		{
			var analyticParams = _themesDataService.GetParamsForAnalytics();

			var type = _currentLevelProgressDataService.WasProgressCurrentLevel() ? "game_continue" : "game_start";

			_windowsAnalyticsService.SendGameStartTouch(analyticParams.themeName, analyticParams.themeID,
				analyticParams.levelID, analyticParams.level, type, placement);
		}

		private async UniTaskVoid BlockRaycastForASecond()
		{
			_menuWindow.ContentCanvasGroup.blocksRaycasts = false;
			await UniTask.WaitForSeconds(1);

			if (_menuWindow)
				_menuWindow.ContentCanvasGroup.blocksRaycasts = true;
		}

		private void OnClickSettings() => _settingsService.OpenSettingsWindow(Place.MenuWindow);

		private void OnClickLeaderboard()
		{
			PlayAudioClick();
			var analyticParams = _themesDataService.GetParamsForAnalytics();

			var analyticsLeaderboardData = new LeaderboardAnalyticsParams()
			{
				ThemeName = analyticParams.themeName,
				ThemeID = analyticParams.themeID.ToString(),
				LevelID = analyticParams.levelID,
				Level = analyticParams.level,
				LevelTotalMode = _themesDataService.QuantityCompletedLevels
			};

			_leaderboardDataService.OpenLeaderboardWindow(Place.MenuWindow,
				_currentLevelProgressDataService.WasProgressCurrentLevel(),
				openPreviousWindow: OpenMenuWindow, analyticsParams: analyticsLeaderboardData);
		}

		private void OnClickStatistics()
		{
			_statisticsDataService.OpenWindowStatistics();
		}

		private void RemoveAllMenuListeners()
		{
			if (!_menuWindow) return;

			_menuWindow.HideTooltip();
			_menuWindow.OnHidden -= RemoveAllMenuListeners;
			DDebug.Log("[MenuRouting] Remove all menu listeners");
			_menuWindow.OnOpened -= OpenPopupAfterOpenMenuWindow;
			_menuWindow.OnOpened -= SendAnalyticsEvent;
			_menuWindow.MainTopPanel.OnClick -= PlayAudioClick;
			_menuWindow.OnPlayClickSound -= PlayAudioClick;
			_menuWindow.MainTopPanel.SettingsButton.onClick.RemoveAllListeners();
			_menuWindow.PlayButton.onClick.RemoveAllListeners();
			_menuWindow.MainTopPanel.LeaderboardPanel.LeaderboardButton.onClick.RemoveAllListeners();
			_menuWindow.MainTopPanel.NoAdsButton.onClick.RemoveAllListeners();
			_menuWindow.ShopButton.onClick.RemoveAllListeners();
			_menuWindow.NoAdsButton.onClick.RemoveAllListeners();
			_menuWindow.FreeGiftButton.onClick.RemoveAllListeners();
			_menuWindow.MainTopPanel.StatisticsButton.onClick.RemoveListener(OnClickStatistics);
			_menuWindow.ThemeEntryPointView.StartGame.onClick.RemoveListener(OmShowStartGame);

			_shopService.OnChangeFreeHint -= InitShopButtons;
			_shopService.OnChangedNoAds -= ChangeBuyNoAds;
			_themesDataService.OnFirstThemeLoaded -= UpdateInfoOnMain;
			_themeImagesDataService.RemoveAllListenersOnLoadingEvent();
			_themeImagesDataService.UnloadBigImage();
			_menuWindow.MainTopPanel?.LivesCurrencyPanel?.OnDeactivate();
		}

		private MenuWindowViewData GetThemeViewData()
		{
			DDebug.Log($"[MenuRouting] GetThemeViewData IsThemeLoaded: {_themesDataService.IsThemeLoaded}");

			if (!_themesDataService.IsThemeLoaded) // for first launch if levels not loaded
			{
				return new MenuWindowViewData()
				{
					MenuThemeViewData = new MenuThemeViewData
					{
						ThemeKey = 0,
						ThemeName = "",
						CountOfLevels = 5,
						LastCompletedLevelIndex = 1
					}
				};
			}

			var loadedTheme = _themesDataService.GetCurrentLoadedTheme();

			DDebug.Log(loadedTheme == null
						   ? "[MenuRouting] GetThemeViewData: NULL"
						   : "[MenuRouting] GetThemeViewData for theme: " +
							 $"\n1.{loadedTheme?.Name}" +
							 $"\n2.key: {loadedTheme?.Key}" +
							 $"\n3. group key: {loadedTheme?.GroupKey}");

			if (loadedTheme == null)
			{
				return new MenuWindowViewData();
			}

			_currentThemeKey = loadedTheme.Key;

			return new MenuWindowViewData
			{
				MenuThemeViewData = new MenuThemeViewData
				{
					ThemeKey = loadedTheme.Key,
					ThemeName = loadedTheme.Name,
					CountOfLevels =
						loadedTheme.Levels.Count == 4 ? 5 : loadedTheme.Levels.Count,
					LastCompletedLevelIndex = _themesDataService.CurrentThemeLevelIndex +
											  (loadedTheme.Levels.Count == 4 ? 1 : 0),
				},
			};
		}
	}

	public struct MenuWindowViewData
	{
		public MenuThemeViewData MenuThemeViewData;
	}

	public struct MenuThemeViewData
	{
		public long ThemeKey;
		public string ThemeName;
		public int CountOfLevels;
		public int LastCompletedLevelIndex;
	}
}
