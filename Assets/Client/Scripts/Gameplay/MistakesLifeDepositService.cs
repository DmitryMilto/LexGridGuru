using System;
using Client.GameLifecycle.Data;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Lives;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;

namespace Client.Scripts.Gameplay
{
	[UsedImplicitly]
	public class MistakesLifeDepositService
	{
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		private readonly ProgressDataService _progressDataService;
		private readonly ThemesDataService _themesDataService;
		private readonly LivesController _livesController;
		private readonly LivesDataModel _livesDataModel;
		private readonly LifeSpendAnalyticsService _lifeSpendAnalyticsService;

		public MistakesLifeDepositService(CurrentLevelProgressDataService currentLevelProgressDataService,
										  ProgressDataService progressDataService,
										  ThemesDataService themesDataService,
										  LivesController livesController,
										  LivesDataModel livesDataModel,
										  LifeSpendAnalyticsService lifeSpendAnalyticsService)
		{
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_progressDataService = progressDataService;
			_themesDataService = themesDataService;
			_livesController = livesController;
			_livesDataModel = livesDataModel;
			_lifeSpendAnalyticsService = lifeSpendAnalyticsService;
		}

		public void PutLifeOnDepositIfNeeded()
		{
			if (!_livesController.IsActivated) return;
			if (_currentLevelProgressDataService.GetMistakesCount() < CurrentLevelMistakesService.MaxMistakesCount) return;
			if (_livesDataModel.HasLiveOnDeposit) return;

			_livesDataModel.SetHasLifeOnDeposit(true);
			_livesDataModel.Save();
		}

		public void ClearDepositIfMistakesResolved()
		{
			if (_currentLevelProgressDataService.GetMistakesCount() >= CurrentLevelMistakesService.MaxMistakesCount) return;
			if (!_livesDataModel.HasLiveOnDeposit) return;

			ClearDeposit();
		}

		public void ResolvePenaltyAfterColdStart()
		{
			if (!HasPendingMistakesPenalty()) return;
			if (!_livesController.IsActivated) return;

			// LivesController.Initialize() already settles the deposit on cold app start.
			if (_livesDataModel.HasLiveOnDeposit) return;

			ResetLevelProgress();
		}

		public void ResolvePenaltyAfterNewSession()
		{
			if (!HasPendingMistakesPenalty()) return;
			if (!_livesController.IsActivated) return;

			if (_livesDataModel.HasLiveOnDeposit)
			{
				SettleDepositLikeLivesController();
			}

			if (!_livesDataModel.HasLiveOnDeposit)
			{
				ResetLevelProgress();
			}
		}

		private bool HasPendingMistakesPenalty() =>
			_currentLevelProgressDataService.CurrentLevelProgressData?.Mistakes >=
			CurrentLevelMistakesService.MaxMistakesCount;

		private void SettleDepositLikeLivesController()
		{
			var restoreTime = RemoteConfigManager.GetInt(CoreModuleRemoteKey.lives_restore_time);
			if (restoreTime <= 0)
			{
				ClearDeposit();
				return;
			}

			if ((DateTime.Now - _livesDataModel.DepositDateTime).TotalSeconds < restoreTime)
			{
				var isRestoring = _livesDataModel.LastRestoreTime != DateTime.MinValue;

				if (_livesController.TryUse())
				{
					_lifeSpendAnalyticsService.SendLevelSpend(GetCurrentStartArgsForAnalytics());
				}

				if (!isRestoring)
				{
					_livesDataModel.LastRestoreTime = _livesDataModel.DepositDateTime;
				}
			}

			ClearDeposit();
		}

		private StartArgs GetCurrentStartArgsForAnalytics()
		{
			var progressData = _progressDataService.ProgressData;
			var levelIndex = progressData?.CurrentThemeLevelIndex ?? 0;
			var theme = _themesDataService.GetCurrentLoadedTheme();
			var level = theme?.Levels != null && levelIndex >= 0 && levelIndex < theme.Levels.Count
							? theme.Levels[levelIndex]
							: null;

			return new StartArgs
			{
				LevelIndex = levelIndex + 1,
				ThemeName = theme?.Name,
				ThemeId = theme?.Key.ToString(),
				LevelId = level?.Key ?? 0,
				LevelTotalMode = progressData?.TotalCompletedThemesLevels ?? 0,
			};
		}

		private void ResetLevelProgress()
		{
			_currentLevelProgressDataService.ResetCurrentLevelProgressData();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}

		private void ClearDeposit()
		{
			_livesDataModel.SetHasLifeOnDeposit(false);
			_livesDataModel.Save();
		}
	}
}
