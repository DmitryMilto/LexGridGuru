using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Windows;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class ShopDeepLinkService : IDisposable
	{
		private readonly DeepLinkDataService _deepLinkDataService;
		private readonly WindowsManager _windowsManager;
		private readonly ShopService _shopService;

		private bool _isProcessing;
		private bool _isListening;
		private CancellationTokenSource _cancellationTokenSource;

		public ShopDeepLinkService(DeepLinkDataService deepLinkDataService, WindowsManager windowsManager,
								   ShopService shopService)
		{
			_deepLinkDataService = deepLinkDataService;
			_windowsManager = windowsManager;
			_shopService = shopService;
		}

		public void AddListener()
		{
			if (_isListening) return;

			_isListening = true;
			_cancellationTokenSource = new CancellationTokenSource();
			_deepLinkDataService.OnDeepLinkReceived += TryOpenPendingShop;
		}

		public void RemoveListener()
		{
			if (!_isListening) return;

			_isListening = false;
			_deepLinkDataService.OnDeepLinkReceived -= TryOpenPendingShop;
			_cancellationTokenSource = null;
		}

		public void Dispose()
		{
			_cancellationTokenSource?.Cancel();
			RemoveListener();
		}

		public void TryOpenPendingShop()
		{
			TryOpenPendingShopAsync().Forget();
		}

		private async UniTaskVoid TryOpenPendingShopAsync()
		{
			if (_isProcessing) return;

			_isProcessing = true;

			try
			{
				await UniTask.WaitUntil(CanOpenShopWindow, cancellationToken: _cancellationTokenSource.Token);

				if (_deepLinkDataService.IsAnythingToShow(GameConstants.DeepLinks.SHOP))
				{
					_shopService.OpenShopWindow("notification");
				}
			}
			finally
			{
				_isProcessing = false;
			}
		}

		private bool CanOpenShopWindow() => _windowsManager.IsOpenedAny(WindowLayersEnum.Fullscreen);
	}
}
