#if !NO_NOTIFICATION
using Severex.Notifications;
#endif
using Client.DataManger.AppDataProvider;
using Client.GameLifecycle;
using Client.GameLifecycle.Data;
using Client.Gameplay;
using Client.Loading;
using Client.Managers;
using Client.RemoteConfig;
using Client.Routing;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Gameplay;
using Client.Scripts.React.Data;
using Client.Scripts.React.Providers;
using Client.Scripts.React.Providers.Migrations;
using Client.Scripts.React.Services;
using Client.Scripts.React.States;
using Client.Scripts.Routing;
using Client.Scripts.Services;
using Client.Scripts.Stages;
using Client.Scripts.Tools;
using Client.Scripts.Tutorials;
using Client.Store;
using ClientMigration.Scripts;
using Severex.Analytics;
using Severex.Core.Audio.Configs;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.Tools.Extensions;
using Severex.Core.VContainer;
using Severex.Purchasing;
using Severex.RemoteConfig;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using AnalyticsManager = Client.Analytics.AnalyticsManager;

#if CHEATS
using Client.Cheats;
using Client.Scripts.Cheats;
#endif

namespace Client.VContainer
{
	public class ClientLifetimeScope : GameLifetimeScope
	{
		[SerializeField] private SoundsConfig _soundsConfig;

		protected override void Configure(IContainerBuilder builder)
		{
			base.Configure(builder);

			builder.RegisterSingleton<ClientAdsController>();

			builder.RegisterSingleton<IapController>().As<ABaseIapController>();

			builder.RegisterInstance<RemoteInfo, IRemoteDefaultValues<RemoteKey>>(new());

			builder.RegisterInstance(_soundsConfig);

			builder.RegisterSingleton<InputHandler>();

			RegisterAnalyticsServices(builder);

#if !NO_NOTIFICATION
			builder.RegisterSingleton<LocalNotificationManager>();
			builder.RegisterSingleton<DeepLinksManager>();
#endif

			// Migration
			RegisterMigrationServices(builder);
			RegisterReactServices(builder);
			RegisterReactProviders(builder);

			// Client
			RegisterLoadingStages(builder);
			RegisterDataProviders(builder);
			RegisterDataModels(builder);
			RegisterDataServices(builder);
			RegisterGameServices(builder);
			RegisterRouting(builder);
			RegisterMainGameplay(builder);
			RegisterTutorialGameplay(builder);
			RegisterTutorialSteps(builder);
#if CHEATS
			RegisterCheats(builder);
#endif
		}

		private void RegisterAnalyticsServices(IContainerBuilder builder)
		{
			builder.RegisterSingleton<AnalyticsDevice>();
			builder.RegisterSingleton<AnalyticsManager>();
			builder.RegisterSingleton<TutorialOnboardingAnalytics>();
			builder.RegisterSingleton<GameplayProgressionAnalytics>();
			builder.RegisterSingleton<LifeSpendAnalyticsService>();
			builder.RegisterSingleton<GameOnboardingAnalytics>();
			builder.RegisterSingleton<WindowsAnalyticsService>();
			builder.RegisterSingleton<CpaConditionMetAnalyticsService>();
			builder.RegisterSingleton<NotEnoughLivesWindowOpenService>();
			builder.RegisterSingleton<BannerAnalyticsService>();
		}

		private void RegisterGameServices(IContainerBuilder builder)
		{
			builder.RegisterSingleton<DynamicInterstitialDelayService>();
			builder.RegisterSingleton<AppReloadService>();
			builder.RegisterSingleton<SettingsService>();
			builder.RegisterSingleton<DailyCompetitionService>();
			builder.RegisterSingleton<DefaultHintCurrencyManager>();
			builder.RegisterSingleton<HintNotificationHelper>();
			builder.RegisterSingleton<AlertPopupsBehaviorService>();
			builder.RegisterSingleton<RealTimeNewDayCheckService>();
		}

		private void RegisterDataProviders(IContainerBuilder builder)
		{
			builder.RegisterSingleton<GlobalReinitService>();
			builder.RegisterSingleton<ServerRequestControlHeadersService>();
			builder.RegisterSingleton<ProtobufDataProvider>();
			builder.RegisterSingleton<LevelsDataProvider>();
			builder.RegisterSingleton<ProgressDataProvider>();
			builder.RegisterSingleton<CurrentLevelProgressDataProvider>();
			builder.RegisterSingleton<DailyChallengeDataProvider>();
			builder.RegisterSingleton<LeaderboardDataProvider>();
			builder.RegisterSingleton<AssetsDataProvider>();
			builder.RegisterSingleton<UserDataProvider>();
			builder.RegisterSingleton<BotsDataProvider>();
		}

