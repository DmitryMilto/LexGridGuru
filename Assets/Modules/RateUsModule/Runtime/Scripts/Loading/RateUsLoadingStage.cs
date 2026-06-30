using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Severex.RateUs
{
    [UsedImplicitly]
    internal class RateUsLoadingStage : ALoadingStage
    {
        private readonly LevelsProvider _levelsProvider;

        public override int Priority => LoadingPriorities.AfterLoadingGameScene;

        public RateUsLoadingStage(LevelsProvider levelsProvider)
        {
            _levelsProvider = levelsProvider;
        }

        public override async UniTask LoadAsync(CancellationToken token) => await _levelsProvider.InitializeAsync();
    }
}