using System;
using System.Collections.Generic;
using System.Linq;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.DataManager.Provider;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.RemoteConfig;
using UnityEngine;
using Screen = Severex.Core.Screen.Screen;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class ThemeImagesDataService : IGlobalReInitable, IDisposable
	{
		private readonly AssetsDataProvider _assetsDataProvider;
		private readonly UserDataService _userDataService;
		private readonly HashSet<string> _serverRequestPaths = new();
		private readonly HashSet<string> _loadedSmallImageNames = new();
		private string _loadedBigImageName;

		private IconType BigImageType =>
			Screen.IsTablet() ? IconType.tablet_illustration : IconType.mobile_illustration;

		private IconType SmallImageType =>
			Screen.IsTablet() ? IconType.icon_tablet_illustration : IconType.icon_mobile_illustration;

		private SystemLanguageSeverex CurrentLanguage => _userDataService.LevelsLanguage;
#if RT_DEV
		public int CheatLoadingImagesCount => _serverRequestPaths.Count;
#endif

		public event Action<long> OnSomeImageLoaded;
		public event Action OnAppConfigFetched;

		public ThemeImagesDataService(AssetsDataProvider assetsDataProvider, UserDataService userDataService)
		{
			_assetsDataProvider = assetsDataProvider;
			_userDataService = userDataService;
		}

		public UniTask ReInit(SystemLanguageSeverex language)
		{
			CancelLoading();
			UnloadImages();

			_assetsDataProvider.InitThemesFolderIfRequired(CurrentLanguage);

			return UniTask.CompletedTask;
		}

		public void ClearAndUnloadCache()
		{
			CancelLoading();
			UnloadImages();
			ClearThemeImagesCache();

			OnAppConfigFetched?.Invoke();
		}

		public void ClearAndUnloadCache(IEnumerable<long> keys)
		{
			CancelLoading();
			UnloadAndClearThemeImagesByKeys(keys);
		}

		public async UniTask<Texture2D> GetSmallImage(long themeKey)
		{
			var imageName = ThemesIconNamesHelper.GetSmallIconName(themeKey);
			Texture2D image = null;

			if (_assetsDataProvider.IsThemeImageExists(imageName))
			{
				image = await LoadThemeIconFromCacheAsync(imageName);
				if (image != null) _loadedSmallImageNames.Add(imageName);
			}

			return image;
		}

		public async UniTask<Texture2D> GetBigImage(long themeKey)
		{
			var imageName = ThemesIconNamesHelper.GetBigIconName(themeKey);
			Texture2D image = null;

			if (_assetsDataProvider.IsThemeImageExists(imageName))
			{
				image = await LoadThemeIconFromCacheAsync(imageName);
				_loadedBigImageName = imageName;
			}

			return image;
		}

		public async UniTask LoadImageAsync(long themeKey, string groupKey)
		{
			var imageName = ThemesIconNamesHelper.GetBigIconName(themeKey);

			var bigImageSuccess = await LoadImageFromServerIfRequired(imageName, themeKey, groupKey, BigImageType);

			imageName = ThemesIconNamesHelper.GetSmallIconName(themeKey);

			var smallImageSuccess = await LoadImageFromServerIfRequired(imageName, themeKey, groupKey, SmallImageType);

			DDebug.Log("[ThemeImagesDataService] LoadImageAsync finished " +
					   $"bigImageSuccess: {bigImageSuccess}, smallImageSuccess: {smallImageSuccess}" +
					   $"for themeKey: {themeKey}, groupKey: {groupKey}" +
					   $"{OnSomeImageLoaded?.GetInvocationList().ToString()}" +
					   $"{OnSomeImageLoaded?.GetInvocationList().Length}");

			if (!bigImageSuccess || !smallImageSuccess) return;
			OnSomeImageLoaded?.Invoke(themeKey);
		}

		private async UniTask<bool> LoadImageFromServerIfRequired(string imageName, long themeKey, string groupKey,
																  IconType iconType)
		{
			if (_assetsDataProvider.IsThemeImageExists(imageName)) return true;

			DDebug.Log($"[ThemeImagesDataService] Start loading image {imageName} groupKey {groupKey}");
			var success = await LoadThemeImageFromServerAndSaveAsync(themeKey, groupKey, iconType);
			DDebug.Log($"[ThemeImagesDataService] Finish loading {imageName}  success: {success}");

			return success;
		}

		public void RemoveAllListenersOnLoadingEvent()
		{
			DDebug.Log("[ThemeImagesDataService] Remove all listeners on loading event");
			OnAppConfigFetched = null;
			OnSomeImageLoaded = null;
		}

		private async UniTask<Texture2D> LoadThemeIconFromCacheAsync(string name)
		{
			var image = await _assetsDataProvider.LoadCachedThemeIconAsync(name);

			return image;
		}

		private async UniTask<bool> LoadThemeImageFromServerAndSaveAsync(long themeKey, string groupKey,
																		 IconType iconType)
		{
			var path = _assetsDataProvider.GetPathForThemeIcon(themeKey, iconType, groupKey);

			var addingSuccess = _serverRequestPaths.Add(path);

			if (!addingSuccess) return false;

			try
			{
				var success =
					await _assetsDataProvider.LoadThemeImageFromServerAsyncWithRetryPolicyAndSave(path, iconType,
						themeKey);

				return success;
			}
			finally
			{
				_serverRequestPaths.Remove(path);
			}
		}

		public async UniTask LoadCachedOrServerImagesForThemesAsync(IEnumerable<ThemeData> cachedThemes)
		{
			if (cachedThemes == null) return;

			foreach (var themeData in cachedThemes)
			{
				await LoadImageAsync(themeData.Key, themeData.GroupKey);
			}
		}

		private void UnloadImages()
		{
			UnloadBigImage();
			UnloadSmallImages();
		}

		public void UnloadBigImage()
		{
			if (_loadedBigImageName == null) return;

			_assetsDataProvider.UnloadTexture(_loadedBigImageName);
			_loadedBigImageName = null;
		}

		public void UnloadSmallImages()
		{
			if (_loadedSmallImageNames.Count == 0) return;

			foreach (var imageName in _loadedSmallImageNames)
			{
				_assetsDataProvider.UnloadTexture(imageName);
			}

			_loadedSmallImageNames.Clear();
		}

		private void ClearThemeImagesCache()
		{
			if (_loadedSmallImageNames.Count != 0)
			{
				foreach (var imageName in _loadedSmallImageNames)
				{
					_assetsDataProvider.ClearThemeImagesCache(imageName);
				}

				_loadedSmallImageNames.Clear();
			}

			if (_loadedBigImageName != null)
			{
				_assetsDataProvider.ClearThemeImagesCache(_loadedBigImageName);
				_loadedBigImageName = null;
			}
		}

		private void UnloadAndClearThemeImagesByKeys(IEnumerable<long> keys)
		{
			foreach (var key in keys)
			{
				var imageName = ThemesIconNamesHelper.GetBigIconName(key);
				_assetsDataProvider.ClearThemeImagesCache(imageName);

				imageName = ThemesIconNamesHelper.GetSmallIconName(key);
				_assetsDataProvider.ClearThemeImagesCache(imageName);
			}
		}

		private void CancelLoading()
		{
			DDebug.Log(
				$"[ThemesDataService][ThemeImagesDataService] CancelLoading called:\n{string.Join(",\n", _serverRequestPaths.Select(x => $"{x}"))}");

			if (_serverRequestPaths is null or { Count: 0 }) return;

			foreach (var serverRequestPath in _serverRequestPaths)
			{
				_assetsDataProvider.StopImageLoadingForServersAll(serverRequestPath);
			}

			_serverRequestPaths.Clear();
		}

		public void Dispose()
		{
			CancelLoading();
			UnloadImages();
			OnAppConfigFetched = null;
			OnSomeImageLoaded = null;
			DDebug.Log("[ThemeImagesDataService] Remove all listeners on loading event dispose");
		}

#if RT_DEV && CHEATS

		public void CheatUpdateGroupKeyIfRequired(bool b)
		{
			ClearAndUnloadCache();
		}
#endif
	}
}
