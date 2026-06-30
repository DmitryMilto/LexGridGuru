using Client.GameLifecycle.AStates;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Tutorials;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.GameLifecycle.Gameplay.Data;
using VContainer;

namespace Client.GameLifecycle
{
	public class PrepareState : ACommonPrepareState
	{
		private ThemesDataService _themesDataService;
		private MainGameplayContext _context;
		private GreenKeyboardLettersTutorial _greenKeyboardLettersTutorial;

		public PrepareState(Scope scope) : base(scope) { }

		protected override ThemeLevel GetLevel() => _themesDataService.GetCurrentThemeLevel();
		protected override string ThemeTitle => _themesDataService.GetCurrentLoadedTheme().Name;
		protected override string ThemeId => _themesDataService.GetCurrentLoadedTheme().Key.ToString();

		[Inject]
		public void Construct(ThemesDataService themesDataService, MainGameplayContext context,
							  GreenKeyboardLettersTutorial greenKeyboardLettersTutorial)
		{
			_themesDataService = themesDataService;
			_context = context;
			_greenKeyboardLettersTutorial = greenKeyboardLettersTutorial;
		}

		protected override UniTask LoadDataAsync(StartArgs payload)
		{
			var result = base.LoadDataAsync(payload);
			SetTutorialConditionsIfRequired();

			return result;
		}

		private void SetTutorialConditionsIfRequired()
		{
			if (UserDataService.GreenKeyboardLettersTutorialCompleted) return;

			var hasResolvedLetterOnLevel =
				CurrentLevelProgressDataService.CurrentLevelProgressData.CompletedLettersIndexes.Count > 0 ||
				HasOpenedSymbolsInQuestionWords(LevelData);

			_greenKeyboardLettersTutorial.SetHasRightLetterOnLevel(hasResolvedLetterOnLevel);
			_greenKeyboardLettersTutorial.SetCompletedWordsCount(LevelData);
			_greenKeyboardLettersTutorial.ResetCompletedWordCondition();
		}

		private static bool HasOpenedSymbolsInQuestionWords(DefaultLevelData levelData)
		{
			if (levelData.QuestionDataList == null) return false;

			foreach (var questionData in levelData.QuestionDataList)
			{
				var lettersData = questionData.WordData.LettersData;
				if (lettersData == null) continue;

				foreach (var letterData in lettersData)
				{
					if (letterData.IsOpened)
						return true;
				}
			}

			return false;
		}
		
		protected override void SetContextData()
		{
			var wasStarted = CurrentLevelProgressDataService.WasProgressCurrentLevel();
			_context.Progress = CurrentLevelProgressDataService.CurrentLevelProgressData;
			_context.Progress.IsFirstStart = !wasStarted;
			_context.Progress.IsInProgress = wasStarted;
		}

		protected override void SetDataAfterPrepareLevelData(StartArgs payload)
		{
			payload.LevelIndex = LevelData.LevelIndexInThemeAnalytics = ProgressDataService.ProgressData.CurrentThemeLevelIndex + 1;
			payload.ThemeName = LevelData.ThemeNameAnalytics = ThemeTitle;
			payload.ThemeId = LevelData.ThemeIdAnalytics = ThemeId;
			payload.LevelId = LevelData.LevelKeyAnalytics = ThemeLevel.Key;
			payload.LevelTotalMode = ProgressDataService.ProgressData.TotalCompletedThemesLevels;
			
			_context.StartArgs = payload;
		}

		protected override GameWindow GetGameWindow() => WindowsManager.GetWindow<GameWindow>();

		protected override void SetLevelStartedAndSave()
		{
			if (CurrentLevelProgressDataService.WasProgressCurrentLevel()) return;

			CurrentLevelProgressDataService.CurrentLevelProgressData.WasStarted = true;
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}
	}
}
