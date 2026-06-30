using System;
using System.Collections.Generic;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using Severex.Core.DataManager.Provider;
using Severex.Core.Tools;

namespace Client.Scripts.DataManger
{
	public class ThemesQueueLoader
	{
		private readonly Queue<ThemeRequestData> _themesQueue = new();
		private readonly Dictionary<long, string> _serverRequestPaths = new();
		private readonly LevelsDataProvider _levelsDataProvider;
		private readonly ThemeImagesDataService _themeImagesDataService;
		private readonly ProgressDataService _progressDataService;

		private bool _loading;
		public event Action<ThemeData> OnThemeLoaded;

#if RT_DEV && CHEATS
		public int CheatCountOfRequests => _themesQueue.Count;
#endif

		public ThemesQueueLoader(LevelsDataProvider levelsDataProvider,
								 ThemeImagesDataService themeImagesDataService,
								 ProgressDataService progressDataService)
		{
			_levelsDataProvider = levelsDataProvider;
			_themeImagesDataService = themeImagesDataService;
			_progressDataService = progressDataService;
		}

		public void AddThemeToQueue(ThemeRequestData theme)
		{
			if (_themesQueue.Contains(theme))
			{
				DDebug.LogError("Something went wrong! Theme is already in queue: " + theme.Index);
				return;
			}

			_themesQueue.Enqueue(theme);

			if (!_loading)
				LoadThemes().Forget();
		}

		public void CancelLoading()
		{
			if (_serverRequestPaths.Count == 0) return;

			foreach (var path in _serverRequestPaths)
			{
				_levelsDataProvider.StopLoadingJsonForServersAll(path.Value);
			}

			_themesQueue.Clear();
			_serverRequestPaths.Clear();
			_loading = false;
		}

		private async UniTask LoadThemes()
		{
			_loading = true;

			while (_themesQueue.Count > 0)
			{
				var dataForLoad = _themesQueue.Peek();
				var success = await LoadThemeWithRetryPolicyFromServerAsync(dataForLoad);

				if (success)
				{
					if (_themesQueue.Count > 0)
						_themesQueue.Dequeue();

					continue;
				}
				_themesQueue.Clear();
				_loading = false;

				return;
			}

			_loading = false;
		}

		private async UniTask<bool> LoadThemeWithRetryPolicyFromServerAsync(ThemeRequestData themeRequestData)
		{
			var serverReqControl = new ServerRequestControl();

			var path = _levelsDataProvider.GetThemePath(themeRequestData.GroupKey, themeRequestData.Index,
				themeRequestData.LoopIndex);

			_serverRequestPaths.Add(themeRequestData.Index, path);

			var theme = await _levelsDataProvider.LoadThemeFromServerAsyncWithRetryPolicy(path,
							themeRequestData.GroupKey, serverReqControl);

			_serverRequestPaths.Remove(themeRequestData.Index);

			if (serverReqControl.ShouldCancel || theme == null) return false;

			DDebug.Log("[ThemesDataService][ThemesQueueLoader] StartLoadImageAsync with queue for theme: " + theme.Key);
			_themeImagesDataService.LoadImageAsync(theme.Key, themeRequestData.GroupKey).Forget();

			OnThemeLoaded?.Invoke(theme);

			return true;
		}
	}

	public struct ThemeRequestData : IEquatable<ThemeRequestData>
	{
		public string GroupKey;
		public int Index;
		public int LoopIndex;

		public bool Equals(ThemeRequestData other) => GroupKey == other.GroupKey && Index == other.Index && LoopIndex == other.LoopIndex;

		public override bool Equals(object obj) => obj is ThemeRequestData other && Equals(other);

		public override int GetHashCode() => HashCode.Combine(GroupKey, Index, LoopIndex);
	}
}
