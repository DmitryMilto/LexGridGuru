using System;
using System.Collections.Generic;
using Client.Scripts.Analytics;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay.Mistakes;
using Client.Scripts.Windows.Popovers;
using Cysharp.Threading.Tasks;
using Severex.Ads;
using Severex.Core.DataModel;
using Severex.Core.Windows;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;
using UnityEngine.Events;

namespace Client.Scripts.Gameplay
{
	public class CurrentLevelMistakesService
	{
		public const int MaxMistakesCount = 3;

		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		private readonly WindowsManager _windowsManager;
		private MistakesLimitPopover _popover;
		private readonly ILevelsCompletedDataProvider _dataProvider;
		private readonly MistakesLifeDepositService _mistakesLifeDepositService;
		private readonly AlertPopupsBehaviorService _alertPopupsBehaviorService;
		private readonly ProgressDataService _progressDataService;
		private readonly ThemesDataService _themesDataService;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;
		private readonly IAdsController _adsController;

		private bool _isReviveInProgress;

		public bool IsActivated { get; private set; }

		public event Action OnMistakesLimitReached;
		public event Action<int> OnMistakesChanged;

		public CurrentLevelMistakesService(CurrentLevelProgressDataService currentLevelProgressDataService,
										   WindowsManager windowsManager,
										   ILevelsCompletedDataProvider dataProvider,
										   MistakesLifeDepositService mistakesLifeDepositService,
										   AlertPopupsBehaviorService alertPopupsBehaviorService,
										   ProgressDataService progressDataService,
										   ThemesDataService themesDataService,
										   WindowsAnalyticsService windowsAnalyticsService,
										   IAdsController adsController)
		{
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_windowsManager = windowsManager;
			_dataProvider = dataProvider;
			_mistakesLifeDepositService = mistakesLifeDepositService;
			_alertPopupsBehaviorService = alertPopupsBehaviorService;
			_progressDataService = progressDataService;
			_themesDataService = themesDataService;
			_windowsAnalyticsService = windowsAnalyticsService;
			_adsController = adsController;
		}

		public int CurrentMistakesCount => _currentLevelProgressDataService.GetMistakesCount();

		public void UpdateActiveState()
		{
			var livesStartLevel = RemoteConfigManager.GetInt(CoreModuleRemoteKey.lives_start_level);
			IsActivated = _dataProvider.LevelsCompleted >= livesStartLevel;
		}

		public void IncreaseMistakes()
		{
			if (!IsActivated) return;
			var mistakes = _currentLevelProgressDataService.IncreaseMistakes();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			OnMistakesChanged?.Invoke(mistakes);
			HandleMistakesChanged(mistakes);
		}

		private void DecreaseMistakes()
		{
			var mistakes = _currentLevelProgressDataService.DecreaseMistakes();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			OnMistakesChanged?.Invoke(mistakes);
			HandleMistakesChanged(mistakes);
		}

		public void ResetMistakes()
		{
			if (!IsActivated) return;
			_currentLevelProgressDataService.ResetMistakes();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			OnMistakesChanged?.Invoke(CurrentMistakesCount);
			HandleMistakesChanged(CurrentMistakesCount);
		}

		private void HandleMistakesChanged(int mistakesCount)
		{
			if (!IsActivated)
			{
				return;
			}

			if (mistakesCount < MaxMistakesCount)
			{
				_mistakesLifeDepositService.ClearDepositIfMistakesResolved();
			}

			if (mistakesCount == 0) return;

			TryNotifyIfLimitReached();
		}

		private void TryNotifyIfLimitReached()
		{
			if (CurrentMistakesCount < MaxMistakesCount)
				return;

			_mistakesLifeDepositService.PutLifeOnDepositIfNeeded();
			OnMistakesLimitReached?.Invoke();
		}

		public void SetMistakesForWidget(MistakeWidget mistakeWidget)
		{
			if (!IsActivated) return;
			mistakeWidget.SetMistakesCount(CurrentMistakesCount);
		}

		public void OpenMistakeLimitPopover(UnityAction backToMenu, Func<bool> restart,
											ForwardedWidgetsProxy widgetsForForward)
		{
			if (!IsActivated) return;
			_popover = _windowsManager.GetWindow<MistakesLimitPopover>();

			_popover.SetWidgetsForForward(widgetsForForward);
			_popover.Initialize(MainAction, RestartAction, Revive, HandlePopoverClosed);
			_windowsManager.Open(_popover);
			SendShowEvent();

			return;

			void MainAction()
			{
				SendActionEvent("main");
				backToMenu?.Invoke();
				ClosePopover();
			}

			void RestartAction()
			{
				SendActionEvent("restart");

				if (restart == null || restart())
				{
					ClosePopover();
				}
			}

			void Revive()
			{
				if (_isReviveInProgress) return;
				_isReviveInProgress = true;
				SendActionEvent("ad");

				_adsController.ShowRewardedOrInter(GameConstants.AdsPlacement.MistakeRestore, result =>
				{
					_isReviveInProgress = false;

					switch (result)
					{
						case RewardResult.NoInternet:
						{
							_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.Hint);

							return;
						}
						case RewardResult.NotReady:
						case RewardResult.NoRewardNoInter:
						{
							_alertPopupsBehaviorService.ShowNoVideoAvailableWindow(NoInternetPlace.Hint);

							return;
						}
						case not RewardResult.Finished:
							return;
					}

					DecreaseMistakes();
					ClosePopover();
				});
			}
		}

		private void SendShowEvent()
		{
			var additionalAnalyticsParams = GetAdditionalAnalyticsParams();
			_windowsAnalyticsService.SendOutOfMistakesPopupShow(additionalAnalyticsParams);
		}

		private void SendActionEvent(string action)
		{
			var additionalAnalyticsParams = GetAdditionalAnalyticsParams();
			additionalAnalyticsParams.Add("action", action);
			_windowsAnalyticsService.SendOutOfMistakesPopupAction(additionalAnalyticsParams);
		}

		private Dictionary<string, object> GetAdditionalAnalyticsParams()
		{
			var progressData = _progressDataService.ProgressData;
			var levelIndex = progressData?.CurrentThemeLevelIndex ?? 0;
			var theme = _themesDataService.GetCurrentLoadedTheme();

			var level = theme?.Levels != null && levelIndex >= 0 && levelIndex < theme.Levels.Count
							? theme.Levels[levelIndex]
							: null;

			var additionalParams = new Dictionary<string, object>
			{
				["themeName"] = theme?.Name,
				["theme_id"] = theme?.Key.ToString(),
				["level_id"] = level?.Key.ToString(),
				["level"] = levelIndex + 1,
				["level_total_mode"] = progressData?.TotalCompletedThemesLevels ?? 0,
				["mode"] = AdditionalParamsProvider.AdsAnalyticsParamsGetter?.AnalyticsMode ?? "no_mode"
			};

			return additionalParams;
		}

		public void RemoveListeners()
		{
			OnMistakesLimitReached = null;
			OnMistakesChanged = null;
		}

		private void HandlePopoverClosed()
		{
			_popover = null;
		}

		private void ClosePopover()
		{
			_windowsManager.Close(_popover);
			_popover = null;
		}
	}
}
