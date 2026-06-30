using System.Threading;
using Client.Localizations;
using Client.RemoteConfig;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Loading;
using Severex.Modules.Base;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;

namespace Client.Loading
{
    [UsedImplicitly]
    public class SetupStartupParametersLoadingStage : ALoadingStage
    {
        private readonly StartupParametersProvider _provider;

        public override int Priority => LoadingPriorities.BeforeDataLoading;
        
        public SetupStartupParametersLoadingStage(StartupParametersProvider provider)
        {
            _provider = provider;
        }
        
        public override UniTask LoadAsync(CancellationToken token)
        {
            _provider.Parameters = new()
            {
                CurrentLanguage = AppLocalization.CurrentLanguage,
                RemoteDefaults = RemoteConfigManager.PrepareParameters(RemoteInfo._defaults),
                CmpDays = () => RemoteConfigManager.GetInt(CoreModuleRemoteKey.cmp_tcf_days),
            };

            return UniTask.CompletedTask;
        }
    }
}