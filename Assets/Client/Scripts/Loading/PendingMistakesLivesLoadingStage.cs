using System;
using System.Threading;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class PendingMistakesLivesLoadingStage : ALoadingStage, IDisposable
	{
		private readonly MistakesLifeDepositService _mistakesLifeDepositService;
		private readonly AppReloadService _appReloadService;

		public override int Priority => LoadingPriorities.BeforeGameStart;

		public PendingMistakesLivesLoadingStage(MistakesLifeDepositService mistakesLifeDepositService,
												AppReloadService appReloadService)
		{
			_mistakesLifeDepositService = mistakesLifeDepositService;
			_appReloadService = appReloadService;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			_appReloadService.OnAppReloadAfterNewSession += HandleNewSession;
			_mistakesLifeDepositService.ResolvePenaltyAfterColdStart();

			return UniTask.CompletedTask;
		}

		public void Dispose()
		{
			_appReloadService.OnAppReloadAfterNewSession -= HandleNewSession;
		}

		private void HandleNewSession()
		{
			_mistakesLifeDepositService.ResolvePenaltyAfterNewSession();
		}
	}
}
