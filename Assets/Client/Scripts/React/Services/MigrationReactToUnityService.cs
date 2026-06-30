using System.Collections.Generic;
using System.IO;
using Client.Localizations;
using Client.Scripts.React.Data;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Providers.Migrations;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using UnityEngine;

namespace Client.Scripts.React.Services
{
	[UsedImplicitly]
	public class MigrationReactToUnityService
	{
		private const string THEME_PROGRESS_PATH_TEMPLATE = "progress_{0}.bin";
		private const string CURRENT_LEVEL_PROGRESS_PATH_TEMPLATE = "current_level_progress_{0}.bin";
		private const string DAILY_CHALLENGE_PROGRESS_PATH_TEMPLATE = "daily_challenge_{0}.bin";

		private string SavesPath =>
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER);

		private readonly IAsyncLocalStorage _localStorage;

		private readonly ReactAnalyticsService _reactAnalyticsService;

		private readonly MigrationUserDataProvider _migrationUserDataProvider;
		private readonly MigrationThemeProvider _migrationTheme;
		private readonly MigrationLeaderboardProvider _migrationLeaderboard;
		private readonly MigrationRemoteConfigProvider _migrationRemoteConfigProvider;
		private readonly MigrationAnalyticsProvider _migrationAnalyticsProvider;
		private readonly MigrationSubscriptionProvider _migrationSubscriptionProvider;
		private readonly MigrationLivesProvider _migrationLivesProvider;

		private Dictionary<SystemLanguageSeverex, ProgressData> ProgressData { get; set; } =
			new Dictionary<SystemLanguageSeverex, ProgressData>();

		private Dictionary<SystemLanguageSeverex, ThemeLevelProgressData> CurrentLevelProgressData { get; set; } =
			new Dictionary<SystemLanguageSeverex, ThemeLevelProgressData>();

		private Dictionary<SystemLanguageSeverex, DailyChallengeProgressData> DailyChallengeData { get; set; } =
			new Dictionary<SystemLanguageSeverex, DailyChallengeProgressData>();

		public MigrationReactToUnityService(IAsyncLocalStorage localStorage,
											MigrationUserDataProvider migrationUserDataProvider,
											MigrationThemeProvider migrationTheme,
											MigrationLeaderboardProvider migrationLeaderboard,
											MigrationRemoteConfigProvider migrationRemoteConfigProvider,
											MigrationAnalyticsProvider migrationAnalyticsProvider,
											MigrationSubscriptionProvider migrationSubscriptionProvider,
											ReactAnalyticsService reactAnalyticsService,
											MigrationLivesProvider migrationLivesProvider)
		{
			_localStorage = localStorage;
			_migrationUserDataProvider = migrationUserDataProvider;
			_migrationTheme = migrationTheme;
			_migrationLeaderboard = migrationLeaderboard;
			_migrationRemoteConfigProvider = migrationRemoteConfigProvider;
			_migrationAnalyticsProvider = migrationAnalyticsProvider;
			_migrationSubscriptionProvider = migrationSubscriptionProvider;
			_reactAnalyticsService = reactAnalyticsService;
			_migrationLivesProvider = migrationLivesProvider;
		}

