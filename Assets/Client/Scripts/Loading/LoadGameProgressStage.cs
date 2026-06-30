using System.Threading;
using Client.DataManger.AppDataProvider;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;

namespace Client.Loading
{
    [UsedImplicitly]
    public class LoadGameProgressStage : ALoadingStage
    {
        private readonly ProgressDataProvider _progresses;
		private readonly CurrentLevelProgressDataProvider _currentLevelProgressDataProvider;
		private readonly DailyChallengeDataProvider _dailyChallengeDataProvider;
		private readonly LeaderboardDataProvider _leaderboardDataProvider;
        
        public override int Priority => LoadingPriorities.AfterGdprAccepted;

		public LoadGameProgressStage(ProgressDataProvider progresses,
									 CurrentLevelProgressDataProvider currentLevelProgressDataProvider,
									 DailyChallengeDataProvider dailyChallengeDataProvider,
									 LeaderboardDataProvider leaderboardDataProvider)
        {
            _progresses = progresses;
			_currentLevelProgressDataProvider = currentLevelProgressDataProvider;
			_dailyChallengeDataProvider = dailyChallengeDataProvider;
			_leaderboardDataProvider = leaderboardDataProvider;
        }
        
        public override UniTask LoadAsync(CancellationToken token)
        {
			_currentLevelProgressDataProvider.InitializeFolder();
			_dailyChallengeDataProvider.InitializeFolder();
			_leaderboardDataProvider.InitializeFolder();
			_progresses.InitializeFolders();
            
            return UniTask.CompletedTask;
        }
    }
}
