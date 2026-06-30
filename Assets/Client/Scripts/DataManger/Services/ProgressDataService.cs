using System.Collections.Generic;
using System.IO;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Client.Protobuf;
using Client.Scripts.Analytics;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Localizations;
using Severex.Core.Session;
using Severex.Core.Tools.Extensions;
using Severex.Crashlytics;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class ProgressDataService : IGlobalReInitable
	{
		private readonly DailyChallengeProgressDataService _dailyChallengeProgressDataService;
		private readonly ProgressDataProvider _progressDataProvider;
		private ProgressData _progressData;
		private SystemLanguageSeverex _currentLanguage;
		public ProgressData ProgressData => _progressData;

		public ProgressDataService(ProgressDataProvider progressDataProvider,
								   DailyChallengeProgressDataService dailyChallengeProgressDataService)
		{
			_progressDataProvider = progressDataProvider;
			_dailyChallengeProgressDataService = dailyChallengeProgressDataService;
		}

		public async UniTask LoadDataAsync(SystemLanguageSeverex language)
		{
			GlobalReinitService.AddReinitableEntity(this);
			_currentLanguage = language;

			_progressData = await _progressDataProvider.LoadProgressAsync(_currentLanguage) ??
							new ProgressData() { LoopIndex = -1 };
			var currentLanguageNegativeIndex = await EmergencyResetCurrentLanguageIndexForLoadingIfRequired(); // CRST-4211
			EmergencyResetIndexesForOtherLanguagesIfRequired(currentLanguageNegativeIndex).Forget(); // CRST-4211
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			await LoadDataAsync(language);
		}

		public async UniTask SaveProgressDataAsync() =>
			await _progressDataProvider.SaveProgressAsync(_progressData, _currentLanguage);

		public void CompleteTheme()
		{
			_progressData.CurrentThemeIndex++;
			_progressData.CurrentThemeLevelIndex = 0;
		}

		public void EmergencyUpdateThemeIndex()
		{
			CompleteTheme();
		}

		public void CompleteLevel()
		{
			_progressData.CurrentThemeLevelIndex++;
		}

		// CRST-4211
		private async UniTask<int?> EmergencyResetCurrentLanguageIndexForLoadingIfRequired()
		{
			if (_progressData is not { ThemeIndexForLoading: < 0 }) return null;

			var negativeIndex = _progressData.ThemeIndexForLoading;
			_progressData.ThemeIndexForLoading = 0;
			await SaveProgressDataAsync();

			return negativeIndex;
		}

		// CRST-4211
		private async UniTask EmergencyResetIndexesForOtherLanguagesIfRequired(int? currentLanguageNegativeIndex)
		{
			if (PlayerPrefsExtensions.GetBool(GameConstants.Migration.NegativeThemeIndexHealingCompletedKey)) return;

			var themeIndexByLanguage = new List<string>(AppLocalization.SUPPORT_LANGUAGES.Count);
			var healedIndexesByLanguage = new List<string>();
			var currentLanguageKey = AppLocalization.GetLanguageString(_currentLanguage);
			themeIndexByLanguage.Add($"{currentLanguageKey}:{currentLanguageNegativeIndex ?? _progressData.ThemeIndexForLoading}");

			if (currentLanguageNegativeIndex.HasValue)
				healedIndexesByLanguage.Add($"{_currentLanguage}:{currentLanguageNegativeIndex.Value}");

			try
			{
				foreach (var language in AppLocalization.SUPPORT_LANGUAGES)
				{
					if (language == _currentLanguage) continue;

					var progress = await TryLoadProgressForHealingAsync(language);
					if (progress == null) continue;

					var themeIndexForLoading = progress.ThemeIndexForLoading;
					themeIndexByLanguage.Add($"{AppLocalization.GetLanguageString(language)}:{themeIndexForLoading}");

					if (themeIndexForLoading >= 0) continue;

					healedIndexesByLanguage.Add($"{language}:{themeIndexForLoading}");
					progress.ThemeIndexForLoading = 0;
					await _progressDataProvider.SaveProgressAsync(progress, language);
				}

				PlayerPrefsExtensions.SetBool(GameConstants.Migration.NegativeThemeIndexHealingCompletedKey, true);

				if (healedIndexesByLanguage.Count == 0) return;

				SendEmergencyResetIndexAnalyticsAsync(
					themeIndexByLanguage.Count == 0 ? "none" : string.Join(" | ", themeIndexByLanguage),
					string.Join(" | ", healedIndexesByLanguage),
					CrashlyticsManager.GetDefaultUserId(),
					currentLanguageNegativeIndex,
					otherLanguagesHealingFailed: false).Forget();
			}
			catch
			{
				if (!currentLanguageNegativeIndex.HasValue) return;

				SendEmergencyResetIndexAnalyticsAsync(
					$"{currentLanguageKey}:{currentLanguageNegativeIndex.Value}",
					$"{_currentLanguage}:{currentLanguageNegativeIndex.Value}",
					CrashlyticsManager.GetDefaultUserId() ?? string.Empty,
					currentLanguageNegativeIndex,
					otherLanguagesHealingFailed: true).Forget();
			}
		}

		private async UniTask<ProgressData> TryLoadProgressForHealingAsync(SystemLanguageSeverex language)
		{
			if (language == _currentLanguage) return _progressData;

			var path = _progressDataProvider.GetProgressSavePath(language);

			if (!File.Exists(path)) return null;

			return await _progressDataProvider.LoadProgressAsync(language);
		}

		private UniTask SendEmergencyResetIndexAnalyticsAsync(string themeIndexByLanguage,
			string healedIndexesByLanguage, string userId, int? currentLanguageNegativeIndex,
			bool otherLanguagesHealingFailed)
		{
			var parameters = new Dictionary<string, object>()
			{
				{ "session_id", SessionManager.SessionID },
				{ "user_id", userId },
				{ "negative_index_before_reset", currentLanguageNegativeIndex?.ToString() ?? string.Empty },
				{ "current_theme_index", _progressData?.CurrentThemeIndex },
				{ "current_theme_level_index", _progressData?.CurrentThemeLevelIndex },
				{ "loop_index", _progressData?.LoopIndex },
				{ "language_level", AppLocalization.CurrentLanguage.ToString() },
				{ "total_completed_themes_levels", _progressData?.TotalCompletedThemesLevels },
				{ "total_completed_themes_words", _progressData?.TotalCompletedThemesWords },
				{ "theme_index_for_loading_by_language", themeIndexByLanguage },
				{ "healed_indexes_by_language", healedIndexesByLanguage },
				{ "other_languages_healing_failed", otherLanguagesHealingFailed },
			};

			AnalyticsManager.LogEvent(AnalyticsConstants.LOADING_INDEX_RESTORED, parameters,
				AnalyticPlatforms.Firebase);

			return UniTask.CompletedTask;
		}

#if RT_DEV && CHEATS
		public void CheatSetThemeIndex(int index)
		{
			_dailyChallengeProgressDataService.ClearProgress();
			// _progressData.CurrentThemeIndex = index;
			_progressData.CurrentThemeLevelIndex = 0;
			SaveProgressDataAsync().Forget();
		}

		public void CheatSetThemeLevelIndex(int index)
		{
			_progressData.CurrentThemeLevelIndex = index;
			SaveProgressDataAsync().Forget();
		}

		public async UniTask CheatSetThemeIndexForLoadingAndSave(int index)
		{
			_progressData.ThemeIndexForLoading = index;
			await SaveProgressDataAsync();
		}
#endif
	}
}
