using System;
using System.Collections.Generic;
using System.IO;
using Client.Protobuf;
using Client.Scripts.DataManger.Services;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.React.ServerResponses;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using Severex.Core.DataManager;
using Severex.Core.DataManager.Provider;
using Severex.Core.Localizations;
using Severex.Core.Session;
using Severex.Core.Tools.Extensions;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.DataManger.AppDataProvider
{
	/// <summary>
	/// Класс для управления уровнями, включая их загрузку и кэширование.
	/// В нашем случе уровни - темы
	/// </summary>
	public class LevelsDataProvider : IDataProvider, IDisposable, IGlobalReInitable
	{
#if RT_DEV
		private const string HOST = "db_test";
#else
		private const string HOST = "db";
#endif

		private const string THEMES_FOLDER_NAME = "themes";

		private const string CACHED_THEMES_FILE_NAME = "cached_themes.bin";

		/// <summary>
		/// Получение темы с сохранением прогресса
		/// 0 - host, 1 - groupKey, 2 - порядковый номер следующей  темы пользователя (БЕЗ ЗАЦИКЛИВАНИЯ), 3 - порядковый номер последней зацикленной темы
		/// </summary>
		private const string SERVER_THEME_TEMPLATE = "api/v1/theme/{0}/last-user-themegroup/{1}/{2}/{3}";

		/// <summary>
		/// Получение темы с сохранением прогресса
		/// 0 - host, 1 - groupKey, 2 - levelIndex
		/// </summary>
		private const string SERVER_UNIQUE_THEME_TEMPLATE = "api/v1/theme/{0}/{1}/{2}";
		
		private readonly Dictionary<long, ServerRequestControl> _levelInfoRequestControls = new();

		/// <summary> 0 - language </summary>
		private string _cacheThemesPath;

		private string _cacheDailyPath;

		private readonly string _cachePath;
		private readonly string _embeddedPath;

		private readonly ProtobufDataProvider _protobufDataProvider;
		private readonly JsonDataProvider _jsonDataProvider;
		private readonly LastUpdateChecker _lastUpdateChecker;

		public LevelsDataProvider(ServerRequestControlHeadersService serverRequestControlHeadersService,
			ProtobufDataProvider protobufDataProvider)
		{
			_cachePath = Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.CACHE_FOLDER);
			_embeddedPath = Path.Combine(Application.streamingAssetsPath, GameConstants.FileName.EMBEDDED_FOLDER);
			
			_jsonDataProvider = new JsonDataProvider(serverRequestControlHeadersService);
			_protobufDataProvider = protobufDataProvider;
			_lastUpdateChecker = new LastUpdateChecker(_jsonDataProvider);
		}

		public void AddFetchRemoteListeners()
		{
			RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetched;
		}

		public void Dispose()
		{
			RemoteConfigManager.OnFetchComplete -= OnRemoteConfigFetched;
		}

		public async UniTask InitializeAsync(SystemLanguageSeverex language)
		{
			GlobalReinitService.AddReinitableEntity(this);
			await UniTask.WaitWhile(() => !SessionManager.SessionStarted);

			var themesFolderPath = Path.Combine(_cachePath, language.ToString(), THEMES_FOLDER_NAME);

			_cacheThemesPath = Path.Combine(themesFolderPath, CACHED_THEMES_FILE_NAME);

			DM.InitFolder(_cachePath);
			DM.InitFolder(themesFolderPath);
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			await InitializeAsync(language);
		}

		public async UniTask<int> LoadMaxCountFromServerAsync(string path, ServerRequestControl serverRequestControl)
		{
			var maxCount = await _jsonDataProvider.LoadJsonDataFromServer<int>(path, serverRequestControl);

			return maxCount;
		}

		public async UniTask<ThemeData> LoadThemeFromServerAsyncWithRetryPolicy(
			string path, string groupKey, ServerRequestControl serverRequestControl)
		{
			var theme = await _jsonDataProvider.LoadJsonDataFromServerWithRetryPolicy<ServerResponseThemeData>(path,
							serverRequestControl);

			if (theme == null) return null;
			var themeData = new ThemeData();
			themeData.FillFromJsonObject(theme, groupKey);

			return themeData;
		}

		public async UniTask<ThemeData> LoadThemeFromServerAsync(string path, string groupKey,
																 ServerRequestControl serverRequestControl)
		{
			var theme = await _jsonDataProvider.LoadJsonDataFromServer<ServerResponseThemeData>(path,
							serverRequestControl);

			if (theme == null) return null;
			var themeData = new ThemeData();
			themeData.FillFromJsonObject(theme, groupKey);

			return themeData;
		}

		public async UniTask<ActualThemesList> LoadCachedThemesAsync()
		{
			var result = await _protobufDataProvider.LoadCachedProtobufAsync(_cacheThemesPath, ActualThemesList.Parser);

			return result;
		}

		public async UniTask<DateTime> GetThemeLastUpdateFromServerAsync(
			string path, ServerRequestControl serverRequestControl)
		{
			var lastUpdate = await _lastUpdateChecker.GetThemeLastUpdate(path, serverRequestControl);

			return lastUpdate;
		}

		public async UniTask SaveCachedThemesAsync(ActualThemesList themes) =>
			await _protobufDataProvider.SaveCachedProtobufAsync(_cacheThemesPath, themes, ActualThemesList.Parser);

		public string GetThemePath(string groupKey, int levelId, int loopIndex)
		{
			var path = string.Format(SERVER_THEME_TEMPLATE, HOST, groupKey, levelId, loopIndex);

			return path;
		}

		public string GetPathForUniqueTheme(string groupKey, long levelId)
		{
			var path = string.Format(SERVER_UNIQUE_THEME_TEMPLATE, HOST, groupKey, levelId);

			return path;
		}

		public string GetThemeLastUpdatePath(string groupKey, long themeID)
		{
			return _lastUpdateChecker.GetThemeLastUpdatePath(groupKey, themeID);
		}

		public void StopLoadingJsonForServersAll(string path) => _jsonDataProvider.StopJsonTasksForServersAll(path);

		private void OnRemoteConfigFetched(bool success) { }

		private void RemoveLocalLevelInfo(long levelId)
		{
			DM.Files.Remove(string.Format(_cacheThemesPath, levelId));
		}
#if RT_DEV && CHEATS
		public void CheatRemoveCachedList()
		{
			DM.Files.Remove(string.Format(_cacheThemesPath));
		}
#endif

		private void CancelServerLoadLevelInfo(long levelId)
		{
			if (_levelInfoRequestControls.TryGetValue(levelId, out var serverControl))
				serverControl.ShouldCancel = true;
		}

		private DateTime RemoveListLastModified
		{
			get =>
				PlayerPrefsExtensions.GetDate(GameConstants.PlayerPrefsKeys.RemoveListLastModifiedKey,
					DateTime.MinValue);
			set => PlayerPrefsExtensions.SetDate(GameConstants.PlayerPrefsKeys.RemoveListLastModifiedKey, value);
		}
	}
}
