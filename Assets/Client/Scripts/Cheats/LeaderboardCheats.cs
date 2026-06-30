#if CHEATS
using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;
using Severex.Cheats;

namespace Client.Cheats
{
	[UsedImplicitly]
	public class LeaderboardCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly LeaderboardDataService _leaderboardDataService;

		private const string NAME_TAB = "Leaderboard";

		public LeaderboardCheats(CheatsWindowController cheatsWindowController, LeaderboardDataService leaderboardDataService)
		{
			_leaderboardDataService = leaderboardDataService;
			_cheatsWindowController = cheatsWindowController;
		}

		public void Build()
		{
			InitCheats();
		}

		private void InitCheats()
		{
			var s = _cheatsWindowController.GetSection("Progress", NAME_TAB);

			s.AddButton("+1 progress", _leaderboardDataService.CompletedTheme_Cheat);
			s.AddLineBreaker();
			s.AddButtonInt("+N", _leaderboardDataService.CompleteSeveralTopics_Cheat);
			s.AddLineBreaker();
			s.AddButton("Reset", _leaderboardDataService.Reset_Cheat);
		}
	}
}
#endif
