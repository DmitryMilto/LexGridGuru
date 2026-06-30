using System.Threading;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Loading;
using Severex.Core.Localizations;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class InitProvidersFoldersLoadingStage : ALoadingStage
	{
		private readonly UserDataProvider _users;
		private readonly LevelsDataProvider _levels;
		private readonly StartupParametersProvider _startupParametersProvider;
		private readonly AssetsDataProvider _assetsDataProvider;
		private readonly BotsDataProvider _botsDataProvider;

		public override int Priority => LoadingPriorities.AfterGdprAccepted;

		public InitProvidersFoldersLoadingStage(AssetsDataProvider assetsDataProvider, LevelsDataProvider levels,
												UserDataProvider users, BotsDataProvider botsDataProvider,
												StartupParametersProvider startupParametersProvider)
		{
			_startupParametersProvider = startupParametersProvider;
			_assetsDataProvider = assetsDataProvider;
			_levels = levels;
			_users = users;
			_botsDataProvider = botsDataProvider;
		}

		public override async UniTask LoadAsync(CancellationToken token)
		{
			await _users.InitializeAsync();
			_assetsDataProvider.Initialize(AppLocalization.CurrentLanguage);
			await _levels.InitializeAsync(AppLocalization.CurrentLanguage);
			_levels.AddFetchRemoteListeners();
		}
	}
}