		private void RegisterDataModels(IContainerBuilder builder)
		{
		}

		private void RegisterDataServices(IContainerBuilder builder)
		{
			builder.RegisterSingleton<FeaturesStateService>();
			builder.RegisterSingleton<ThemeImagesDataService>();
			builder.RegisterSingleton<ThemesDataService>();
			builder.RegisterSingleton<UserDataService>();
			builder.RegisterSingleton<ProgressDataService>();
			builder.RegisterSingleton<CurrentLevelProgressDataService>();
			builder.RegisterSingleton<MistakesLifeDepositService>();
			builder.RegisterSingleton<CurrentLevelMistakesService>();
			builder.RegisterSingleton<DailyChallengeProgressDataService>();
			builder.RegisterSingleton<LeaderboardProgressDataService>();
			builder.RegisterSingleton<ShopService>();
			builder.RegisterSingleton<ShopDeepLinkService>();
			builder.RegisterSingleton<SpecialOfferService>();
			builder.RegisterSingleton<StatisticsDataService>();
			builder.RegisterSingleton<TutorialDataService>();
			builder.RegisterSingleton<LeaderboardDataService>();
			builder.RegisterSingleton<AssetsFabric>();
			builder.RegisterSingleton<KeyboardTypeChangeService>();
			builder.RegisterSingleton<FactImageService>();
			builder.RegisterSingleton<SubscriptionService>();
			builder.RegisterSingleton<DeepLinkDataService>();
			builder.RegisterSingleton<PurchaseRestoreStateService>();
		}

		private void RegisterLoadingStages(IContainerBuilder builder)
		{
			// Before data loading
			builder.RegisterSingleton<SessionManagerLoadingStage>();
			builder.RegisterSingleton<SetupStartupParametersLoadingStage>();
			builder.RegisterSingleton<SetupAppParametersLoadingStage>();
			builder.RegisterSingleton<InitializeAnalyticsLoadingStage>();
			builder.RegisterSingleton<FirebaseModuleValuesOverrideStage>();

			// Before Data Loading + 1 -> Migration React to Unity
			builder.RegisterSingleton<MigrationReactToUnityState>();

			// Before Localization And Fonts Ready
			
			//Before Gdpr Show
			builder.RegisterSingleton<InitCpaAnalyticsLoadingStage>();

			// After Remote Initialized
			builder.RegisterSingleton<FeaturesServiceInitializeStage>();

			// After GDPR accepted
			builder.RegisterSingleton<TimeLivesAnalyticsLoadingStage>();
			builder.RegisterSingleton<InitProvidersFoldersLoadingStage>();
			builder.RegisterSingleton<LoadGameProgressStage>();
			builder.RegisterSingleton<DeepLinkInitializeStage>();

			// After GDPR accepted + 1
			builder.RegisterSingleton<SetupUserIdLoadingStage>();

			// Before loading game scene
			builder.RegisterSingleton<UserDataServiceInitializeStage>();
			builder.RegisterSingleton<CheckSupportedLanguageStage>();
			builder.RegisterSingleton<InitLocalDataServicesLoadingStage>();
			builder.RegisterSingleton<InitServerDependedServicesStage>();

			// Loading game scene
			builder.RegisterSingleton<LoadGameSceneLoadingStage>();

			// After loading game scene
			builder.RegisterSingleton<WaitForDataLoadingStage>();
			builder.RegisterSingleton<SetupInstantiateManagerLoadingStage>();
			builder.RegisterSingleton<FacebookInitLoadingStage>();
			builder.RegisterSingleton<PendingMistakesLivesLoadingStage>();

			// Start game
			builder.RegisterSingleton<StartGameLoadingStage>();

			// AfterGameStarted
			builder.RegisterSingleton<FirstLaunchInitServerDependedServicesStage>();

			// After splash hidden
			builder.RegisterSingleton<FinalInitializationLoadingStage>();
		}

