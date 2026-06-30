using System.Threading;
using Client.VContainer;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.VContainer;
using Severex.Modules.Base;
using Severex.Core.Tools;
using VContainer.Unity;

namespace Client.Loading
{
    [UsedImplicitly]
    public class SetupInstantiateManagerLoadingStage : ALoadingStage
    {
        public override int Priority => LoadingPriorities.AfterLoadingGameScene;

        public override async UniTask LoadAsync(CancellationToken token)
        {
            InstantiateManager.Instance._lifetimeScope = LifetimeScope.Find<MainSceneLifetimeScope>();

            await UniTask.Yield();
        }
    }
}