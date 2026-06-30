using System.Threading;
using Client.Managers;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class UserDataServiceInitializeStage : ALoadingStage
	{
		private readonly UserDataService _userDataService;

		public override int Priority => LoadingPriorities.BeforeLoadingGameScene;

		public UserDataServiceInitializeStage( UserDataService userDataService)
		{
			_userDataService = userDataService;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			// await _userDataService.LoadDataAsync();
			return UniTask.CompletedTask;
		}
	}
}
