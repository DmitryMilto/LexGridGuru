using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Severex.Modules.Base;
using Severex.RateUs.RemoteConfig;
using Severex.RemoteConfig;

namespace Severex.RateUs
{
    public class RateUsInitRemoteConfigLoadingStage : ALoadingStage
    {
		private readonly RateUsConfig _config;
		
        public override int Priority => LoadingPriorities.BeforeDataLoading;

		public RateUsInitRemoteConfigLoadingStage(RateUsConfig config)
		{
			_config = config;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			const string levelKey = nameof(RemoteKey.games_count_for_rate_us);
			const string repeatIntervalKey = nameof(RemoteKey.games_count_for_repeat_rate_us);

			var defaults = new Dictionary<string, RemoteConfigValue>
			{
				{ levelKey, new RemoteConfigValue(_config.DefaultLevelsValue, levelKey) },
				{ repeatIntervalKey, new RemoteConfigValue(_config.DefaultRepeatIntervalValue, repeatIntervalKey) },
			};

			RemoteConfigManager.RegisterValues(defaults);

			return UniTask.CompletedTask;
		}
    }
}