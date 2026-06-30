using System.Threading;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class SetupUserIdLoadingStage : ALoadingStage
	{
		private readonly UserDataService _user;

		public override int Priority => LoadingPriorities.AfterGdprAccepted + 1;

		public SetupUserIdLoadingStage(UserDataService user)
		{
			_user = user;
		}

		public override async UniTask LoadAsync(CancellationToken token)
		{
			await _user.LoadDataAsync();

			if (string.IsNullOrEmpty(_user.UserId))
			{
				_user.UserId = AnalyticsManager.GetUserId();
			}
		}
	}
}
