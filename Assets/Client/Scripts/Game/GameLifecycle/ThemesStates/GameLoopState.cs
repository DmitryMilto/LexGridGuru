using Client.GameLifecycle.AStates;
using Client.GameLifecycle.Data;
using Client.Gameplay;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Gameplay;
#if RT_DEV && CHEATS
using Client.Scripts.Tools;
#endif
using Modules.Tutorial;
using Severex.Core.GameLifecycle.Gameplay.Data;
using UnityEngine;
using VContainer;
using Screen = Severex.Core.Screen.Screen;

namespace Client.GameLifecycle
{
	public class GameLoopState : ACommonGameLoopState
	{
		private MainGameplay _gameplay;
		private TutorialModule _tutorialModule;
		private Texture2D _factImageTexture;
		private FactImageService _factImageService;
		private ShopService _shopService;
		private ThemesDataService _themesDataService;

		[Inject]
		public void Construct(MainGameplay gameplay, TutorialModule tutorialModule, FactImageService factImageService,
							  ShopService shopService, ThemesDataService themesDataService)
		{
			_gameplay = gameplay;
			_tutorialModule = tutorialModule;
			_factImageService = factImageService;
			_shopService = shopService;
			_themesDataService = themesDataService;
		}

		public GameLoopState(Scope scope) : base(scope) { }

		protected override void InitGameplay(GameLoopArgs payload) => _gameplay.Init(payload);
		protected override ACommonGameplay GetGameplay() => _gameplay;

		protected override void AddListenersForRealtimeUpdateIfLastUpdate()
		{
			_themesDataService.OnSolutionWasChangedInProcess += HandleSolutionUpdate;
			_themesDataService.OnQuestionWasChangedInProcess += HandleQuestionsUpdate;
		}

		protected override void DoEnter(GameLoopArgs payload)
		{
			base.DoEnter(payload);
			var isNeedLoad = Screen.IsTablet() ? Level.HasFactTabImg : Level.HasFactImg;

			CheckTutorial(payload.IsKeyboardInitialized);

			if (!isNeedLoad) return;

			_factImageService.OnFactImageLoaded += SetTextureAfterLoad;

			_factImageService.GetFactImageAsync(Level.Key).Forget();
		}

		private void CheckTutorial(bool isKeyboardInitialized)
		{
#if RT_DEV && CHEATS
			if (DevScreenshots.IsScreenshotSessionActive)
				return;
#endif

			if (isKeyboardInitialized)
			{
				_tutorialModule.CheckTutorials();

				return;
			}

			var keyboardTypePopup = WindowsManager.GetWindow<SetKeyboardTypePopup>();

			if (keyboardTypePopup == null)
			{
				_tutorialModule.CheckTutorials();

				return;
			}

			keyboardTypePopup.OnDestroyed += _tutorialModule.CheckTutorials;
		}

		protected override void DoExit()
		{
			base.DoExit();
			_factImageService.OnFactImageLoaded -= SetTextureAfterLoad;
			_factImageService.CancelLoading();
		}

		private void SetTextureAfterLoad(Texture2D texture) => _factImageTexture = texture;

		protected override WinArgs GetWinArgs()
		{
			var winArgs = base.GetWinArgs();
			winArgs.FactImageTexture = _factImageTexture;

			return winArgs;
		}

		protected override void HandleListenersOnWinBeforeAnimation()
		{
			base.HandleListenersOnWinBeforeAnimation();
			_themesDataService.OnQuestionWasChangedInProcess -= HandleQuestionsUpdate;
			_themesDataService.OnSolutionWasChangedInProcess -= HandleSolutionUpdate;
		}
	}
}
