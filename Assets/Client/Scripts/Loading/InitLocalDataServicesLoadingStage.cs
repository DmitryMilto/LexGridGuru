using System.Threading;
using Client.Localizations;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class InitLocalDataServicesLoadingStage : ALoadingStage
	{
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		private readonly DailyChallengeProgressDataService _dailyChallengeProgressDataService;
		private readonly ProgressDataService _progressDataService;
		private readonly LeaderboardProgressDataService _leaderboardProgressDataService;
		private readonly TutorialDataService _tutorialDataService;
		private readonly LeaderboardDataService _leaderboardDataService;
		private readonly ShopService _shopService;
		private readonly SpecialOfferService _specialOfferService;
		private readonly SubscriptionService _subscriptionService;
		private readonly AppReloadService _appReloadService;

		public override int Priority =>
			ClientLoadingPriorities.INIT_LOCAL_DATA_SERVICES_BEFORE_LOADING_GAME_SCENE; // 1702

		public InitLocalDataServicesLoadingStage(ProgressDataService progressDataService,
												 CurrentLevelProgressDataService currentLevelProgressDataService,
												 DailyChallengeProgressDataService dailyChallengeProgressDataService,
												 LeaderboardProgressDataService leaderboardProgressDataService,
												 LeaderboardDataService leaderboardDataService,
												 FeaturesStateService featuresStateService,
												 TutorialDataService tutorialDataService,
												 ShopService shopService,
												 SpecialOfferService specialOfferService,
												 SubscriptionService subscriptionService,
												 AppReloadService appReloadService)
		{
			_progressDataService = progressDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_dailyChallengeProgressDataService = dailyChallengeProgressDataService;
			_leaderboardProgressDataService = leaderboardProgressDataService;

			_leaderboardDataService = leaderboardDataService;
			_tutorialDataService = tutorialDataService;
			_shopService = shopService;
			_specialOfferService = specialOfferService;
			_subscriptionService = subscriptionService;
			_appReloadService = appReloadService;
		}

		public override async UniTask LoadAsync(CancellationToken token)
		{
			_subscriptionService.LoadData().Forget();
			_subscriptionService.AddListener();

			_shopService.LoadData();
			_shopService.AddListeners();

			_specialOfferService.LoadData();
			_specialOfferService.AddListener();

			await _leaderboardProgressDataService.LoadDataAsync(AppLocalization.CurrentLanguage);
			await _dailyChallengeProgressDataService.LoadDataAsync(AppLocalization.CurrentLanguage);
			await _currentLevelProgressDataService.LoadDataAsync(AppLocalization.CurrentLanguage);
			await _progressDataService.LoadDataAsync(AppLocalization.CurrentLanguage);
			await _tutorialDataService.LoadDataAsync();

			_leaderboardDataService.LoadData();
			_leaderboardDataService.AddListener();
			_appReloadService.OnAppReloadAfterNewSession += _dailyChallengeProgressDataService.ClearTempProgressDataIfRequired;
			_appReloadService.OnAppReloadAfterNewSession += _leaderboardDataService.StartNewDayIfRequired;
		}
	}
}
