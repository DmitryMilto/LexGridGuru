using System.Threading;
using Client.Scripts.React.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Client.Scripts.React.States
{
	[UsedImplicitly]
	public class MigrationReactToUnityState : ALoadingStage
	{
		private readonly MigrationReactToUnityService _migrationReactToUnityService;
		public override int Priority => LoadingPriorities.AfterIosIdfaRequest + 3;

		public MigrationReactToUnityState(MigrationReactToUnityService migrationReactToUnityService)
		{
			_migrationReactToUnityService = migrationReactToUnityService;
		}
		
		public override async UniTask LoadAsync(CancellationToken token)
		{
			await _migrationReactToUnityService.MigrateData();
		}
	}
}
