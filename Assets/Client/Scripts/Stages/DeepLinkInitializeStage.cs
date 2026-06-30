using System;
using System.Threading;
using Client.Loading;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Modules.Base;
using Severex.Notifications;
using UnityEngine;

namespace Client.Scripts.Stages
{
	[UsedImplicitly]
	public class DeepLinkInitializeStage : ILoadingStage, IDisposable
	{
		private readonly DeepLinksManager _deepLinksManager;
		private readonly DeepLinkDataService _deepLinkDataService;
		private readonly AppReloadService _appReloadService;
		public string StageName => nameof(DeepLinkInitializeStage);
		public int Priority => ClientLoadingPriorities.INIT_DEEPLINK;

		public DeepLinkInitializeStage(DeepLinkDataService deepLinkDataService, AppReloadService appReloadService,
									   DeepLinksManager deepLinksManager)
		{
			_deepLinkDataService = deepLinkDataService;
			_appReloadService = appReloadService;
			_deepLinksManager = deepLinksManager;
		}

		public UniTask LoadAsync(CancellationToken token)
		{
			_appReloadService.OnAppReloadAfterNewSession += DeepLinksChecking;
			_deepLinksManager.ReceiveDynamicLink += _deepLinkDataService.OnReceiveDynamicLinkHandle;
			DeepLinksChecking();

			return UniTask.CompletedTask;
		}

		public void Dispose()
		{
			_appReloadService.OnAppReloadAfterNewSession -= DeepLinksChecking;
			_deepLinksManager.ReceiveDynamicLink -= _deepLinkDataService.OnReceiveDynamicLinkHandle;
		}

		private void DeepLinksChecking()
		{
			var startupUrl = Application.absoluteURL;
			DDebug.Log($"[DeepLinkDataService] LoadAsync {startupUrl}");

			var (success, type, data) = _deepLinksManager.GrabDeeplink();

			if (success)
			{
				// Cold start fallback: use manager parse result when event fired before subscription.
				_deepLinkDataService.OnReceiveDynamicLinkHandle(type, data);
			}
		}
	}
}
