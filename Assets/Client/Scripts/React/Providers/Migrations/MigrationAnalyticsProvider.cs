using Client.Scripts.Analytics;
using Client.Scripts.React.Data;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Models.PersistFiles;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;

namespace Client.Scripts.React.Providers.Migrations
{
	[UsedImplicitly]
	public class MigrationAnalyticsProvider
	{
		private readonly IAsyncLocalStorage _localStorage;

		public MigrationAnalyticsProvider(IAsyncLocalStorage localStorage)
		{
			_localStorage = localStorage;
		}

		public async UniTask SyncAnalytics()
		{
			DDebug.Log("[MigrationReactToUnityState] Start migration react analytics to unity");

			var file = await _localStorage.LoadAsync<PersistAnalytics>(
						   TypeReactFolder.Persist, ReactConstants.Persists.REACT_ANALYTICS);

			if (file == null)
			{
				DDebug.Log("[MigrationReactToUnityState] React analytics not found");

				return;
			}

			if (file.CpaConditionSent)
			{
				PlayerPrefsExtensions.SetBool(AnalyticsConstants.CPA_CONDITION_MET, true);
			}
		}
	}
}
