using System;
using System.IO;
using Client.Localizations;
using Client.Managers;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using Severex.Core.DataManager;
using Severex.Core.DataManager.Order;
using Severex.Core.DataManager.Provider;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using UnityEngine;
using Screen = Severex.Core.Screen.Screen;

namespace Client.DataManger.AppDataProvider
{
	/// <summary>
	///     Класс для управления загрузкой и кэшированием ассетов, таких как бандлы и изображения.
	/// </summary>
	public class AssetsDataProvider : IDataProvider
	{
		public const string THEMES_ICONS_FOLDER = "themes_icons";
		public const string FACTS_FOLDER = "fact_icons";
		private const string TUTORIAL_IMAGES_FOLDER = "tutorial_popup_image";
		private const string FILE_TUTORIAL_PATH = "tutorials";

		private const string FILE_TUTORIAL_NAME = "tutorial_{0}";

		private string _themeIconsCachePathFormat;
		private string _factIconsCachePathFormat;
		private readonly string _cachePath;
		private readonly string _tutorialsCachePath;
		private readonly string _tutorialsFactCachePath;

		private const string PROD_HOST = "db";

#if RT_DEV
		private const string TEST_HOST = "db_test";
		private const string HOST = TEST_HOST;
#else
		private const string HOST = PROD_HOST;
#endif

		private string FactImageType => Screen.IsTablet() ? "fact_tab_img" : "fact_img";

		/// <summary>
		///     Получение изображения темы по ее id и группе 0 - host, 1 - название группы, 2 - imgType, 3 - уникальный идентификатор
		///     темы
		/// </summary>
		private const string SERVER_THEME_ICON_BY_ID_PATH_TEMPLATE = "api/v1/theme/{0}/{1}/{2}/{3}";

		/// <summary> 0 - host, 1 - groupKey, 2 - levelId, 3 - fact_img или fact_tab_img</summary>
		private const string
			SERVER_FACT_IMAGE_PATH_TEMPLATE = "api/v1/level/{0}/factV2/{1}/{2}/{3}"; // "factV2/{0}/{1}/{2}";

		public AssetsDataProvider()
		{
			var embeddedPath = Path.Combine(Application.streamingAssetsPath, GameConstants.FileName.EMBEDDED_FOLDER);

			_cachePath = Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.CACHE_FOLDER);

			_tutorialsCachePath = Path.Combine(embeddedPath, FILE_TUTORIAL_PATH);
			_tutorialsFactCachePath = Path.Combine(embeddedPath, TUTORIAL_IMAGES_FOLDER);
		}

		public void Initialize(SystemLanguageSeverex language)
		{
			var themesIconsFolderPath = Path.Combine(_cachePath, language.ToString(), THEMES_ICONS_FOLDER);
			var factsIconsFolderPath = Path.Combine(_cachePath, FACTS_FOLDER);

			_themeIconsCachePathFormat = Path.Combine(themesIconsFolderPath, "{0}.icon");
			_factIconsCachePathFormat = Path.Combine(factsIconsFolderPath, "{0}.icon");

			DM.InitFolder(themesIconsFolderPath);
			DM.InitFolder(factsIconsFolderPath);
		}

		public void InitThemesFolderIfRequired(SystemLanguageSeverex language)
		{
			var themesIconsFolderPath = Path.Combine(_cachePath, language.ToString(), THEMES_ICONS_FOLDER);
			_themeIconsCachePathFormat = Path.Combine(themesIconsFolderPath, "{0}.icon");
			DM.InitFolder(themesIconsFolderPath);
		}

		public async UniTask<Texture2D> LoadCachedThemeIconAsync(string name)
		{
			var path = string.Format(_themeIconsCachePathFormat, name);
			var localResult = await LoadLocalImageBytes(path);
			DDebug.Log($"[AssetsDataProvider]: LoadCachedThemeIconAsync Load Local bytes:  {localResult != null}");

			if (localResult == null || localResult.Length == 0) return null;

			var textureResult = await CreateTextureFromBytes(name, localResult);
			DDebug.Log($"[AssetsDataProvider]: LoadCachedThemeIconAsync create texture from bytes:  {path}");

			return textureResult;
		}

		/// <summary>
		///     Создает текстуру из массива байтов.
		/// </summary>
		/// <param name="key">Идентификатор изображения.</param>
		/// <param name="bytes">Массив байтов изображения.</param>
		/// <returns>Текстура изображения.</returns>
		private async UniTask<Texture2D> CreateTextureFromBytes(string key, byte[] bytes)
		{
			var textureResult = await TexturesManager.LoadTextureAsync(key, bytes, TextureFormat.ETC2_RGBA8Crunched,
									new Vector2Int(296, 296), FilterMode.Point, false);

			return textureResult;
		}

