using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Routing;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Windows;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;
using Severex.Core.Audio;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.GameLifecycle.Gameplay.States;
using Severex.Core.UI.Windows;
using Severex.Core.Windows;
using VContainer;

namespace Client.GameLifecycle.AStates
{
	public abstract class ACommonGameLoopState : AGameLoopState<GameLoopArgs>
	{
		protected ThemeLevel Level;
		private AppRouting _appRouting;
		protected WindowsManager WindowsManager;
		private CurrentLevelProgressDataService _currentLevelProgressDataService;
		protected KeyboardTypeChangeService KeyboardTypeChangeService;
		protected GameplayProgressionAnalytics _gameplayProgressionAnalytics;
		private bool _isNineOrMoreSymbolsInAnswer;
		protected AudioManager _audioManager;

		protected GameWindow GameWindow { get; set; }
		private KeyboardView KeyboardView => GameWindow.KeyboardView;

		public ACommonGameLoopState(Scope scope) : base(scope) { }

		protected abstract void InitGameplay(GameLoopArgs payload);
		protected abstract ACommonGameplay GetGameplay();
		protected abstract void AddListenersForRealtimeUpdateIfLastUpdate();

		[Inject]
		public void Construct(AppRouting appRouting, WindowsManager windowsManager,
							  CurrentLevelProgressDataService currentLevelProgressDataService,
							  KeyboardTypeChangeService keyboardTypeChangeService,
							  GameplayProgressionAnalytics gameplayProgressionAnalytics,
							  AudioManager audioManager)

		{
			_appRouting = appRouting;
			WindowsManager = windowsManager;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			KeyboardTypeChangeService = keyboardTypeChangeService;
			_gameplayProgressionAnalytics = gameplayProgressionAnalytics;
			_audioManager = audioManager;
		}

		protected override void DoEnter(GameLoopArgs payload)
		{
			GameWindow = payload.GameWindow;
			Level = payload.Level;
			_isNineOrMoreSymbolsInAnswer = payload.LevelData.IsNineOrMoreSymbolsInAnswer;
			InitGameplay(payload);

			HandleKeyboardEmptyType(payload.IsKeyboardInitialized);

			BaseDoEnter(payload);
			AddListenersForRealtimeUpdateIfLastUpdate();
			GetGameplay().Win += HandleListenersOnWinBeforeAnimation;
		}

		protected virtual void HandleListenersOnWinBeforeAnimation()
		{
			GetGameplay().Win -= HandleListenersOnWinBeforeAnimation;
		}

		protected void BaseDoEnter(GameLoopArgs payload) => base.DoEnter(payload);

		protected virtual void HandleKeyboardEmptyType(bool isKeyboardInitialized)
		{
			if (isKeyboardInitialized) return;

			KeyboardTypeChangeService.OpenChangeKeyboardTypePopup(GetPlaceForUpdateKeyboardAnalytics());

			void InitKeyboardAfterCheckType(KeyboardType keyboardType)
			{
				KeyboardTypeChangeService.InitKeyboard(KeyboardView, keyboardType);
				KeyboardTypeChangeService.RemoveListeners();
			}

			void EnableKeyboard(KeyboardType type) => KeyboardView.gameObject.SetActive(true);

			KeyboardTypeChangeService.OnChangeKeyboardTypeButtonClicked += EnableKeyboard;
			KeyboardTypeChangeService.OnChangeKeyboardTypeButtonClicked += InitKeyboardAfterCheckType;
		}

		protected override void OnWin()
		{
			var winArgs = GetWinArgs();

			PlayAnimationAndGoToWinScreenAsync(winArgs).Forget();
		}

		protected virtual WinArgs GetWinArgs()
		{
			return new WinArgs
			{
				Level = Level,
				GameWindow = GameWindow,
				IsNineOrMoreSymbolsInAnswer = _isNineOrMoreSymbolsInAnswer,
			};
		}

		protected void HandleQuestionsUpdate(RepeatedField<ThemeLevelWord> newWords)
		{
			for (var i = 0; i < Level.Words.Count; i++)
			{
				Level.Words[i].Question = newWords[i].Question;
			}

			GetGameplay().UpdateQuestionsInGameplay(newWords);
		}

		protected void HandleSolutionUpdate(string obj)
		{
			GetGameplay().ResetProgress();
			WindowsManager.CloseFast(GameWindow);

			Scope.StateMachine.Enter(typeof(APrepareState<>), new StartArgs()
			{
				IsForceNewGame = true,
			});
		}

		protected async UniTaskVoid PlayAnimationAndGoToWinScreenAsync(WinArgs winArgs)
		{
			_audioManager?.Sfx.Play(AudioKeys.win);
			await GameWindow.PlayConfettiAnimationAsync();
			await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: GameWindow.GetCancellationTokenOnDestroy());
			Scope.StateMachine.Enter(typeof(AWinState<>), winArgs);
		}

		protected override void OnLose()
		{
			Scope.StateMachine.Enter(typeof(ALoseState<>), new LoseArgs());
		}

		protected override void OnExit()
		{
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			WindowsManager.Close<BaseGameWindow>();
			_appRouting.OpenMainMenu();
			Scope.StateMachine.Enter(typeof(ADisposeState<>), new DisposeArgs());
		}

#region Analytics

		protected virtual string GetPlaceForUpdateKeyboardAnalytics() => "game_screen";

		protected override void SendStartGameAnalytics()
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>
			{
				{ "level_total_mode", startArgs.LevelTotalMode }
			};

			ProgressionAnalytics.SendStartGame(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

		protected override void SendRestartGameAnalytics()
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>()
			{
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "try", Scope.Context.LevelProgressData.TryCount },
				{ "reason", Scope.Context.LevelProgressData.RestartReason }
			};

			ProgressionAnalytics.SendRestartGame(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

		protected override void SendContinueGameAnalytics()
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>()
			{
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "try", Scope.Context.LevelProgressData.TryCount },
				{ "time_spent", Scope.Context.LevelProgressData.TimeSpent },
			};

			ProgressionAnalytics.SendContinueGame(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

#endregion
	}
}
