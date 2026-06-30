using System.Threading;
using Client.DataManger.AppDataProvider;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Client.Loading
{
    [UsedImplicitly]
    public class WaitForDataLoadingStage : ALoadingStage
    {
        private readonly LevelsDataProvider _levels;
        private readonly ProgressDataProvider _progresses;

        public override int Priority => LoadingPriorities.AfterLoadingGameScene;

        public WaitForDataLoadingStage(LevelsDataProvider levels, ProgressDataProvider progresses)
        {
            _levels = levels;
            _progresses = progresses;
        }

        public override async UniTask LoadAsync(CancellationToken token)
        {
            //TODO : need to connect progress downloading
            // await UniTask.WaitUntil(() => _levels.IsLoaded && _progresses.IsLoaded, cancellationToken: token);
        }
    }
}