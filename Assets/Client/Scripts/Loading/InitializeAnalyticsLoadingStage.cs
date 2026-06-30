using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Analytics.Services;
using Severex.Modules.Base;
using AnalyticsManager = Client.Analytics.AnalyticsManager;

namespace Client.Loading
{
	[UsedImplicitly]
	public class InitializeAnalyticsLoadingStage : ALoadingStage
	{
		private readonly AnalyticsParametersProvider _analyticsParametersProvider;
		private readonly AnalyticsManager _analyticsManager;
		private readonly AdjustTokensService _adjustTokensService;

		public override int Priority => LoadingPriorities.BeforeDataLoading;

		public InitializeAnalyticsLoadingStage(AnalyticsParametersProvider analyticsParametersProvider,
											   AnalyticsManager analyticsManager,
											   AdjustTokensService adjustTokensService)
		{
			_analyticsParametersProvider = analyticsParametersProvider;
			_analyticsManager = analyticsManager;
			_adjustTokensService = adjustTokensService;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			_analyticsParametersProvider.Parameters = _analyticsManager.GetParameters();

			return UniTask.CompletedTask;
		}
	}
}
