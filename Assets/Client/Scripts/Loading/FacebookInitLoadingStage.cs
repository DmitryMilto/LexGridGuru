using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class FacebookInitLoadingStage : ALoadingStage
	{
		public override int Priority => LoadingPriorities.SplashHide;

		public override async UniTask LoadAsync(CancellationToken token)
		{
			AnalyticsManager.FacebookManualInitialize();
			await UniTask.Yield();
		}
	}
}
