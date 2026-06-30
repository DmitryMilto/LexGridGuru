using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;
using UnityEngine.SceneManagement;

namespace Client.Loading
{
    [UsedImplicitly]
    public class LoadGameSceneLoadingStage : ALoadingStage
    {
        public override int Priority => LoadingPriorities.LoadingGameScene;

        public override async UniTask LoadAsync(CancellationToken token)
        {
            await SceneManager.LoadSceneAsync((int)Scene.Main, LoadSceneMode.Additive).ToUniTask(cancellationToken: token);
			await UniTask.Yield();
		}
    }
}