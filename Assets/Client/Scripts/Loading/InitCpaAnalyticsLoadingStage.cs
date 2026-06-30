using System.Threading;
using Client.Scripts.Analytics.Services;
using Cysharp.Threading.Tasks;
using Severex.Core.Session;
using Severex.Modules.Base;
using Severex.RemoteConfig;

namespace Client.Loading
{
	public class InitCpaAnalyticsLoadingStage : ALoadingStage
	{
		private readonly CpaConditionMetAnalyticsService _cpaConditionMetAnalyticsService;
		public override int Priority => LoadingPriorities.BeforeGdprShow;

		public InitCpaAnalyticsLoadingStage(CpaConditionMetAnalyticsService cpaConditionMetAnalyticsService)
		{
			_cpaConditionMetAnalyticsService = cpaConditionMetAnalyticsService;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			_cpaConditionMetAnalyticsService.LoadAsync().Forget();
			RemoteConfigManager.OnFetchComplete += _cpaConditionMetAnalyticsService.FetchAndReloadIfChanged;
			SessionManager.OnNewSession += LoadAsyncAndForget;

			return UniTask.CompletedTask;

			void LoadAsyncAndForget() => _cpaConditionMetAnalyticsService.LoadAsync().Forget();
		}
	}
}
