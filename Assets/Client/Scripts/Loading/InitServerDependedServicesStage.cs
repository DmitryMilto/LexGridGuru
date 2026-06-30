using System.Threading;
using Client.Managers;
using Client.Scripts.Analytics;
using Client.Scripts.Data.Features;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools;
using Severex.Modules.Base;

namespace Client.Loading
{
	public class InitServerDependedServicesStage : ALoadingStage
	{
		private readonly ThemesDataService _themesDataService;
		private readonly FeaturesStateService _featuresStateService;
		private readonly ThemeImagesDataService _themeImagesDataService;
		protected readonly LocalNotificationManager LocalNotificationManager;
		private readonly AppReloadService _appReloadService;

		// todo: migration unity -> react
		// private readonly ReactDailyGoalsService _reactGoalsService;
		// private readonly ReactThemesDataService _reactThemesService;

		public InitServerDependedServicesStage(ThemesDataService themesDataService,
											   FeaturesStateService featuresStateService,
											   LocalNotificationManager localNotificationManager,
											   ThemeImagesDataService themeImagesDataService,
											   AppReloadService appReloadService)
		{
			_themesDataService = themesDataService;
			_featuresStateService = featuresStateService;
			LocalNotificationManager = localNotificationManager;
			_themeImagesDataService = themeImagesDataService;
			_appReloadService = appReloadService;
		}

		public override int Priority =>
			ClientLoadingPriorities.INIT_SERVER_DEPENDED_SERVICES_BEFORE_LOADING_GAME_SCENE; // 1703

		public override async UniTask LoadAsync(CancellationToken token)
		{
			if (CheckSupportedLanguageStage.CHOSEN_ON_THIS_SESSION) return;
			await LoadWithInternetConnectionAsync();
		}

		private async UniTask LoadWithInternetConnectionAsync()
		{
			LoadNotification();
			await LoadAsync();
		}

		protected async UniTask LoadAsync()
		{
			GlobalReinitService.AddReinitableEntity(_themeImagesDataService);
			_themesDataService.LoadDataAsync().Forget();
			_themesDataService.AddListeners();
			_appReloadService.OnAppReloadAfterNewSession += _themesDataService.LoadCompletedThemes;
			
			// TODO: uncomment for add features
			// _appReloadService.OnAppReloadAfterNewSession += FeatureReloadAfterNewSession;
			
			// _featuresStateService.OnFeatureStateChangedAfterFirebaseConfigFetch += EnableFeatureIfRequired;
			// _featuresStateService.OnFeatureStateChangedAfterLocalReinit += ListenerFeatureStateChange;

			AdditionalParamsProvider.SetServices(_themesDataService);
		}

		// private void FeatureReloadAfterNewSession()
		// {
		// 	//
		// }
		//
		// private void EnableFeatureIfRequired(FeatureType featureType, bool featureState)
		// {
		// 	switch (featureType)
		// 	{
		// 		default:
		// 			return;
		// 	}
		// }
		//
		// private void ListenerFeatureStateChange(FeatureType featureType, bool featureEnable)
		// {
		// 	switch (featureType)
		// 	{
		// 		default:
		// 			return;
		// 	}
		// }

		protected void LoadNotification()
		{
#if !NO_NOTIFICATION
			LocalNotificationManager.LoadData();
			LocalNotificationManager.AddListener();
#endif
		}
	}
}