		public async UniTask MigrateData()
		{
			if (PlayerPrefsExtensions.GetBool(GameConstants.Migration.MigrationPrefsKey)) return;

			var neededMigration = await _migrationUserDataProvider.IsNeededMigration();

			if (!neededMigration)
			{
				DDebug.Log($"[MigrationReactToUnityState] End migration. React user data not found.");
				PlayerPrefsExtensions.SetBool(GameConstants.Migration.MigrationPrefsKey, true);

				return;
			}

			_reactAnalyticsService.StartMigrationProgress();

			DDebug.Log($"[MigrationReactToUnityState] Start migration react data to unity");
			await _migrationUserDataProvider.SyncUserData();

			if (!_migrationUserDataProvider.CurrentLanguage.HasValue)
			{
				DDebug.Log($"[MigrationReactToUnityState] Current language is null, using default");
				_reactAnalyticsService.FinishMigrationProgress();

				return;
			}

			await SyncTutorialData();
			await _migrationLivesProvider.SyncLives(_migrationUserDataProvider.UserData);
			await _migrationAnalyticsProvider.SyncAnalytics();
			await _migrationRemoteConfigProvider.SyncRemoteConfig();
			await _migrationSubscriptionProvider.SyncParamsForSubscription();

			var languagesBackup = await _localStorage.GetAllLanguagesBackupAsync();

			foreach (var languageCode in languagesBackup)
			{
				if (!AppLocalization.TryGetSupportedLanguage(languageCode, out var language))
				{
					DDebug.Log($"[MigrationReactToUnityState] Language {languageCode} not found.");

					continue;
				}

				// Themes progress
				var typeFolder = _migrationUserDataProvider.CurrentLanguage.Value == language
									 ? TypeReactFolder.Persist
									 : TypeReactFolder.Backup;

				var (progressData, currentCompletedThemes, dailyChallengeProgress, currentLevelProgress) =
					await _migrationTheme.GetProgressData(typeFolder, language);

				if (progressData == null) continue;

				// Leaderboard
				await _migrationLeaderboard.GetLeaderboardDataAsync(typeFolder, language, currentCompletedThemes);

				if (typeFolder == TypeReactFolder.Persist)
				{
					_migrationUserDataProvider.UserData.UserName = _migrationLeaderboard.UserName;
				}

				// finally set progress data
				ProgressData[language] = progressData;

				if (currentLevelProgress != null)
					CurrentLevelProgressData[language] = currentLevelProgress;

				if (dailyChallengeProgress != null)
					DailyChallengeData[language] = dailyChallengeProgress;

				DDebug.Log($"[MigrationReactToUnityState] Save cached themes for language {language}");
				DDebug.Log($"[MigrationReactToUnityState] {progressData.ToString()}");
			}

			SyncTotalLevels();

			await UniTask.WhenAll(SaveProgressData(),
				SaveCurrentLevelProgressData(),
				SaveDailyChallengeData(),
				_migrationLeaderboard.SaveLeaderboardData(),
				_migrationUserDataProvider.SaveUserData());

			_reactAnalyticsService.FinishMigrationProgress();
			PlayerPrefsExtensions.SetBool(GameConstants.Migration.MigrationPrefsKey, true);
			DDebug.Log($"[MigrationReactToUnityState] End migration react data to unity");
		}

		private void SyncTotalLevels()
		{
			var progressLevels = 0;
			if (ProgressData == null || ProgressData.Count == 0) return;

			foreach (var progress in ProgressData.Values)
			{
				if (progress == null) continue;
				progressLevels += progress.TotalCompletedThemesLevels;
			}

			var tutorialLevels = _migrationUserDataProvider.UserData.IsTutorialCompleted ? 1 : 0;
			_migrationUserDataProvider.AddTotalLevel(progressLevels, tutorialLevels);
		}

