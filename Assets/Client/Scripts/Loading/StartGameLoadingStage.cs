using System;
using System.Threading;
using Client.GameLifecycle.Data;
using Client.Routing;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Routing;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.GameLifecycle.Gameplay.States;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class StartGameLoadingStage : ALoadingStage, IDisposable
	{
		private readonly TutorialDataService _tutorialDataService;
		private readonly AppRouting _appRouting;
		private readonly DeepLinkDataService _deepLinkDataService;
		private readonly GameplayRouting _gameplayRouting;
		private readonly MenuRouting _menuRouting;
		private readonly AppReloadService _appReloadService;
		private readonly TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;
		private readonly ShopDeepLinkService _shopDeepLinkService;

		public override int Priority => LoadingPriorities.StartGame;

		public StartGameLoadingStage(AppRouting appRouting, TutorialDataService tutorialDataService,
									 DeepLinkDataService deepLinkDataService, GameplayRouting gameplayRouting,
									 MenuRouting menuRouting,
									 AppReloadService appReloadService,
									 TutorialOnboardingAnalytics tutorialOnboardingAnalytics,
									 ShopDeepLinkService shopDeepLinkService)
		{
			_tutorialDataService = tutorialDataService;
			_appRouting = appRouting;
			_deepLinkDataService = deepLinkDataService;
			_gameplayRouting = gameplayRouting;
			_menuRouting = menuRouting;
			_appReloadService = appReloadService;
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
			_shopDeepLinkService = shopDeepLinkService;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			_appReloadService.OnAppReInit += EnterToDisposeState;
			_appReloadService.OnAppReloadAfterNewSession += EnterToDisposeState;

			_appReloadService.OnAppReloadAfterNewSession += OpenAnyWindow;
			_menuRouting.AddListenerForReinit();
			_shopDeepLinkService.AddListener();

			OpenAnyWindow();

			return UniTask.CompletedTask;
		}

		private void EnterToDisposeState() =>
			_gameplayRouting.GameStateMachine.Enter(typeof(ADisposeState<>), new DisposeArgs());

		public void Dispose()
		{
			_appReloadService.OnAppReInit -= EnterToDisposeState;
			_appReloadService.OnAppReloadAfterNewSession -= EnterToDisposeState;
			
			_appReloadService.OnAppReloadAfterNewSession -= OpenAnyWindow;
			_shopDeepLinkService.RemoveListener();
		}

		private void OpenAnyWindow()
		{
			if (_deepLinkDataService.IsAnythingToShow(GameConstants.DeepLinks.HELPERS))
			{
				_gameplayRouting.StartGame(false, GameConstants.Analytics.PlacementNames.DeepLink);

				return;
			}

			if (!_tutorialDataService.IsNeededShowGameplayTutorial)
			{
				_appRouting.OpenMainMenu();
			}
			else
			{
				_tutorialOnboardingAnalytics.SendOnboardingTutorialStart();
				_tutorialDataService.OpenTutorialGameplay();
			}

			_shopDeepLinkService.TryOpenPendingShop();
		}
	}
}
