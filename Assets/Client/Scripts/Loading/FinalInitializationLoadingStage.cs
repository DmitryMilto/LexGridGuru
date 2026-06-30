using System.Threading;
using Client.Managers;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Wrappers.StatusBar;
using Severex.Modules.Base;
using Severex.Vibration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Client.Loading
{
	[UsedImplicitly]
	public class FinalInitializationLoadingStage : ALoadingStage
	{
		private readonly ClientAdsController _adsController;
		private readonly IVibrationManager _vibrationManager;
		private readonly UserDataService _userDataService;
		private readonly DynamicInterstitialDelayService _dynamicInterstitialDelayService;
		private readonly ThemesDataService _themesDataService;
		private readonly RealTimeNewDayCheckService _realTimeNewDayCheckService;
		private readonly DailyChallengeProgressDataService _dailyChallengeProgressDataService;
		private readonly LeaderboardDataService _leaderboardDataService;
		private readonly CpaConditionMetAnalyticsService _cpaConditionMetAnalyticsService;

		public override int Priority => LoadingPriorities.AfterSplashHidden;

		public FinalInitializationLoadingStage(IVibrationManager vibrationManager,
											   DynamicInterstitialDelayService dynamicInterstitialDelayService,
											   UserDataService userDataService,
											   ThemesDataService themesDataService,
											   DailyChallengeProgressDataService dailyChallengeProgressDataService,
											   RealTimeNewDayCheckService realTimeNewDayCheckService,
											   LeaderboardDataService leaderboardDataService,
											   CpaConditionMetAnalyticsService cpaConditionMetAnalyticsService,
											   ClientAdsController adsController)
		{
			_vibrationManager = vibrationManager;
			_dynamicInterstitialDelayService = dynamicInterstitialDelayService;
			_userDataService = userDataService;
			_themesDataService = themesDataService;
			_realTimeNewDayCheckService = realTimeNewDayCheckService;
			_dailyChallengeProgressDataService = dailyChallengeProgressDataService;
			_leaderboardDataService = leaderboardDataService;
			_cpaConditionMetAnalyticsService = cpaConditionMetAnalyticsService;
			_adsController = adsController;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			StatusBarWrapper.SetActive(true, StatusBarTheme.Black);
			_adsController.Initialize();
			_dynamicInterstitialDelayService.Initialize();

			_userDataService.OnCompletedLevelsWasIncreased += _dynamicInterstitialDelayService.UpdateDefaultInterByLevel;

			_vibrationManager.Init();
			AddListenersForNewDayDetectedInRealTime();
			_realTimeNewDayCheckService.Init();

			// _audioManager.Ambient.Play(AudioKeys.menu, FadeParams.Linear(1f));

			SceneManager.UnloadSceneAsync((int)Scene.Initialize, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
			Resources.UnloadUnusedAssets();

			return UniTask.CompletedTask;
		}

		private void AddListenersForNewDayDetectedInRealTime()
		{
			// order is important
			_realTimeNewDayCheckService.OnNewDayDetectedInRealTime += _dailyChallengeProgressDataService.HandleNewDayInRealTime;
			_realTimeNewDayCheckService.OnNewDayDetectedInRealTime += _themesDataService.HandleNewDayInRealTime;
			_realTimeNewDayCheckService.OnNewDayDetectedInRealTime += _leaderboardDataService.HandleNewDayInRealTime;
			_realTimeNewDayCheckService.OnNewDayDetectedInRealTime += _cpaConditionMetAnalyticsService.HandleNewDayInRealTime;
		}
	}
}
