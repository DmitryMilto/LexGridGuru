using Client.GameLifecycle.AStates;
using Client.GameLifecycle.Data;
using Client.Localizations;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Windows;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Tutorials.UI;
using UnityEngine;
using VContainer;

namespace Client.GameLifecycle.Tutorials
{
	public class GameLoopStateTutorial : ACommonGameLoopState
	{
		private TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;
		private TutorialGameplay _gameplay;
		private GameWindow _gameWindow;
		private FactImageService _factImageService;

		private Texture2D _factImageTexture;
		private GameLoopArgs _payload;

		[Inject]
		public void Construct(TutorialGameplay gameplay,
							  FactImageService factImageService,
							  TutorialOnboardingAnalytics tutorialOnboardingAnalytics)
		{
			_gameplay = gameplay;
			_factImageService = factImageService;
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
		}

		public GameLoopStateTutorial(Scope scope) : base(scope) { }
		protected override void InitGameplay(GameLoopArgs payload) => _gameplay.Init(payload);
		protected override ACommonGameplay GetGameplay() => _gameplay;

		protected override void AddListenersForRealtimeUpdateIfLastUpdate()
		{
			// Not required for tutor
		}

		protected override void DoEnter(GameLoopArgs payload)
		{
			GameWindow = payload.GameWindow;
			Level = payload.Level;
			// _gameWindow = payload.
			InitGameplay(payload);

			_factImageService.OnFactImageLoaded += SetTextureAfterLoad;
			_factImageService.GetTutorialFactImageAsync().Forget();

			HandleKeyboardEmptyType(payload.IsKeyboardInitialized);
		}

		private void SetTextureAfterLoad(Texture2D texture) => _factImageTexture = texture;

		protected override void HandleKeyboardEmptyType(bool isKeyboardInitialized)
		{
			if (isKeyboardInitialized)
			{
				BaseDoEnter(_payload);

				return;
			}

			_tutorialOnboardingAnalytics.SendKeyboardShowOnTutorial(AppLocalization.CurrentLanguage);
			base.HandleKeyboardEmptyType(false);

			void UpperBaseDoEnter(KeyboardType type) => BaseDoEnter(_payload);

			KeyboardTypeChangeService.OnChangeKeyboardTypeButtonClicked += UpperBaseDoEnter;
			KeyboardTypeChangeService.OnChangeKeyboardTypeButtonClicked += SendTutorialOnboardingAnalytics;
		}

		private void SendTutorialOnboardingAnalytics(KeyboardType type) =>
			_tutorialOnboardingAnalytics.SendKeyboardActionOnTutorial(type, AppLocalization.CurrentLanguage);

		protected override string GetPlaceForUpdateKeyboardAnalytics() => null;

		protected override WinArgs GetWinArgs()
		{
			var winArgs = base.GetWinArgs();
			winArgs.FactImageTexture = _factImageTexture;
			winArgs.IsTutorial = true;

			return winArgs;
		}

		protected override void TrackLevelStartAnalytics() { }
	}
}