		private async UniTask SyncTutorialData()
		{
			DDebug.Log($"[MigrationReactToUnityState] [Tutorial Sync] Start migration react tutorial data to unity");

			var hasFile = await _localStorage.ExistsAsync(
							  TypeReactFolder.Persist, ReactConstants.Persists.REACT_TUTORIAL);

			var tutorial = await _localStorage.LoadAsync<PersistTutorial>(TypeReactFolder.Persist,
						   ReactConstants.Persists.REACT_TUTORIAL);
			var level = await _localStorage.LoadAsync<PersistLevel>(TypeReactFolder.Persist,
							ReactConstants.Persists.REACT_LEVEL);

			if (!hasFile && tutorial == null)
			{
				DDebug.Log($"[MigrationReactToUnityState] [Tutorial Sync] Stop. React tutorial data not found");

				return;
			}

			if (hasFile && tutorial == null)
			{
				_migrationUserDataProvider.UserData.IsTutorialCompleted = true;
				DDebug.Log($"[MigrationReactToUnityState] [Tutorial Sync] End migration react tutorial data to unity");

				return;
			}

			_migrationUserDataProvider.UserData.IsTutorialCompleted = tutorial.IsTutorialComplete;
			_migrationUserDataProvider.UserData.IsGreenKeyboardLettersTutorialCompleted = tutorial.KeyboardTutorialShown;
			_migrationUserDataProvider.UserData.IsTellEnteringLetterIntroPhraseTutorialCompleted =
				int.TryParse(level?.KeyboardTutorialStep2, out var keyboardTutorialStep2State) &&
				keyboardTutorialStep2State == 2;
			_migrationUserDataProvider.UserData.IsUsedHintTutorialCompleted = tutorial.HintTutorialShown;
			_migrationUserDataProvider.UserData.IsExplanationMistakesTutorialCompleted =
				tutorial.MistakesTutorialShown;

			DDebug.Log("[MigrationReactToUnityState][MigrationTutorialProvider] MigrationTutorial finished");
		}

		private async UniTask SaveProgressData()
		{
			DDebug.Log($"[MigrationReactToUnityState] Save progress data to files");

			var themesProgressFolder = Path.Combine(SavesPath, GameConstants.FileName.PROGRESS_SAVE_FOLDER);

			DM.InitFolder(SavesPath);
			DM.InitFolder(themesProgressFolder);

			var progressSavePathTemplate = Path.Combine(themesProgressFolder, THEME_PROGRESS_PATH_TEMPLATE);

			foreach (var progressData in ProgressData)
			{
				DDebug.Log($"[MigrationReactToUnityState] Save progress data for language {progressData.Key}");
				var path = string.Format(progressSavePathTemplate, progressData.Key);

				await DM.Files.SaveProtobufAsync(progressData.Value, path);
			}

			DDebug.Log($"[MigrationReactToUnityState] Progress data saved to files");
		}

		private async UniTask SaveDailyChallengeData()
		{
			DDebug.Log($"[MigrationReactToUnityState] Save daily challenge data to files");

			var themesProgressFolder = Path.Combine(SavesPath, GameConstants.FileName.PROGRESS_SAVE_FOLDER);

			DM.InitFolder(SavesPath);
			DM.InitFolder(themesProgressFolder);

			var dailyChallengeSavePathTemplate =
				Path.Combine(themesProgressFolder, DAILY_CHALLENGE_PROGRESS_PATH_TEMPLATE);

			foreach (var dailyChallengeData in DailyChallengeData)
			{
				DDebug.Log(
					$"[MigrationReactToUnityState] Save daily challenge data for language {dailyChallengeData.Key}");

				var path = string.Format(dailyChallengeSavePathTemplate, dailyChallengeData.Key);

				await DM.Files.SaveProtobufAsync(dailyChallengeData.Value, path);
			}

			DDebug.Log($"[MigrationReactToUnityState] Daily challenge data saved to files");
		}

		private async UniTask SaveCurrentLevelProgressData()
		{
			DDebug.Log($"[MigrationReactToUnityState] Save current level progress data to files");

			var themesProgressFolder = Path.Combine(SavesPath, GameConstants.FileName.PROGRESS_SAVE_FOLDER);

			DM.InitFolder(SavesPath);
			DM.InitFolder(themesProgressFolder);

			var currentLevelProgressSavePathTemplate =
				Path.Combine(themesProgressFolder, CURRENT_LEVEL_PROGRESS_PATH_TEMPLATE);

			foreach (var currentLevelProgressData in CurrentLevelProgressData)
			{
				DDebug.Log(
					$"[MigrationReactToUnityState] Save current level progress data for language {currentLevelProgressData.Key}");

				var path = string.Format(currentLevelProgressSavePathTemplate, currentLevelProgressData.Key);

				await DM.Files.SaveProtobufAsync(currentLevelProgressData.Value, path);
			}

			DDebug.Log($"[MigrationReactToUnityState] Current level progress data saved to files");
		}
	}
}
