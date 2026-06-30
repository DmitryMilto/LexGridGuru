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
	public class MigrationSubscriptionProvider
	{
		private readonly IAsyncLocalStorage _localStorage;

		public MigrationSubscriptionProvider(IAsyncLocalStorage localStorage)
		{
			_localStorage = localStorage;
		}

		public async UniTask SyncParamsForSubscription()
		{
			DDebug.Log("[MigrationReactToUnityState] Start migration react subscription to unity");

			var file = await _localStorage.LoadAsync<PersistBilling>(TypeReactFolder.Persist,
						   ReactConstants.Persists.REACT_BILLING);

			if (file == null)
			{
				DDebug.Log("[MigrationReactToUnityState] React billing not found");

				return;
			}

			if (file.Subscribed)
			{
				PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.WasSubscribedInReact, true);
				DDebug.Log("[MigrationReactToUnityState] React billing contains subscribed true");
			}
		}
	}
}
