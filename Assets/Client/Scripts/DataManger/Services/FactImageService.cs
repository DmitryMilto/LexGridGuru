using System;
using System.IO;
using Client.DataManger.AppDataProvider;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.DataManager.Provider;
using Severex.Core.Screen;
using UnityEngine;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class FactImageService : IDisposable
	{
		private readonly AssetsDataProvider _assetsDataProvider;

		private string _factImageServerPathTemplate;
		private ServerRequestControl _serverRequestControl;

		public event Action<Texture2D> OnFactImageLoaded;

		public FactImageService(AssetsDataProvider assetsDataProvider)
		{
			_assetsDataProvider = assetsDataProvider;
		}

		public async UniTaskVoid GetFactImageAsync(long key)
		{
			var texture = await _assetsDataProvider.LoadFactImageFromDiskAsync(key);

			if (texture != null)
			{
				OnFactImageLoaded?.Invoke(texture);

				return;
			}

			_serverRequestControl = new ServerRequestControl();
			texture = await _assetsDataProvider.LoadFactImageFromServerAsync(key, _serverRequestControl);

			_serverRequestControl = null;
			OnFactImageLoaded?.Invoke(texture);
		}

		public async UniTaskVoid GetTutorialFactImageAsync()
		{
			var texture = await _assetsDataProvider.LoadTutorialFactImageFromCacheAsync();

			if (texture == null) return;
			OnFactImageLoaded?.Invoke(texture);
		}
		
		public void ClearFactImageCache(long key)
		{
			_assetsDataProvider.ClearFactImageCache(key);
		}

		public void CancelLoading()
		{
			if (_serverRequestControl != null) _serverRequestControl.ShouldCancel = true;
			_serverRequestControl = null;
		}

		public void Dispose()
		{
			CancelLoading();
		}
	}
}
