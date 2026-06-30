using Client.DataManger.AppDataProvider;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Localizations;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class LeaderboardProgressDataService : IGlobalReInitable
	{
		private readonly LeaderboardDataProvider _leaderboardDataProvider;

		private SystemLanguageSeverex _currentLanguage;

		public LeaderBoardDataProgress LeaderboardData { get; set; }

		public LeaderboardProgressDataService(LeaderboardDataProvider leaderboardDataProvider)
		{
			_leaderboardDataProvider = leaderboardDataProvider;
		}

		public async UniTask LoadDataAsync(SystemLanguageSeverex language)
		{
			GlobalReinitService.AddReinitableEntity(this);
			_currentLanguage = language;

			LeaderboardData = await _leaderboardDataProvider.LoadLeaderboardAsync(_currentLanguage) ??
							  new LeaderBoardDataProgress();
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			await LoadDataAsync(language);
		}

		public async UniTask SaveLeaderboardDataAsync()
		{
			LeaderboardData ??= new LeaderBoardDataProgress();
			await _leaderboardDataProvider.SaveLeaderboardAsync(LeaderboardData, _currentLanguage);
		}
	}
}
