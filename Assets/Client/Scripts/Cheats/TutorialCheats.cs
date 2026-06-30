#if CHEATS
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Cysharp.Threading.Tasks;
using Severex.Cheats;

namespace Client.Cheats
{
	public class TutorialCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly TutorialDataService _tutorialDataService;
		private readonly TutorialGameplay _tutorialGameplay;

		private const string NAME_TAB = "Tutorial";

		public TutorialCheats(CheatsWindowController cheatsWindowController, TutorialDataService tutorialDataService,
							  TutorialGameplay tutorialGameplay)
		{
			_cheatsWindowController = cheatsWindowController;
			_tutorialDataService = tutorialDataService;
			_tutorialGameplay = tutorialGameplay;
		}

		public void Build()
		{
			InitCheats();
			InitTutorialCompletedStep();
		}

		private void InitCheats()
		{
			const string header = "Controller";
			var section = _cheatsWindowController.GetSection(header, NAME_TAB);

			section.AddToggle("Completed", _tutorialDataService.SetCompletedTutorial_Cheat);
		}

		private void InitTutorialCompletedStep()
		{
			const string header = "Completed Step";
			var section = _cheatsWindowController.GetSection(header, NAME_TAB);

			section.AddLabel("Completed Step");

			section.AddButton("One", () => _tutorialGameplay.CompletedAutoStep_Cheat(2),
				isEnabled: () => !_tutorialGameplay.IsCompletedStep_Cheat(2),
				closeAfterClick: true);

			section.AddButton("Two", () => _tutorialGameplay.CompletedAutoStep_Cheat(3),
				isEnabled: () => !_tutorialGameplay.IsCompletedStep_Cheat(3),
				closeAfterClick: true);

			section.AddButton("Three", () => _tutorialGameplay.CompletedAutoStep_Cheat(4),
				isEnabled: () => !_tutorialGameplay.IsCompletedStep_Cheat(4),
				closeAfterClick: true);

			section.AddButton("Four", () => _tutorialGameplay.CompletedAutoStep_Cheat(5),
				isEnabled: () => !_tutorialGameplay.IsCompletedStep_Cheat(5),
				closeAfterClick: true);

			section.AddButton("All", () => _tutorialGameplay.CompletedAllAutoStep_CheatAsync().Forget(),
				isEnabled: () => !_tutorialGameplay.IsCompletedAllStep_Cheat(),
				closeAfterClick: true);

			section.AddButton("Skip", _tutorialGameplay.CheatCompleteTutorial);
		}
	}
}
#endif
