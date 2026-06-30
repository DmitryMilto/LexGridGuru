using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Client.DataManger.AppDataProvider;
using Client.Managers;
using Client.Protobuf;
using Client.Scripts.Analytics;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data.Statistics;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;
using JetBrains.Annotations;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class ThemesDataService : IDataStatistics, IAdsAnalyticsParamsGetter, IGlobalReInitable,
									 INewDayInRealTimeObserver,
									 IDisposable
	{
		private readonly DailyChallengeProgressDataService _dailyChallengeProgressDataService;
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		public const int COUNT_OF_DOWNLOADED_THEMES = 4;
		private readonly ProgressDataService _progressesDataService;
		private readonly LevelsDataProvider _levelsDataProvider;
		private readonly UserDataService _userDataService;
		private readonly ThemeImagesDataService _themeImagesDataService;

		private readonly ThemesQueueLoader _themesQueueLoader;
		private readonly ThemesLastUpdateMergeHelper _lastUpdateMergeHelper;
		private readonly GameplayProgressionAnalytics _gameplayProgressionAnalytics;
		private readonly CpaConditionMetAnalyticsService _cpaConditionMetAnalyticsService;
		private readonly SubscriptionService _subscriptionService;
		private ActualThemesList _cachedThemes; // it's queue by logic

		private Queue<ThemeData> _completedThemes;
		private CancellationTokenSource _firstThemeAwaiterCts = new();
		private bool _loopIndexBoundsIssueReported;
		private bool _themeIndexForLoadingBoundsIssueReported;

		// private Dictionary<long, string> _serverRequestPaths = new();
		public event Action OnAllThemesLoaded;
		public event Action OnCompletedTheme;
		public event Action OnCompletedLevel;
		public event Action OnFirstThemeLoaded;
		public event Action OnLoadDataCompleted;
		public event Action<ThemeData, SystemLanguageSeverex, int> OnLoadedThemeData;

		public event Action<string> OnSolutionWasChangedInProcess;
		public event Action<RepeatedField<ThemeLevelWord>> OnQuestionWasChangedInProcess;

		public string AnalyticsMode => "no_mode";
		public int AnalyticsLevelTotalMode => QuantityCompletedLevels;
		public int AnalyticsLevel => CurrentThemeLevelIndex + 1;

		public ActualThemesList CachedThemes => _cachedThemes;
		public Queue<ThemeData> CompletedThemes => _completedThemes;

		private SystemLanguageSeverex CurrentLanguage => _userDataService.LevelsLanguage;

		// public int CurrentThemeIndex => _progressesDataService.ProgressData.CurrentThemeIndex;
		public int ThemeIndexForLoading => _progressesDataService.ProgressData.ThemeIndexForLoading;
		public int CurrentThemeLevelIndex => _progressesDataService.ProgressData.CurrentThemeLevelIndex;

		public string Key => StatisticsDataService.STATISTIC_TYPE_BASIC;
		public bool IsEnable => true;
		public int QuantityCompletedLevels => _progressesDataService.ProgressData.TotalCompletedThemesLevels;
		public int QuantityCompletedQuests => _progressesDataService.ProgressData.TotalCompletedThemesWords;
		public bool AllThemesQueueLoaded => _cachedThemes is { Count: COUNT_OF_DOWNLOADED_THEMES };
		private string _groupKey;
		public bool IsThemeLoaded => _cachedThemes is { IsEmpty: false };
#if RT_DEV && CHEATS
		public ThemesQueueLoader CheatThemesQueueLoader => _themesQueueLoader;
		public string CheatCurrentGroup => RemoteConfigHelper.GetThemesGroupKey(CurrentLanguage);
#endif

		public ThemesDataService(LevelsDataProvider levelsDataProvider,
								 ProgressDataService progressesDataService,
								 DailyChallengeProgressDataService dailyChallengeProgressDataService,
								 CurrentLevelProgressDataService currentLevelProgressDataService,
								 UserDataService userDataService, ThemeImagesDataService themeImagesDataService,
								 GameplayProgressionAnalytics gameplayProgressionAnalytics,
								 CpaConditionMetAnalyticsService cpaConditionMetAnalyticsService,
								 SubscriptionService subscriptionService)
		{
			_levelsDataProvider = levelsDataProvider;
			_progressesDataService = progressesDataService;
			_dailyChallengeProgressDataService = dailyChallengeProgressDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_userDataService = userDataService;
			_themeImagesDataService = themeImagesDataService;
			_gameplayProgressionAnalytics = gameplayProgressionAnalytics;
			_cpaConditionMetAnalyticsService = cpaConditionMetAnalyticsService;
			_subscriptionService = subscriptionService;

			_themesQueueLoader =
				new ThemesQueueLoader(_levelsDataProvider, _themeImagesDataService, _progressesDataService);

			_lastUpdateMergeHelper = new ThemesLastUpdateMergeHelper(_levelsDataProvider);
			_themesQueueLoader.OnThemeLoaded += HandleLoadedTheme;
			_lastUpdateMergeHelper.OnUpdateItem += CheckIntProcessLevelChanges;
			_lastUpdateMergeHelper.OnQuestionWasChangedInCurrentLevel += QuestionWasChangedInCurrentLevelCallback;
			_lastUpdateMergeHelper.OnSolutionWasChangedInCurrentLevel += SolutionWasChangedInCurrentLevelCallback;
		}

		private void QuestionWasChangedInCurrentLevelCallback(ThemeData newData)
		{
			UpdateItemsInQueue(newData);
			OnQuestionWasChangedInProcess?.Invoke(newData.Levels[CurrentThemeLevelIndex].Words);
		}

		private void SolutionWasChangedInCurrentLevelCallback(ThemeData newData)
		{
			UpdateItemsInQueue(newData);
			_currentLevelProgressDataService.ResetCurrentLevelProgressData();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			OnSolutionWasChangedInProcess?.Invoke(newData.Levels[CurrentThemeLevelIndex].Solution);
		}

		public ThemeLevel GetCurrentThemeLevel() =>
			_cachedThemes.Peek().Levels[_progressesDataService.ProgressData.CurrentThemeLevelIndex];

		public ThemeData GetCurrentLoadedTheme() => _cachedThemes?.Peek();

		public void AddListeners()
		{
			RemoteConfigManager.OnFetchComplete += UpdateGroupKeyIfRequired;
		}

		private void UpdateGroupKeyIfRequired(bool success)
		{
			if (!success) return;
			DDebug.Log("[ThemesDataService] Fetch Complete UpdateGroupKeyIfRequired");

			var newGroupKey = RemoteConfigHelper.GetThemesGroupKey(CurrentLanguage);

			if (_groupKey == newGroupKey) return;
			_themeImagesDataService.ClearAndUnloadCache();
			_groupKey = newGroupKey;

			CancelLoading();

			if (_cachedThemes == null || _cachedThemes?.ThemesData == null || _cachedThemes?.Count == 0)
			{
				LoadThemes().Forget();

				return;
			}

			ClearCachedThemes();

			AddRemainingThemesToLoadingQueue();
		}

		private void ValidateCachedThemesAndClearIfRequired()
		{
			if (_cachedThemes?.ThemesData == null || _cachedThemes?.Count == 0) return;

			foreach (var cachedTheme in _cachedThemes.ThemesData)
			{
				if (cachedTheme.GroupKey == _groupKey) continue;

				ClearCachedThemes();

				break;
			}
			
			if (_cachedThemes?.ThemesData == null || _cachedThemes?.Count == 0) return;
			if (_progressesDataService.ProgressData.CurrentThemeLevelIndex >= _cachedThemes.Peek().Levels.Count)
				CompleteThemeIfValidationFault();
		}

		private void ClearCachedThemes()
		{
			var currentThemeLevelIndex = _progressesDataService.ProgressData.CurrentThemeLevelIndex;
			IEnumerable<long> keys;

			var firstThemeWasStarted = currentThemeLevelIndex == 0
									   && _currentLevelProgressDataService.CurrentLevelProgressData.HasProgress;

			var themeStarted = currentThemeLevelIndex > 0;

			if ((themeStarted || firstThemeWasStarted) && _cachedThemes is { Count: > 0 })
			{
				var currentTheme = _cachedThemes.Dequeue();
				keys = _cachedThemes.ThemesData.Select(t => t.Key).ToList();
				ClearCachedThemesAndCorrectIndexes();
				_cachedThemes.Enqueue(currentTheme);
			}
			else
			{
				keys = _cachedThemes.ThemesData.Select(t => t.Key).ToList();
				ClearCachedThemesAndCorrectIndexes();
			}

			_themeImagesDataService.ClearAndUnloadCache(keys);
		}

		private void ClearCachedThemesAndCorrectIndexes()
		{
			while (_cachedThemes.Count > 0)
			{
				var dequeuedTheme = _cachedThemes.Dequeue();

				if (dequeuedTheme.IsLooped && _progressesDataService.ProgressData.LoopIndex != -1)
				{
					DecrementLoopIndex();
				}
				else
				{
					DecrementIndexForLoading();
				}
			}
		}

		private void DecrementLoopIndex()
		{
			if (_progressesDataService.ProgressData.LoopIndex <= -1)
			{
				ReportIndexBoundsIssueIfRequired(
					ref _loopIndexBoundsIssueReported,
					$"Attempt to decrement LoopIndex below bounds. " +
					$"LI={_progressesDataService.ProgressData.LoopIndex}, " +
					$"TIFL={_progressesDataService.ProgressData.ThemeIndexForLoading}, " +
					$"CTC={_cachedThemes?.Count ?? 0}, Gr={_groupKey}");

				return;
			}

			_progressesDataService.ProgressData.LoopIndex--;
		}

		private void DecrementIndexForLoading()
		{
			if (_progressesDataService.ProgressData.ThemeIndexForLoading <= 0)
			{
				ReportIndexBoundsIssueIfRequired(
					ref _themeIndexForLoadingBoundsIssueReported,
					$"Attempt to decrement ThemeIndexForLoading below bounds. " +
					$"TIFL={_progressesDataService.ProgressData.ThemeIndexForLoading}, " +
					$"LI={_progressesDataService.ProgressData.LoopIndex}, " +
					$"CTC={_cachedThemes?.Count ?? 0}, Gr={_groupKey}");

				return;
			}

			_progressesDataService.ProgressData.ThemeIndexForLoading--;
		}

		private void ReportIndexBoundsIssueIfRequired(ref bool wasReported, string message)
		{
			if (wasReported) return;

			wasReported = true;
			Debug.LogException(new Exception(message));
		}

#if RT_DEV || CHEATS
		public void CheatSendLoopIndexBoundsNonFatal()
		{
			var progressData = _progressesDataService.ProgressData;
			var oldLoopIndex = progressData.LoopIndex;

			_loopIndexBoundsIssueReported = false;
			progressData.LoopIndex = -1;

			try
			{
				DecrementLoopIndex();
			}
			finally
			{
				progressData.LoopIndex = oldLoopIndex;
			}
		}

		public void CheatSendThemeIndexForLoadingBoundsNonFatal()
		{
			var progressData = _progressesDataService.ProgressData;
			var oldThemeIndexForLoading = progressData.ThemeIndexForLoading;

			_themeIndexForLoadingBoundsIssueReported = false;
			progressData.ThemeIndexForLoading = 0;

			try
			{
				DecrementIndexForLoading();
			}
			finally
			{
				progressData.ThemeIndexForLoading = oldThemeIndexForLoading;
			}
		}
#endif

		public async UniTask LoadDataAsync()
		{
			GlobalReinitService.AddReinitableEntity(this);
			_groupKey = RemoteConfigHelper.GetThemesGroupKey(CurrentLanguage);
			_lastUpdateMergeHelper.UpdateParams(CurrentLanguage, _groupKey);
			_cachedThemes = await _levelsDataProvider.LoadCachedThemesAsync();

			ValidateCachedThemesAndClearIfRequired();
#if RT_DEV
			DDebug.Log($"[ThemesDataService] Load cached themes count: {_cachedThemes?.Count}, " +
					   $"GroupKey: {_cachedThemes?.ThemesData?.FirstOrDefault()?.GroupKey}");
#endif
			_themeImagesDataService.LoadCachedOrServerImagesForThemesAsync(_cachedThemes?.ThemesData).Forget();

			LoadCompletedThemes(); // just for show names on daily challenge screen

			await LoadThemes();
		}

		public void LoadCompletedThemes()
		{
			var dailyChallengeProgress = _dailyChallengeProgressDataService.DailyChallengeProgress;

			if (dailyChallengeProgress == null)
			{
				_completedThemes = null;

				return;
			}

			if (dailyChallengeProgress.LastThemeCompletedDay?.ToDateTime() == DateTime.Today.Date &&
				_completedThemes != null && _completedThemes.Count != 0) return;

			_completedThemes = LoadCompletedIfRequired(dailyChallengeProgress);
		}

		private async UniTask LoadThemes()
		{
			_cachedThemes ??= new ActualThemesList();
			_completedThemes ??= new Queue<ThemeData>();

			switch (_cachedThemes.ThemesData.Count)
			{
				case COUNT_OF_DOWNLOADED_THEMES:
					return;
				case 0 when _completedThemes?.Count == 0:
					await HandleFirstThemeLoaded();

					break;
				default:
					AddRemainingThemesToLoadingQueue();

					break;
			}
		}

		private async UniTask<bool> HandleFirstThemeLoaded()
		{
			DDebug.Log("[ThemesDataService] Themes coun is 0, start loading first theme");
			var firstThemeLoaded = false;
			_firstThemeAwaiterCts = new CancellationTokenSource();

			OnFirstThemeLoaded += FirstThemeLoadedCallback;
			AddRemainingThemesToLoadingQueue();
			await UniTask.WaitUntil(IsFirstThemeLoaded, cancellationToken: _firstThemeAwaiterCts.Token);

			OnFirstThemeLoaded -= FirstThemeLoadedCallback;
			_firstThemeAwaiterCts = null;

			DDebug.Log("[ThemesDataService] First Theme Loaded");
			OnLoadDataCompleted?.Invoke();

			return true;

			void FirstThemeLoadedCallback() => firstThemeLoaded = true;
			bool IsFirstThemeLoaded() => firstThemeLoaded;
		}

		public async UniTask CheckLastUpdateOfCurrentThemeAsync()
		{
			if (_cachedThemes?.ThemesData == null || _cachedThemes.Count == 0)
				return;

			var theme = _cachedThemes.Peek();
			var haveNewThemeData = await _lastUpdateMergeHelper.CheckThemeLastUpdate(theme);
			if (haveNewThemeData) SaveCachedThemesAsync().Forget();
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			CancelLoading();
			_cachedThemes = null;
			_completedThemes = null;
			await LoadDataAsync();
		}

		private void CheckIntProcessLevelChanges(ThemeData newData)
		{
			var currentTheme = _cachedThemes.Peek();

			if (newData.Key == currentTheme.Key)
				_lastUpdateMergeHelper.CheckInProcessThemeLevelChanges(currentTheme, newData, CurrentThemeLevelIndex);
		}

		private void UpdateItemsInQueue(ThemeData newData)
		{
			var count = _cachedThemes.Count;

			for (var i = 0; i < count; i++)
			{
				var current = _cachedThemes.Dequeue();

				_cachedThemes.Enqueue(current.Key == newData.Key ? newData : current);
			}
		}

		private async UniTask SaveCachedThemesAsync() => await _levelsDataProvider.SaveCachedThemesAsync(_cachedThemes);

		private void AddRemainingThemesToLoadingQueue()
		{
			if (_cachedThemes == null) return;

			DDebug.Log($"[ThemesDataService][Req] AddRemainingThemesToLoadingQueue " +
					   $"\n1. ThemeIndexForLoading: {_progressesDataService.ProgressData.ThemeIndexForLoading}" +
					   $"\n2. GroupKey: {_groupKey}" +
					   $"\n3. LoopIndex: {_progressesDataService.ProgressData.LoopIndex}");

			var themeRequest = new ThemeRequestData()
			{
				Index = _progressesDataService.ProgressData.ThemeIndexForLoading,
				GroupKey = _groupKey,
				LoopIndex = _progressesDataService.ProgressData.LoopIndex
			};

			_themesQueueLoader.AddThemeToQueue(themeRequest);
		}

		private void HandleLoadedTheme(ThemeData themeData)
		{
			if (themeData != null)
			{
				themeData.ExpectedIndex = _progressesDataService.ProgressData.ThemeIndexForLoading;
				themeData.LoopedIndex = _progressesDataService.ProgressData.LoopIndex;

				_cachedThemes.Enqueue(themeData);

				OnLoadedThemeData?.Invoke(themeData, CurrentLanguage,
					_progressesDataService.ProgressData.ThemeIndexForLoading);

				if (themeData.IsLooped)
					_progressesDataService.ProgressData.LoopIndex = themeData.Prior;
				else
					_progressesDataService.ProgressData.ThemeIndexForLoading++;

				_progressesDataService.SaveProgressDataAsync().Forget();
				DDebug.Log($"[ThemesDataService] ThemeLoaded {themeData.Key}");
			}

			if (_cachedThemes.Count == 1) OnFirstThemeLoaded?.Invoke();

			if (AllThemesQueueLoaded)
			{
				OnAllThemesLoaded?.Invoke();
			}
			else
			{
				AddRemainingThemesToLoadingQueue();
			}

			SaveCachedThemesAsync().Forget();
		}

		public void CompleteLevelInTheme(int countOfWordsInLevel = 0)
		{
			var currentTheme = _cachedThemes.Peek();

			_userDataService.CompletedLevelsCountAdd(1);
			CompletedLevelWithWords(countOfWordsInLevel);
			_cpaConditionMetAnalyticsService.LevelCompleted();

			if (currentTheme.Levels.Count - 1 ==
				_progressesDataService.ProgressData.CurrentThemeLevelIndex)
			{
				CompleteTheme(currentTheme);

				return;
			}

			_progressesDataService.CompleteLevel();
			_currentLevelProgressDataService.ResetCurrentLevelProgressData();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			_progressesDataService.SaveProgressDataAsync().Forget();
			OnCompletedLevel?.Invoke();
		}

		private void CompleteTheme(ThemeData currentTheme)
		{
			_dailyChallengeProgressDataService.CompleteTheme(currentTheme, _subscriptionService.IsActiveSubscription);
			_progressesDataService.CompleteTheme();
			AddCompletedTheme(currentTheme);

			if (_cachedThemes.Count != 0)
			{
				var themeCount = _cachedThemes.Dequeue().Prior;

				if (_cachedThemes.Count != 0 && _cachedThemes.Peek().IsLooped)
					_gameplayProgressionAnalytics.SendMainContentCompleted(QuantityCompletedLevels, themeCount);

				AddRemainingThemesToLoadingQueue();
			}

			_currentLevelProgressDataService.ResetCurrentLevelProgressData();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			_dailyChallengeProgressDataService.SaveDailyChallengeDataAsync().Forget();
			_progressesDataService.SaveProgressDataAsync().Forget();
			SaveCachedThemesAsync().Forget();
			OnCompletedTheme?.Invoke();
		}

		private void CompleteThemeIfValidationFault()
		{
			DDebug.Log("[ThemesDataService] CompleteThemeIfValidationFault called, complete current theme by force");
			_progressesDataService.EmergencyUpdateThemeIndex();

			if (_cachedThemes.Count != 0)
			{
				var themeCount = _cachedThemes.Dequeue().Prior;

				if (_cachedThemes.Count != 0 && _cachedThemes.Peek().IsLooped)
					_gameplayProgressionAnalytics.SendMainContentCompleted(QuantityCompletedLevels, themeCount);
			}

			_currentLevelProgressDataService.ResetCurrentLevelProgressData();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			_progressesDataService.SaveProgressDataAsync().Forget();
		}

		private void CompletedLevelWithWords(int countWords)
		{
			_progressesDataService.ProgressData.TotalCompletedThemesWords += countWords;
			_progressesDataService.ProgressData.TotalCompletedThemesLevels += 1;
		}

		// just for show icons and names on daily challange screen
		private Queue<ThemeData> LoadCompletedIfRequired(DailyChallengeProgressData dailyChallengeProgress)
		{
			if (dailyChallengeProgress.LastThemeCompletedDay?.ToDateTime() != DateTime.Today.Date
				|| dailyChallengeProgress.CompletedThemes.Count == 0) return null;

			var dailyChallengeCompleteTheme = dailyChallengeProgress.CompletedThemes;
			var countOfCompletedThemes = dailyChallengeCompleteTheme.Count;
			var completedThemes = new Queue<ThemeData>(countOfCompletedThemes);

			var startIndex = countOfCompletedThemes >= 3 ? dailyChallengeCompleteTheme.Count - 3 : 0;

			for (var i = startIndex; i < dailyChallengeCompleteTheme.Count; i++)
			{
				var themeData = new ThemeData()
				{
					Key = dailyChallengeCompleteTheme[i].Key,
					Name = dailyChallengeCompleteTheme[i].Name,
					GroupKey = dailyChallengeCompleteTheme[i].GroupKey
				};

				_themeImagesDataService
					.LoadImageAsync(dailyChallengeCompleteTheme[i].Key, dailyChallengeCompleteTheme[i].GroupKey)
					.Forget();

				completedThemes.Enqueue(themeData);
			}

			return completedThemes;
		}

		private void AddCompletedTheme(ThemeData currentTheme)
		{
			_completedThemes ??= new Queue<ThemeData>(3);
			_completedThemes.Enqueue(currentTheme);

			if (_completedThemes.Count <= 3) return;

			var dequeuedTheme = _completedThemes.Dequeue();

			TexturesManager.UnloadTexture(ThemesIconNamesHelper.GetBigIconName(dequeuedTheme.Key), true);
		}

		private void CancelLoading()
		{
			DDebug.Log($"[ThemesDataService] Cancel loading");
			_firstThemeAwaiterCts?.Cancel();
			_firstThemeAwaiterCts = null;
			_lastUpdateMergeHelper.CancelLoading();
			_themesQueueLoader.CancelLoading();
		}

		public void Dispose()
		{
			if (_lastUpdateMergeHelper != null)
			{
				_lastUpdateMergeHelper.OnUpdateItem -= CheckIntProcessLevelChanges;
				_lastUpdateMergeHelper.OnQuestionWasChangedInCurrentLevel -= QuestionWasChangedInCurrentLevelCallback;
				_lastUpdateMergeHelper.OnSolutionWasChangedInCurrentLevel -= SolutionWasChangedInCurrentLevelCallback;
			}

			if (_themesQueueLoader != null)
			{
				_themesQueueLoader.OnThemeLoaded -= HandleLoadedTheme;
			}

			RemoteConfigManager.OnFetchComplete -= UpdateGroupKeyIfRequired;
			OnAllThemesLoaded = null;
			OnCompletedTheme = null;
			OnFirstThemeLoaded = null;
			OnLoadDataCompleted = null;
		}

		public (string themeName, long themeID, long levelID, int level) GetParamsForAnalytics()
		{
			var currentLevelIndex = _progressesDataService.ProgressData.CurrentThemeLevelIndex;
			var currentTheme = _cachedThemes?.Count != 0 ? GetCurrentLoadedTheme() : null;
			var currentLevel = currentTheme?.Levels[currentLevelIndex];

			var name = currentTheme?.Name;
			var themeId = currentTheme?.Key ?? 0;
			var levelKey = currentLevel?.Key ?? 0;

			return (name, themeId, levelKey, currentLevelIndex + 1);
		}

		public void HandleNewDayInRealTime()
		{
			LoadCompletedThemes();
		}

#if RT_DEV && CHEATS
		public void CheatFetchAsync()
		{
			_themeImagesDataService.CheatUpdateGroupKeyIfRequired(true);
			UpdateGroupKeyIfRequired(true);
		}

#endif
	}
}
