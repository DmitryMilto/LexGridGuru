using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Client.Protobuf;
using Client.Scripts.React.Data;
using Client.Scripts.React.Data.Backups;
using Client.Scripts.React.Data.Themes;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Models.Themes.Main;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using ThemeData = Client.Scripts.React.Models.Themes.ThemeData;

namespace Client.Scripts.React.Providers.Migrations
{
	[UsedImplicitly]
	public class MigrationThemeProvider
	{
		private string CachePath =>
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.CACHE_FOLDER);

		private readonly IAsyncLocalStorage _localStorage;
		private readonly ReactLevelProgressProvider _levelProgressProvider;
		private readonly MigrationRemoteConfigProvider _migrationRemoteConfigProvider;

		private const string THEMES_FOLDER_NAME = "themes";
		private const string CACHED_THEMES_FILE_NAME = "cached_themes.bin";

		public MigrationThemeProvider(IAsyncLocalStorage localStorage,
									  ReactLevelProgressProvider levelProgressProvider,
									  MigrationRemoteConfigProvider migrationRemoteConfigProvider)
		{
			_localStorage = localStorage;
			_levelProgressProvider = levelProgressProvider;
			_migrationRemoteConfigProvider = migrationRemoteConfigProvider;
		}

		public async UniTask<(
			ProgressData progressData,
			int currentCompletedThemes,
			DailyChallengeProgressData dailyChallengeProgress,
			ThemeLevelProgressData currentLevelProgress)>
			GetProgressData(TypeReactFolder folder, SystemLanguageSeverex language)
		{
			var progressData = new ProgressData();

			var (theme, level) = await GetThemesAndLevel(folder, language);

			if (theme == null) return (null, 0, null, null);
			
			var (dailyChallengeProgress, currentLevelProgress) =
				SyncFilesProgressData(theme, level, progressData, language);
			await MoveThemes(language, theme);
			MoveAllImagesToUnity(language, theme.TodayThemes).Forget();

			return (progressData, theme.TodayCompletedThemesCount, dailyChallengeProgress, currentLevelProgress);
		}

		private async UniTask<(ReactThemes, ReactLevelData)> GetThemesAndLevel(
			TypeReactFolder folder, SystemLanguageSeverex language)
		{
			switch (folder)
			{
				case TypeReactFolder.Persist:

					var theme = await LoadFileAsync<PersistThemes>(TypeReactFolder.Persist,
									ReactConstants.Persists.REACT_THEMES);

					theme.TodayThemes = theme.TodayThemes.OrderBy(t => t.ThemeIndex).ToList();
					
					var level = await LoadFileAsync<PersistLevel>(TypeReactFolder.Persist,
									ReactConstants.Persists.REACT_LEVEL);

					return (theme.ToReactThemes(), level.ToReactLevelData());

				case TypeReactFolder.Backup:
					var localization = AppLocalization.GetLanguageString(language);

					var fileThemesPath = Path.Combine(localization, ReactConstants.Backups.BackupThemes);
					var fileLevelsPath = Path.Combine(localization, ReactConstants.Backups.BackupLevel);

					var themes = await LoadFileAsync<ThemesBackup>(TypeReactFolder.Backup, fileThemesPath);

					if (themes == null) return (null, null);
					
					themes.Themes.TodayThemes = themes.Themes.TodayThemes.OrderBy(t => t.ThemeIndex).ToList();
					
					var levels = await LoadFileAsync<LevelsBackup>(TypeReactFolder.Backup, fileLevelsPath);

					return (themes.Themes, levels.Levels);

				case TypeReactFolder.Data:
				default:
					return (null, null);
			}
		}

		private async UniTask<T> LoadFileAsync<T>(TypeReactFolder folder, string path)
		{
			var file = await _localStorage.LoadAsync<T>(folder, path);
			DDebug.Log(
				$"[MigrationThemeProvider][LoadFileAsync] End. type={typeof(T).Name}, folder={folder}, path={path}, result={(file == null ? "null" : "not null")}");

			return file;
		}

		private (DailyChallengeProgressData dailyChallengeProgress, ThemeLevelProgressData currentLevelProgress)
			SyncFilesProgressData(ReactThemes theme, ReactLevelData level, in ProgressData progressData,
				SystemLanguageSeverex language)
		{
			DailyChallengeProgressData dailyChallengeProgress = null;
			ThemeLevelProgressData currentLevelProgress = null;

			if (theme != null)
			{
				progressData.ThemeIndexForLoading = theme.ExpectedIndex;
				progressData.TotalCompletedThemesLevels = theme.ModeLevels;
				progressData.TotalCompletedThemesWords = theme.ModeWords;
				progressData.LoopIndex = theme.LoopedIndex;
				progressData.CurrentThemeIndex = theme.ThemeIndex;

				var date = theme.TodayDate.ParseDayMonth();

				if (date.HasValue)
				{
					if (date.Value.Date == DateTime.Now.Date)
					{
						dailyChallengeProgress = GetDailyChallengeProgressData(theme, language);
					}
				}
			}

			if (level != null)
			{
				progressData.CurrentThemeLevelIndex = level.LevelIndex;
				currentLevelProgress = _levelProgressProvider.GetUnityLevelProgress(level);
			}
			else
			{
				progressData.CurrentThemeLevelIndex = 0;
			}

			return (dailyChallengeProgress, currentLevelProgress);
		}