		private void RegisterRouting(IContainerBuilder builder)
		{
			builder.RegisterSingleton<MenuRouting>();
			builder.RegisterSingleton<AppRouting>();
			builder.RegisterSingleton<DeeplinkRouting>();
			builder.RegisterSingleton<GameplayRouting>();
			builder.RegisterSingleton<NotificationsRouting>();
			builder.RegisterSingleton<OpsRouting>();
		}

		private void RegisterTutorialGameplay(IContainerBuilder builder)
		{
			var context = new TutorialGameplayContext();
			var gameplay = new TutorialGameplay();
			var stateMachine = new TutorialGameplayStateMachine();
			var scope = new Scope(stateMachine, gameplay, context);
			builder.RegisterComponent(stateMachine).AsSelf().As<IPostInitializable>().WithParameter(scope);
			builder.RegisterComponent(gameplay).WithParameter(scope).AsSelf();
			builder.RegisterComponent(context).AsSelf();
		}

		private void RegisterMainGameplay(IContainerBuilder builder)
		{
			var context = new MainGameplayContext();
			var gameplay = new MainGameplay();
			var stateMachine = new MainGameplayStateMachine();
			var scope = new Scope(stateMachine, gameplay, context);
			builder.RegisterComponent(stateMachine).AsSelf().As<IPostInitializable>().WithParameter(scope);
			builder.RegisterComponent(gameplay).WithParameter(scope).AsSelf();
			builder.RegisterComponent(context).AsSelf();
		}

		private void RegisterTutorialSteps(IContainerBuilder builder)
		{
			builder.RegisterSingleton<TellEnteringLetterIntroPhraseTutorial>();
			builder.RegisterSingleton<GreenKeyboardLettersTutorial>();
			builder.RegisterSingleton<UsedHintTutorial>();
			builder.RegisterSingleton<ExplanationMistakesTutorial>();
		}

		private void RegisterMigrationServices(IContainerBuilder builder)
		{
#if UNITY_ANDROID
			builder.Register<AndroidLocalStorage>(Lifetime.Singleton)
				   .As<IAsyncLocalStorage>();
#elif UNITY_IOS
			builder.Register<IOSLocalStorage>(Lifetime.Singleton)
			       .As<IAsyncLocalStorage>();
#endif

			builder.RegisterSingleton<MigrationReactToUnityService>();
		}

		private void RegisterReactServices(IContainerBuilder builder)
		{
			builder.RegisterSingleton<ReactAnalyticsService>();
		}

		private void RegisterReactProviders(IContainerBuilder builder)
		{
			builder.RegisterSingleton<ReactLevelProgressProvider>();
			builder.RegisterSingleton<MigrationUserDataProvider>();
			builder.RegisterSingleton<MigrationThemeProvider>();
			builder.RegisterSingleton<MigrationLeaderboardProvider>();
			builder.RegisterSingleton<MigrationRemoteConfigProvider>();
			builder.RegisterSingleton<MigrationAnalyticsProvider>();
			builder.RegisterSingleton<MigrationSubscriptionProvider>();
			builder.RegisterSingleton<MigrationLivesProvider>();
		}

#if CHEATS
		private void RegisterCheats(IContainerBuilder builder)
		{
			builder.RegisterSingleton<AudioGlobalCheats>();
#if !NO_LUNAR
			builder.RegisterSingleton<LunarConsoleGlobalCheats>();
#endif
			builder.RegisterSingleton<CommonCheats>();
			builder.RegisterSingleton<ThemesCheats>();
			builder.RegisterSingleton<RemoteConfigCheats>();
			builder.RegisterSingleton<LeaderboardCheats>();
			builder.RegisterSingleton<TutorialCheats>();
			builder.RegisterSingleton<WindowPopupTestingCheats>();
			builder.RegisterSingleton<LivesCheats>();
			builder.RegisterSingleton<SubscriptionCheats>();
			builder.RegisterSingleton<AdsCheats>();
#if RT_DEV
			builder.RegisterSingleton<CoreDevScreenshotsProvider>();
			builder.RegisterSingleton<TutorialDevScreenshotsProvider>();
			builder.RegisterSingleton<PlayerMetaDevScreenshotsProvider>();
			builder.RegisterSingleton<PopupsDevScreenshotsProvider>();
			builder.RegisterSingleton<GameplayLevelTutorialsDevScreenshotsProvider>();
			builder.RegisterSingleton<ClientDevScreenshots>();
#endif
			builder.RegisterSingleton<CrashCheats>();
		}
#endif
	}
}
