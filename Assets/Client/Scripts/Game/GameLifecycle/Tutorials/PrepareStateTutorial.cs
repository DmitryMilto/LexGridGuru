using System;
using System.Linq;
using Client.GameLifecycle.AStates;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Windows;
using Client.Windows;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.GameLifecycle.Gameplay.States;
using VContainer;

namespace Client.GameLifecycle.Tutorials
{
	public class PrepareStateTutorial : ACommonPrepareState
	{
		[Inject] private TutorialDataService _tutorialDataService;
		[Inject] private TutorialGameplayContext _context;

		protected override string ThemeId => string.Empty; // Don't required
		protected override ThemeLevel GetLevel() => _tutorialDataService.GetCurrentTutorialLevel();
		protected override float SolutionSpaceWidth => 1f;
		protected override int CountOfSymbolsInRow => GetBalancedSplitLength(ThemeLevel.Solution);

		public PrepareStateTutorial(Scope scope) : base(scope) { }

		protected override void SetContextData()
		{
			var wasStarted = CurrentLevelProgressDataService.WasProgressCurrentLevel();
			_context.Progress = CurrentLevelProgressDataService.CurrentLevelProgressData;
			_context.Progress.IsFirstStart = !wasStarted;
			_context.Progress.IsInProgress = wasStarted;
		}

		protected override void SetDataAfterPrepareLevelData(StartArgs payload)
		{
			EnsureInitialTutorialSelection();

			payload.LevelIndex = LevelData.LevelIndexInThemeAnalytics =
									 ProgressDataService.ProgressData.CurrentThemeLevelIndex + 1;

			payload.ThemeName = LevelData.ThemeNameAnalytics = ThemeTitle;
			payload.ThemeId = LevelData.ThemeIdAnalytics = ThemeId;
			payload.LevelId = LevelData.LevelKeyAnalytics = ThemeLevel.Key;
			payload.LevelTotalMode = ProgressDataService.ProgressData.TotalCompletedThemesLevels;
			
			_context.StartArgs = payload;
		}

		protected override void OpenGameWindow(StartArgs payload)
		{
			var gameWindow = GetGameWindow();

			gameWindow.Initialize(ThemeLevel, LevelData, CountOfLetters, ThemeFontSize,
				false);

			var isKeyboardInitialized = TryToInitKeyboard(gameWindow.KeyboardView);

			WindowsManager.ReplaceCurrent(gameWindow).OnComplete(() =>
				Scope.StateMachine.Enter(typeof(AGameLoopState<>), new GameLoopArgs()
				{
					Level = ThemeLevel,
					LettersMapping = LettersMapping,
					ScrollWords = ScrollWords,
					PhraseWords = PhraseWords,
					LevelData = LevelData,
					IsKeyboardInitialized = isKeyboardInitialized,
					GameWindow = gameWindow
				}));
		}

		protected override GameWindow GetGameWindow() => WindowsManager.GetWindow<TutorialWindow>();

		protected override void SetLevelStartedAndSave()
		{
			if (CurrentLevelProgressDataService.WasProgressCurrentLevel()) return;

			CurrentLevelProgressDataService.CurrentLevelProgressData.WasStarted = true;
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}

		protected override FontSize ThemeFontSize => 0;
		protected override string ThemeTitle => String.Empty;

		private void EnsureInitialTutorialSelection()
		{
			if (_tutorialDataService.GetCurrentTutorialStepType() != TutorialType.FirstGameplayNumbersLetters)
				return;

			var progress = CurrentLevelProgressDataService.CurrentLevelProgressData;

			if (progress.HasProgress)
				return;

			if (LevelData.QuestionDataList.Count == 0)
				return;

			var firstWordData = LevelData.QuestionDataList[0].WordData;

			if (firstWordData.LettersData.Count == 0)
				return;

			for (var i = 0; i < firstWordData.LettersData.Count; i++)
			{
				var letterData = firstWordData.LettersData[i];

				if (letterData.Index <= 0 || letterData.ProgressId < 0 || letterData.IsOpened)
					continue;

				progress.WordIndex = firstWordData.WordIndex;
				progress.CaretLetterIndexInWord = i;

				return;
			}
		}

		private int GetBalancedSplitLength(string text)
		{
			var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			if (words.Length <= 1)
				return text.Length;

			var minLongest = int.MaxValue;

			for (var i = 1; i < words.Length; i++)
			{
				var leftLen = string.Join(" ", words.Take(i)).Length;
				var rightLen = string.Join(" ", words.Skip(i)).Length;

				var longest = Math.Max(leftLen, rightLen);

				if (longest < minLongest)
					minLongest = longest;
			}

			return minLongest;
		}
	}
}
