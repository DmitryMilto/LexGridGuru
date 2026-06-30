using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.RateUs.RemoteConfig;
using Severex.RemoteConfig;
using VContainer.Unity;

namespace Severex.RateUs
{
    [UsedImplicitly]
    public class LevelsProvider : IInitializable, IDisposable
    {
		public int LevelForRateUs { get; private set; }
		public int RepeatInterval { get; private set; }

		public void Initialize()
        {
            RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetched;
        }
        
        public void Dispose()
        {
            RemoteConfigManager.OnFetchComplete -= OnRemoteConfigFetched;
        }

        public UniTask InitializeAsync()
        {
			LevelForRateUs = RemoteConfigManager.GetInt(RemoteKey.games_count_for_rate_us);
			RepeatInterval = RemoteConfigManager.GetInt(RemoteKey.games_count_for_repeat_rate_us);
            
            return UniTask.CompletedTask;
        }

        private void OnRemoteConfigFetched(bool success)
        {
            if (!success) return;
            
			LevelForRateUs = RemoteConfigManager.GetInt(RemoteKey.games_count_for_rate_us);
			RepeatInterval = RemoteConfigManager.GetInt(RemoteKey.games_count_for_repeat_rate_us);
        }
    }
}