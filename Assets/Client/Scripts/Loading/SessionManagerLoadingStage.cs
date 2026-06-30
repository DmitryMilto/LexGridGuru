using System.Threading;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Session;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class SessionManagerLoadingStage : ALoadingStage
	{
		private readonly AppReloadService _appReloadService;
		private readonly RealTimeNewDayCheckService _realTimeNewDayCheckService;

		public override int Priority => LoadingPriorities.AfterGameReady + 1;

		public SessionManagerLoadingStage(AppReloadService appReloadService,
										  RealTimeNewDayCheckService realTimeNewDayCheckService)
		{
			_appReloadService = appReloadService;
			_realTimeNewDayCheckService = realTimeNewDayCheckService;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			SessionManager.SetCustomNewSessionTimeout(1800);
			SessionManager.OnNewSession += _appReloadService.SimulateNewSession;
			SessionManager.OnNewSession += _realTimeNewDayCheckService.UpdateDateAfterNewSession;

			return UniTask.CompletedTask;
		}
	}
}