		private DailyChallengeProgressData GetDailyChallengeProgressData(ReactThemes reactThemes, SystemLanguageSeverex language)
		{
			var todayCompletedThemesCount = reactThemes.TodayCompletedThemesCount;

			if (todayCompletedThemesCount == 0) return null;

			var dailyChallengeProgress = new DailyChallengeProgressData()
			{
				TodayCompletedThemes = todayCompletedThemesCount
			};
			var currentThemeIndex = reactThemes.ThemeIndex;
			
			var td = DateTime.Today.Date;
			var dateTimeToday = new DateTime(td.Year, td.Month, td.Day, 0, 0, 0, DateTimeKind.Utc);
			dailyChallengeProgress.LastThemeCompletedDay = dateTimeToday.ToTimestamp();
			var themeGroup = _migrationRemoteConfigProvider.GetThemesSuburl(language);
			
			foreach (var theme in reactThemes.TodayThemes)
			{
				if (theme.ThemeIndex >= currentThemeIndex) break;

				dailyChallengeProgress.CompletedThemes.Add(
					new DailyChallengeCompletedTheme()
					{
						Key = theme.Key,
						Name = theme.Name,
						GroupKey = themeGroup,
					});
			}

			return dailyChallengeProgress;
		}

		private async UniTask MoveThemes(SystemLanguageSeverex language, ReactThemes theme)
		{
			var activeIndex = theme.ThemeIndex;

			if (theme.TodayThemes == null || theme.TodayThemes.Count == 0)
			{
				return;
			}

			var activeTheme = theme.TodayThemes
								   .SkipWhile(t => t.ThemeIndex < activeIndex)
								   .ToList();

			var code = AppLocalization.GetLanguageString(language);
			var list = new ActualThemesList();

			foreach (var t in activeTheme)
			{
				try
				{
					var path = Path.Combine(code, ReactConstants.Folders.PATH_MAIN,
						string.Format(ReactConstants.Formats.FILE_FORMAT_THEME, t.ThemeIndex));

					var actualTheme =
						await LoadFileAsync<ThemesData>(TypeReactFolder.Data, path);

					if (actualTheme == null || !actualTheme.ValidateThemeData()) continue;

					var serverResponseThemeData = actualTheme.ConvertToServerResponseThemeData();
					
					var themeData = new Protobuf.ThemeData();
					var themeGroup = _migrationRemoteConfigProvider.GetThemesSuburl(language);
					themeData.FillFromJsonObject(serverResponseThemeData, themeGroup);

					DDebug.Log($"[MigrationThemeProvider] MoveThemes: Save theme index {t.ThemeIndex}");
					DDebug.Log($"[MigrationThemeProvider] MoveThemes: Theme name {themeData}");
					list.ThemesData.Add(themeData);
				}
				catch (Exception ex)
				{
					//ignoring error
				}
			}
			
			await SaveCachedThemesAsync(language, list);
		}

		private async UniTask SaveCachedThemesAsync(SystemLanguageSeverex language, ActualThemesList themes)
		{
			var themesFolderPath = Path.Combine(CachePath, language.ToString(), THEMES_FOLDER_NAME);
			DM.InitFolder(themesFolderPath);
			var cacheThemesPath = Path.Combine(themesFolderPath, CACHED_THEMES_FILE_NAME);
			await DM.Files.SaveProtobufAsync(themes, cacheThemesPath);
		}
		
		private async UniTask MoveAllImagesToUnity(SystemLanguageSeverex language,
												   List<ThemeData> activeThemes)
		{
			var langCode = AppLocalization.GetLanguageString(language);

			var activeThemeKeys = activeThemes.Select(t => t.Key.ToString()).ToHashSet();

			var reactPath = Path.Combine(
				ReactConstants.ApplicationReactDataPath, langCode, ReactConstants.Folders.PATH_MAIN);

			var cachePath = Path.Combine(CachePath, language.ToString(), AssetsDataProvider.THEMES_ICONS_FOLDER);
			DM.InitFolder(cachePath);

			var dir = Directory.GetFiles(reactPath, "*.icon", SearchOption.TopDirectoryOnly);

			// Сортировка: файлы, чьи имена содержат ключи из activeThemeKeys
			var sortedDir = dir.Where(filePath => activeThemeKeys.Any(key =>
				Path.GetFileName(filePath).Contains(key, StringComparison.OrdinalIgnoreCase))).ToArray();

			foreach (var filePath in sortedDir)
			{
				var fileName = Path.GetFileName(filePath);
				var cacheFilePath = Path.Combine(cachePath, fileName);

				// Асинхронное копирование файла
				try
				{
					await UniTask.SwitchToThreadPool();
					try
					{
						File.Copy(filePath, cacheFilePath, true);
						DDebug.Log($"[MigrationThemeProvider] Moved theme icon from {filePath} to {cacheFilePath}");
					}
					finally
					{
						await UniTask.SwitchToMainThread();
					}
				}
				catch (Exception e)
				{
					DDebug.LogError($"[MigrationThemeProvider] Error moving theme icon from {filePath} to {cacheFilePath}. Exception: {e}");
				}
			}
		}
	}
}
