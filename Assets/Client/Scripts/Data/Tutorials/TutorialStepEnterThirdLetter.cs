using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Windows;
using Client.UI.Tutorial;
using ClientMigration.Scripts;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;

namespace Client.Scripts.Data.Tutorials
{
	public class TutorialStepEnterThirdLetter : ATutorialStep
	{
		private string DescriptionStep => LockitKey.STEP_4_MODAL_TEXT.Translate();
		private WordLetterView _targetLetterView;
		private char _targetSymbol = LettersMapping.EMPTY_SYMBOL;
		private TutorialLetterButton _tutorialLetterButton;
		private LetterButton _keyboardLetterButton;

		public TutorialStepEnterThirdLetter(TutorialWindow window, TutorialDataService tutorialDataService,
											KeyboardView keyboardView, ThemeLevelProgressData progress,
											LettersMapping lettersMapping) : base(window, tutorialDataService,
			keyboardView, progress, lettersMapping) { }

		public override int AnalyticsStepId => 5;
		public override TutorialType StepType => TutorialType.FirstGameplayEnterThirdLetter;

		public override void Initialize()
		{
			IsCompleted = false;
			SetAllWordLettersInteractable(true);
			_targetLetterView = ResolveTargetLetter();

			_targetSymbol = _targetLetterView == null
								? LettersMapping.EMPTY_SYMBOL
								: _lettersMapping.GetKeyByValue(_targetLetterView.Index);

			_selectedLetterView = _targetLetterView;
			_tutorialLetterButton = null;
			_keyboardLetterButton = null;

			_tutorialWindow.SubTutorialPopup.RestoreDefaultAnchoredPositionY();
			_tutorialWindow.SubTutorialPopup.HideAll();
			_tutorialWindow.SubTutorialPopup.SetDescription(DescriptionStep);
		}

		public override async UniTask RunStepAsync()
		{
			if (_targetLetterView == null || _targetSymbol == LettersMapping.EMPTY_SYMBOL)
			{
				IsCompleted = true;

				return;
			}

			SelectTargetLetter(_targetLetterView);
			_selectedLetterView = _targetLetterView;
			EnableWholeKeyboardInput();

			GetKeyboardButtonsForSymbol(_targetSymbol, out _tutorialLetterButton, out _keyboardLetterButton);

			try
			{
				await RunHintLoopUntilCompletedAsync(
					isCompleted: IsTargetCompleted,
					showHintAsync: ShowHintAsync);

				IsCompleted = true;

				await _tutorialWindow.Progress.SetCompletedProgress(
					_tutorialWindow.Canvas.GetCancellationTokenOnDestroy());
			}
			finally
			{
				_tutorialWindow.Finger.DeactivateMoveAnimation();
			}
		}

		public override async UniTask CleanupAsync()
		{
			if (_tutorialLetterButton != null)
				_tutorialLetterButton.SetActive(false);

			_tutorialWindow.Finger.DeactivateMoveAnimation();
			await HideFinger();
		}
#if RT_DEV && CHEATS
		public override async UniTask CompletedAutoStep_CheatAsync()
		{
			if (_targetLetterView == null)
				return;

			SelectTargetLetter(_targetLetterView);
			_selectedLetterView = _targetLetterView;
			await SimulateKeyboardInputAsync_Cheat(_targetSymbol);
		}
#endif

		private WordLetterView ResolveTargetLetter()
		{
			var activeWord = GetWordView(_themeLevelProgressData.WordIndex);

			if (activeWord?.LetterViews == null || activeWord.LetterViews.Count == 0)
				activeWord = GetWordView(1);

			if (activeWord?.LetterViews == null || activeWord.LetterViews.Count == 0)
				return null;

			foreach (var letterView in activeWord.LetterViews)
			{
				if (!IsValidLetterCell(letterView)) continue;
				if (letterView.IndexInWord != _themeLevelProgressData.CaretLetterIndexInWord) continue;

				if (IsEnteredInProgress(letterView.ProgressId)) break;

				return letterView;
			}

			var notEnteredCount = 0;

			foreach (var letterView in activeWord.LetterViews)
			{
				if (!IsValidLetterCell(letterView)) continue;
				if (IsEnteredInProgress(letterView.ProgressId)) continue;

				notEnteredCount++;

				if (notEnteredCount == 1) return letterView;
			}

			return null;
		}

		private bool IsTargetCompleted()
		{
			if (_targetLetterView == null) return false;
			if (_themeLevelProgressData?.CompletedLettersIndexes == null) return false;

			return _themeLevelProgressData.CompletedLettersIndexes.Contains(_targetLetterView.ProgressId);
		}

		private async UniTask ShowHintAsync()
		{
			await ShowHintForTargetLetterAsync(_selectedLetterView, _targetLetterView, _tutorialLetterButton,
				_keyboardLetterButton);
		}
	}
}