		private async UniTask<byte[]> LoadLocalImageBytes(string path)
		{
			var result = await LoadFileBytesAsync(path);

			return result;
		}

		public async UniTask<bool> LoadThemeImageFromServerAsyncWithRetryPolicyAndSave(
			string path, IconType imageType, long themeId)
		{
			var result = await LoadServerImageBytesWithRetryPolicy(path);

			var name = ThemesIconNamesHelper.GetIconName(themeId, imageType);

			DDebug.Log(
				$"[AssetsDataProvider]: LoadThemeImageFromServerAsyncWithRetryPolicy Image loaded from server: {path}" +
				$"Is contain texture: {TexturesManager.ContainsTexture(name)}");

			var localCachePath = string.Format(_themeIconsCachePathFormat, name);
			var success = await SaveFileBytesAsync(localCachePath, result);

			return success;
		}

		public async UniTask<Texture2D> LoadFactImageFromServerAsync(long levelKey,
																	 ServerRequestControl serverRequestControl)
		{
			var groupKey = RemoteConfigHelper.GetThemesGroupKey(AppLocalization.CurrentLanguage);
			var path = string.Format(SERVER_FACT_IMAGE_PATH_TEMPLATE, PROD_HOST, groupKey, levelKey, FactImageType);

			var result = await LoadServerImageBytes(path, serverRequestControl);
			var fileName = levelKey.ToString();

			if (TexturesManager.ContainsTexture(fileName)) return TexturesManager.GetTexture(fileName);

			var textureResult = await CreateTextureFromBytes(fileName, result);

			if (!textureResult) return textureResult;

			var localCachePath = string.Format(_factIconsCachePathFormat, fileName);
			SaveFileBytesAsync(localCachePath, result).Forget();

			return textureResult;
		}

		public async UniTask<Texture2D> LoadFactImageFromDiskAsync(long levelKey)
		{
			var path = string.Format(_factIconsCachePathFormat, levelKey);

			var result = await LoadLocalImageBytes(path);
			var name = levelKey.ToString();

			if (TexturesManager.ContainsTexture(name)) return TexturesManager.GetTexture(name);
			var textureResult = await CreateTextureFromBytes(name, result);

			return textureResult;
		}

		public async UniTask<Texture2D> LoadTutorialFactImageFromCacheAsync()
		{
			const string name_mobile = "tutorial_fact_mobile.png";
			const string name_table = "tutorial_fact_table.png";

			var iconName = Screen.IsTablet() ? name_table : name_mobile;
			var path = Path.Combine(Application.streamingAssetsPath, "embedded", "fact_image", iconName);
			var result = await LoadStreamingBytesAsync(path);

			var textureResult = await CreateTextureFromBytes(iconName, result);

			return textureResult;
		}

		public string GetPathForThemeIcon(long themeId, IconType iconType, string groupKey)
		{
			var path = string.Format(SERVER_THEME_ICON_BY_ID_PATH_TEMPLATE, HOST, groupKey, iconType.ToString(),
				themeId);

			return path;
		}

		private async UniTask<byte[]> LoadServerImageBytes(string path, ServerRequestControl serverRequestControl)
		{
			byte[] result = null;
			var isDone = false;

			void Loaded(byte[] loadResult)
			{
				result = loadResult;
				isDone = true;
			}

			DM.OrderTask.GetOrderTaskBuilder<byte[]>(OrderTaskProvider.ServersAll, OrderTaskResultDataType.Bytes, path)
			  .SetServerRequestParams(new ServerRequestParams(path, ServerPathType.AllHosts))
			  .SetServerRequestControl(serverRequestControl)
			  .SetCallback(Loaded)
			  .BuildAndOrder();

			await UniTask.WaitWhile(() => !isDone);

			return result;
		}

		private async UniTask<byte[]> LoadFileBytesAsync(string path)
		{
			byte[] result = null;
			var isDone = false;

			void Loaded(byte[] loaded)
			{
				result = loaded;
				isDone = true;
			}

			DM.OrderTask
			  .GetOrderTaskBuilder<byte[]>(OrderTaskProvider.Files, OrderTaskResultDataType.Bytes, path)
			  .SetCallback(Loaded)
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone);

