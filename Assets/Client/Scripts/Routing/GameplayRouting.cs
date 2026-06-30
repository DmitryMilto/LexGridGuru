using Client.Analytics;
using Client.DataManger.AppDataProvider;
using Client.GameLifecycle;
using Client.GameLifecycle.Data;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Services;
using Client.Scripts.Windows.Popovers;
using JetBrains.Annotations;
using Severex.Core.Lives;
using Severex.Core.Tools;
using Severex.Core.Windows;
using VContainer;

namespace Client.Routing
{
	[UsedImplicitly]
	public class GameplayRouting
	{
		[Inject] public MainGameplayStateMachine GameStateMachine { get; set; }
		[Inject] public TutorialGameplayStateMachine TutorialGameplayStateMachine { get; set; }
		[Inject] public WindowsManager WindowsManager { get; set; }
		[Inject] public UserDataService UserDataService { get; set; }
		[Inject] public AnalyticsManager AnalyticsManager { get; set; }
		[Inject] public ProgressDataService ProgressDataService { get; set; }
		[Inject] public LivesController LivesController { get; set; }
		[Inject] public NotEnoughLivesWindowOpenService NotEnoughLivesWindowOpenService { get; set; }

		public GameplayRouting(MainGameplayStateMachine gameStateMachine, WindowsManager windowsManager,
							   UserDataService userDataService, LevelsDataProvider levels)
		{
			GameStateMachine = gameStateMachine;
			WindowsManager = windowsManager;
			UserDataService = userDataService;
		}

		public void StartGame(bool isNewGame, string openFrom = null, ForwardedWidgetsProxy widgetsForForward = null)
		{
			if (LivesController.Count == 0)
			{
				NotEnoughLivesWindowOpenService.OpenNotEnoughLivesWindow(openFrom, null,
					StartGameImmediatelyCallback, StartGameImmediatelyCallback,
					widgetsForForward);

				return;
			}

			void StartGameImmediatelyCallback()
			{
				StartGameImmediately(isNewGame, openFrom);
			}

			StartGameImmediately(isNewGame, openFrom);
		}

		private void StartGameImmediately(bool isNewGame, string openFrom = null)
		{
			if (isNewGame) IncreasingCounterForNewGame();

			GameStateMachine.Start(new StartArgs
			{
				LevelIndex = 0,
				OpenFrom = openFrom
			});
		}

		public bool StartTutorialGame(bool isNewGame)
		{
			if (isNewGame) IncreasingCounterForNewGame();

			TutorialGameplayStateMachine.Start(new StartArgs
			{
				OpenFrom = null
			});

			return true;
		}

		private void IncreasingCounterForNewGame()
		{
			DDebug.Log(
				$"[GameplayRouting] IncreasingCounterForNewGame - StartedLevelsCount {UserDataService.StartedLevelsCount.GetValue()}");

			UserDataService.StartedLevelsCount.Add(1);
		}
	}
}
