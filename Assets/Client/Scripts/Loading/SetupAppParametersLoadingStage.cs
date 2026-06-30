using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;
using UnityEngine;

namespace Client.Loading
{
    [UsedImplicitly]
    public class SetupAppParametersLoadingStage : ALoadingStage
    {
        public override int Priority => LoadingPriorities.BeforeDataLoading;

        public override UniTask LoadAsync(CancellationToken token)
        {
            Input.multiTouchEnabled = false;
            Application.targetFrameRate = 60;
			#if RT_DEV
			Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
			#endif
            
            return UniTask.CompletedTask;
        }
    }
}