			return result;
		}

		private async UniTask<byte[]> LoadStreamingBytesAsync(string path)
		{
			byte[] result = null;
			var isDone = false;

			void Loaded(byte[] loaded)
			{
				result = loaded;
				isDone = true;
			}

			DM.OrderTask
			  .GetOrderTaskBuilder<byte[]>(OrderTaskProvider.StreamingAssets, OrderTaskResultDataType.Bytes, path)
			  .SetCallback(Loaded)
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone);

			return result;
		}

		private async UniTask<bool> SaveFileBytesAsync(string path, byte[] data)
		{
			if (data == null) return false;

			var isDone = false;
			var isSaved = false;

			void Saved(bool saved)
			{
				isSaved = saved;
				isDone = true;
			}

			DM.OrderTask
			  .GetOrderTaskBuilder<byte[]>(OrderTaskProvider.Files, OrderTaskResultDataType.Bytes, path)
			  .SetSaveObj(data)
			  .SetCallback(Saved)
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone);

			return isSaved;
		}

		private async UniTask<byte[]> LoadServerImageBytesWithRetryPolicy(string path)
		{
			byte[] result = null;
			var isDone = false;

			void Loaded(byte[] loadResult)
			{
				result = loadResult;
				isDone = true;
			}

			bool NeedRestartChecker(byte[] taskResult)
			{
				if (taskResult != null) return false;
				DDebug.LogError($"[AssetsDataProvider]: Could not load image Bytes from server, trying again {path}");

				return true;
			}

			var orderTask = DM
							.OrderTask.GetOrderTaskBuilder<byte[]>(OrderTaskProvider.ServersAll,
								OrderTaskResultDataType.Bytes, path)
							.SetServerRequestParams(new ServerRequestParams(path, ServerPathType.AllHosts))
							.SetCallback(Loaded);

			orderTask.SetNeedRestartChecker(NeedRestartChecker);
			orderTask.SetRestartDelays(GameConstants.Retries.IMAGES_DEFAULT);

			orderTask.BuildAndOrder();

			await UniTask.WaitWhile(() => !isDone);

			return result;
		}

		public async UniTask<ThemeLevel> LoadTutorialLevel()
		{
			var language = AppLocalization.GetCurrentLanguageString();
			var name = string.Format(FILE_TUTORIAL_NAME, language);
			var filePath = Path.Combine(_tutorialsCachePath, name);

#if UNITY_EDITOR
			if (!File.Exists(filePath))
			{
				DDebug.LogError($"[TutorialDataService] Tutorial file not found: {filePath}");

				return null;
			}
#endif
			var level = await DM.Streaming.LoadProtobufAsync(ThemeLevel.Parser, filePath);

			return level;
		}

		public async UniTask<Texture2D> LoadTutorialTextureForPopup(string languageKey, string slideStep)
		{
			var fileName = string.Format("PictureSt_{0}.png", slideStep);
			var filePath = Path.Combine(_tutorialsFactCachePath, languageKey, fileName);
			var textureKey = $"{TUTORIAL_IMAGES_FOLDER}/{languageKey}/{fileName}";

#if UNITY_EDITOR
			if (!File.Exists(filePath))
			{
				DDebug.LogException(new Exception($"[AssetsDataService] Tutorial texture {languageKey}/{slideStep} not found: {filePath}"));
				return null;
			}
#endif

			var fileBytes = await LoadStreamingBytesAsync(filePath);
			if (fileBytes == null || fileBytes.Length == 0)
			{
				DDebug.LogException(new Exception($"[AssetsDataService] Tutorial texture {languageKey}/{slideStep} could not be loaded from StreamingAssets: {filePath}"));
				return null;
			}

			var textureResult = await CreateTextureFromBytes(textureKey, fileBytes);

			return textureResult;
		}

		public void StopImageLoadingForServersAll(string path) =>
			DM.OrderTask.CancelTask<byte[]>(OrderTaskProvider.ServersAll, path);

		/// <summary>
		///     Удаляет локальное изображение из кэша.
		/// </summary>
		/// <param name="key">Идентификатор изображения.</param>
		public void RemoveLocalImage(long key)
		{
			DM.Files.Remove(string.Format(_themeIconsCachePathFormat, key));
		}

		public void UnloadTexture(string name, bool force = true) => TexturesManager.UnloadTexture(name, force);

		public void ClearFactImageCache(long key)
		{
			UnloadTexture(key.ToString());
			var path = string.Format(_factIconsCachePathFormat, key);
			DM.Files.Remove(path);
		}

		public void ClearThemeImagesCache(string name)
		{
			UnloadTexture(name);
			var path = string.Format(_themeIconsCachePathFormat, name);
			DM.Files.Remove(path);
		}

		public bool IsThemeImageExists(string imageName)
		{
			var path = string.Format(_themeIconsCachePathFormat, imageName);

			var isExists = DM.Files.Exist(path);

			return isExists;
		}
	}
}
