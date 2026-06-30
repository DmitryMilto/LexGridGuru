using System;
using System.IO;
using Client.Localizations;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.React.Data;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.PersistFiles;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Audio.DataModel;
using Severex.Core.DataManager;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using UnityEngine;

namespace Client.Scripts.React.Providers.Migrations
{
	[UsedImplicitly]
	public class MigrationUserDataProvider
	{
		private const string USER_FOLDER_NAME = "user";
		private const string CACHED_NAME_FILE_NAME = "cached_user.bin";

		private string CachePath =>
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.CACHE_FOLDER);

		private readonly IAsyncLocalStorage _localStorage;
		private readonly AudioManagerDataModel _audioManagerDataModel;
		private readonly DefaultHintCurrencyManager _defaultHintCurrencyManager;
		private readonly UserDataService _userDataService;

		private DateTime _reactSessionDate;
		public DateTime ReactSessionDate => _reactSessionDate;

		private int _migratedTotalLevelsFromApp;

		public UserData UserData { get; private set; } = new UserData();
		public SystemLanguageSeverex? CurrentLanguage { get; private set; } = null;

		public MigrationUserDataProvider(IAsyncLocalStorage localStorage, AudioManagerDataModel audioManagerDataModel,
										 DefaultHintCurrencyManager defaultHintCurrencyManager,
										 UserDataService userDataService)
		{
			_localStorage = localStorage;
			_audioManagerDataModel = audioManagerDataModel;
			_defaultHintCurrencyManager = defaultHintCurrencyManager;
			_userDataService = userDataService;
		}

		public async UniTask<bool> IsNeededMigration() =>
			await _localStorage.ExistsAsync(TypeReactFolder.Persist,
				ReactConstants.Persists.REACT_APP);

		public async UniTask SyncUserData()
		{
			DDebug.Log($"[MigrationReactToUnityState] [User Sync] Start migration react user data to unity");

			var file = await _localStorage.LoadAsync<PersistApp>(TypeReactFolder.Persist,
						   ReactConstants.Persists.REACT_APP);

			if (file == null)
			{
				DDebug.Log($"[MigrationReactToUnityState] [User Sync] Stop. React user data not found");

				return;
			}

			_reactSessionDate = file.SessionDate.ParseDayMonth() ?? DateTime.MinValue;
			_audioManagerDataModel.SfxEnabled = file.Sound;
			_audioManagerDataModel.Save();
			PlayerPrefsExtensions.SetBool("vibration_enabled", file.Vibration);
			PlayerPrefs.SetInt("session_id_key", file.SessionCounter);

			_defaultHintCurrencyManager.Set(file.Hints);

			var totalLevel = 0;

			try
			{
				totalLevel =
					int.TryParse(file.TotalLevels, out var result) && result > 0
						? result
						: 0;
			}
			catch
			{
				Debug.LogException(new Exception($"Could not parse total level {file.TotalLevels}"));
			}

			_migratedTotalLevelsFromApp = totalLevel;

			if (!file.FreeHintAvailable)
			{
				UserData.TimeGiveFreeHint = file.NextFreeHintTimeUnix;
			}

			var languageReact = file.CustomLanguage.Contains("null") ? file.InitLevelsLang :
								file.CustomLanguage.Contains(file.InitLevelsLang) ? file.InitLevelsLang :
								file.CustomLanguage;

			if (AppLocalization.TryGetSupportedLanguage(languageReact, out var language))
			{
				DDebug.Log($"[MigrationReactToUnityState] [User Sync] Set current language to {language}");
				CurrentLanguage = language;
				UserData.KeyboardTypes[(int)language] = file.FrenchKeyboardType.ToUnityKeyboardType();
				AppLocalization.CurrentLanguage = language;
			}

			UserData.FontSize = file.FontSize.ToUnityFontSize();

			DDebug.Log($"[MigrationReactToUnityState] [User Sync] End migration react user data to unity");

			PlayerPrefs.Save();
		}

		public void AddTotalLevel(int totalLevels, int tutorialLevels)
		{
			DDebug.Log(
				$"[MigrationReactToUnityState] [User Sync] Set total levels. Levels from UserData: {_migratedTotalLevelsFromApp};" +
				$"\n 2. Levels from Progress  {totalLevels};" +
				$"\n 3. Tutorial Levels {tutorialLevels}");

			if (totalLevels > _migratedTotalLevelsFromApp)
			{
				_migratedTotalLevelsFromApp = totalLevels;
				SetMigratedLevelCounters(_migratedTotalLevelsFromApp);

				return;
			}

			_migratedTotalLevelsFromApp += tutorialLevels;
			SetMigratedLevelCounters(_migratedTotalLevelsFromApp);
		}

		private void SetMigratedLevelCounters(int value)
		{
			_userDataService.StartedLevelsCount.Set(value);
			_userDataService.CompletedLevelsCount.Set(value);
			PlayerPrefs.Save();
		}

		public async UniTask SaveUserData()
		{
			DDebug.Log($"[MigrationReactToUnityState] Save user data to cache");

			var themesFolderPath = Path.Combine(CachePath, USER_FOLDER_NAME);
			var cacheUserPath = Path.Combine(themesFolderPath, CACHED_NAME_FILE_NAME);

			DM.InitFolder(themesFolderPath);

			var result = await DM.Files.SaveProtobufAsync(UserData, cacheUserPath);
			DDebug.Log($"[MigrationReactToUnityState] User data saved to cache {result}");
		}
	}
}
