using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Ads;
using Severex.Modules.Base;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;
using VContainer;

namespace Client.Loading
{
	[UsedImplicitly]
	public class FirebaseModuleValuesOverrideStage : ALoadingStage
	{
		private AdsRemoteInfo _adsRemoteInfo;

		[Inject]
		public void Construct(AdsRemoteInfo adsRemoteInfo)
		{
			_adsRemoteInfo = adsRemoteInfo;
		}

		public override int Priority => LoadingPriorities.DataLoading;

		public override UniTask LoadAsync(CancellationToken token)
		{
			OverrideCoreModuleRemotes();
			ChangeAdsModuleRemotes();

			return UniTask.CompletedTask;
		}

		// Do not override the parameters that are in AdsRemoteValues
		private void OverrideCoreModuleRemotes()
		{
			OverrideCoreModuleRemoteInfoKeyIfItPossible(CoreModuleRemoteKey.cpe_n_all, 25,
				nameof(CoreModuleRemoteKey.cpe_n_all));

			OverrideCoreModuleRemoteInfoKeyIfItPossible(CoreModuleRemoteKey.onboarding_game_end_events,
				"{\"1\":{\"gp\":\"s9u7xq\",\"ios\":\"4mqst4\"},\"2\":{\"gp\":\"m404y5\",\"ios\":\"kzd452\"},\"5\":{\"gp\":\"l20b41\",\"ios\":\"yfdnhk\"},\"10\":{\"gp\":\"846c74\",\"ios\":\"qhxx6r\"},\"15\":{\"gp\":\"udxbao\",\"ios\":\"ntwpy8\"},\"20\":{\"gp\":\"5zrpo9\",\"ios\":\"qyfenw\"},\"25\":{\"gp\":\"39e16h\",\"ios\":\"kyys3p\"},\"30\":{\"gp\":\"adkxl8\",\"ios\":\"rjm3v9\"},\"40\":{\"gp\":\"185tht\",\"ios\":\"a1jg4k\"},\"50\":{\"gp\":\"r86jvc\",\"ios\":\"tzzllp\"},\"75\":{\"gp\":\"9f003y\",\"ios\":\"nz7322\"},\"100\":{\"gp\":\"ltlfys\",\"ios\":\"h2cl6v\"},\"150\":{\"gp\":\"ewyxnx\",\"ios\":\"j1v1a1\"},\"200\":{\"gp\":\"5eta9c\",\"ios\":\"448c18\"},\"250\":{\"gp\":\"vyh84j\",\"ios\":\"cb8whb\"},\"300\":{\"gp\":\"ddtazg\",\"ios\":\"ghcz4n\"},\"350\":{\"gp\":\"4hw67q\",\"ios\":\"vb0otk\"},\"400\":{\"gp\":\"5gfs68\",\"ios\":\"w7fa5s\"},\"450\":{\"gp\":\"jsrm53\",\"ios\":\"s0sb3b\"},\"500\":{\"gp\":\"f3wjg3\",\"ios\":\"p18w4z\"},\"600\":{\"gp\":\"5d1kbk\",\"ios\":\"lw1fay\"},\"700\":{\"gp\":\"b56b0j\",\"ios\":\"r9sgjc\"}}",
				nameof(CoreModuleRemoteKey.onboarding_game_end_events));

			OverrideCoreModuleRemoteInfoKeyIfItPossible(CoreModuleRemoteKey.lives_restore_time, 1800,
				nameof(CoreModuleRemoteKey.lives_restore_time));
			
			OverrideCoreModuleRemoteInfoKeyIfItPossible(CoreModuleRemoteKey.lives_start_level, 2,
				nameof(CoreModuleRemoteKey.lives_start_level));

			OverrideCoreModuleRemoteInfoKeyIfItPossible(CoreModuleRemoteKey.vibration, 0,
				nameof(CoreModuleRemoteKey.vibration));
		}

		// The last override is here.
		private void ChangeAdsModuleRemotes()
		{
			OverrideAdsRemoteInfoKeyIfItPossible(AdsRemoteKey.crosspromo_on, 0, nameof(AdsRemoteKey.crosspromo_on));
			OverrideAdsRemoteInfoKeyIfItPossible(AdsRemoteKey.inter_start, 2, nameof(AdsRemoteKey.inter_start));

			OverrideAdsRemoteInfoKeyIfItPossible(AdsRemoteKey.ad_inter_placements_off, "exit_game,main,settings_close",
				nameof(AdsRemoteKey.ad_inter_placements_off));

			OverrideAdsRemoteInfoKeyIfItPossible(AdsRemoteKey.reward_inter_delay, 30,
				nameof(AdsRemoteKey.reward_inter_delay));
		}

		private void OverrideAdsRemoteInfoKeyIfItPossible<T>(AdsRemoteKey key, T value, string keyName)
		{
			if (_adsRemoteInfo.Defaults.ContainsKey(key))
				_adsRemoteInfo.Defaults[key] = new RemoteConfigValue(value, keyName);
		}

		private void OverrideCoreModuleRemoteInfoKeyIfItPossible<T>(CoreModuleRemoteKey key, T value, string keyName)
		{
			if (!ModuleRemoteValues.Defaults.ContainsKey(key)) return;
			ModuleRemoteValues.Defaults[key] = new RemoteConfigValue(value, keyName);
		}
	}
}
