using Client.Scripts.Analytics.Services;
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
	public class TutorialStepGreenKeyboardSecondLetter : ATutorialStep
	{
		private const int KEYBOARD_ROWS_COUNT_FOR_SMALL_DEVICE = 4;
		private const float SUB_TUTORIAL_POPUP_Y_MULTIPLIER_FOR_SMALL_DEVICE = 0.5f;
		private const int NEXT_TUTORIAL_ANALYTICS_STEP_ID = 5;
		private string DescriptionStep => LockitKey.STEP_3_MODAL_TEXT.Translate();

		private readonly TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;
		private GameplayScrollElement _targetWordElement;
		private WordLetterView _targetLetterView;
		private WordLetterView _nextStepTargetLetterView;
		private char _targetSymbol = LettersMapping.EMPTY_SYMBOL;
		private TutorialLetterButton _tutorialLetterButton;
		private LetterButton _keyboardLetterButton;
		private bool _nextStepAnalyticsSent;

		public TutorialStepGreenKeyboardSecondLetter(TutorialWindow window, TutorialDataService tutorialDataService,
			KeyboardView keyboardView, ThemeLevelProgressData progress, LettersMapping lettersMapping,
			TutorialOnboardingAnalytics tutorialOnboardingAnalytics) : base(window, tutorialDataService, keyboardView, progress, lettersMapping)
		{
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
		}

		public override int AnalyticsStepId => 4;
		public override TutorialType StepType => TutorialType.FirstGameplayGreenKeyboardSecondLetter;
		public override void Initialize()
		{
			IsCompleted = false;
			_targetWordElement = null;
			_targetLetterView = null;
			_nextStepTargetLetterView = null;
			_selectedLetterView = null;
			_targetSymbol = LettersMapping.EMPTY_SYMBOL;
			_tutorialLetterButton = null;
			_keyboardLetterButton = null;
			_nextStepAnalyticsSent = false;
			SetAllWordLettersInteractable(true);
			EnableWholeKeyboardInput();

			ResolveTargetInSecondWord();
			ResolveNextTutorialTargetInSecondWord();
			UpdateSubTutorialPopupPosition();

			_tutorialWindow.SubTutorialPopup.HideAll();
			_tutorialWindow.SubTutorialPopup.SetDescription(DescriptionStep);
		}

		public override async UniTask RunStepAsync()
		{
			await _tutorialWindow.Progress.SetProgressAsync((int)StepType - 1, _tutorialWindow.Canvas.GetCancellationTokenOnDestroy());
			if (_targetWordElement == null || _targetLetterView == null || _targetSymbol == LettersMapping.EMPTY_SYMBOL)
			{
				IsCompleted = true;
				return;
			}

			// Переводим каретку в нужную ячейку второго слова до показа руки на клавиатуре.
			_targetWordElement.WordView.SelectLetter(_targetLetterView.IndexInWord);
			_selectedLetterView = _targetLetterView;

			GetKeyboardButtonsForSymbol(_targetSymbol, out _tutorialLetterButton, out _keyboardLetterButton);

			try
			{
				await RunHintLoopUntilCompletedAsync(
					isCompleted: IsTargetEnteredCorrectly,
					showHintAsync: ShowHintAsync,
					onLoopIteration: TrySendNextStepAnalytics);

				IsCompleted = true;
			}
			finally
			{
				if (_tutorialLetterButton != null)
					_tutorialLetterButton.SetActive(false);

				_tutorialWindow.Finger.DeactivateMoveAnimation();
			}
		}

		public override async UniTask CleanupAsync()
		{
			await HideFinger();
		}
#if RT_DEV && CHEATS
		public override async UniTask CompletedAutoStep_CheatAsync()
		{
			if (_targetWordElement == null || _targetLetterView == null)
				return;

			_targetWordElement.WordView.SelectLetter(_targetLetterView.IndexInWord);
			await SimulateKeyboardInputAsync_Cheat(_targetSymbol);
		}
#endif

		private void ResolveTargetInSecondWord()
		{
			if (_tutorialWindow?.AllScrollElements == null || _tutorialWindow.AllScrollElements.Count < 2)
				return;

			_targetWordElement = _tutorialWindow.AllScrollElements[1];

			var firstWord = GetWordView(0);
			var secondWord = GetWordView(1);

			if (secondWord?.LetterViews == null || secondWord.LetterViews.Count == 0)
				return;

			var lastEnteredInFirstWord = GetLastEnteredBeforeFirstNotEntered(firstWord);
			if (lastEnteredInFirstWord != null)
			{
				var lastEnteredSymbol = _lettersMapping.GetKeyByValue(lastEnteredInFirstWord.Index);
				if (lastEnteredSymbol != LettersMapping.EMPTY_SYMBOL)
				{
					var secondWordTarget = GetTargetLetterBySymbol(secondWord, lastEnteredSymbol);
					if (secondWordTarget != null)
					{
						_targetLetterView = secondWordTarget;
						_targetSymbol = lastEnteredSymbol;

						return;
					}
				}
			}

			if (firstWord?.LetterViews != null)
			{
				foreach (var firstWordLetter in firstWord.LetterViews)
				{
					if (!IsValidLetterCell(firstWordLetter)) continue;
					if (!IsEnteredInProgress(firstWordLetter.ProgressId)) continue;

					var symbol = _lettersMapping.GetKeyByValue(firstWordLetter.Index);
					if (symbol == LettersMapping.EMPTY_SYMBOL) continue;

					var secondWordTarget = GetTargetLetterBySymbol(secondWord, symbol);
					if (secondWordTarget == null) continue;

					_targetLetterView = secondWordTarget;
					_targetSymbol = symbol;

					return;
				}
			}

			var fallbackFirstWordLetter = GetTargetLetterInFirstWord();
			if (fallbackFirstWordLetter != null)
			{
				var fallbackSymbol = _lettersMapping.GetKeyByValue(fallbackFirstWordLetter.Index);
				var fallbackTarget = GetTargetLetterBySymbol(secondWord, fallbackSymbol);

				if (fallbackTarget != null)
				{
					_targetLetterView = fallbackTarget;
					_targetSymbol = fallbackSymbol;

					return;
				}
			}

			foreach (var secondWordLetter in secondWord.LetterViews)
			{
				if (!IsValidLetterCell(secondWordLetter)) continue;
				if (IsEnteredInProgress(secondWordLetter.ProgressId)) continue;

				var symbol = _lettersMapping.GetKeyByValue(secondWordLetter.Index);
				if (symbol == LettersMapping.EMPTY_SYMBOL) continue;

				_targetLetterView = secondWordLetter;
				_targetSymbol = symbol;

				return;
			}
		}

		private WordLetterView GetTargetLetterBySymbol(WordView wordView, char symbol)
		{
			if (wordView?.LetterViews == null || wordView.LetterViews.Count == 0)
				return null;

			foreach (var letterView in wordView.LetterViews)
			{
				if (!IsValidLetterCell(letterView)) continue;
				if (IsEnteredInProgress(letterView.ProgressId)) continue;

				var letterSymbol = _lettersMapping.GetKeyByValue(letterView.Index);
				if (letterSymbol == LettersMapping.EMPTY_SYMBOL) continue;
				if (!KeyboardData.AreSymbolsEqual(char.ToUpperInvariant(letterSymbol), char.ToUpperInvariant(symbol)))
					continue;

				return letterView;
			}

			return null;
		}

		private WordLetterView GetLastEnteredBeforeFirstNotEntered(WordView wordView)
		{
			if (wordView?.LetterViews == null || wordView.LetterViews.Count == 0)
				return null;

			WordLetterView lastEntered = null;

			foreach (var letterView in wordView.LetterViews)
			{
				if (!IsValidLetterCell(letterView)) continue;

				if (IsEnteredInProgress(letterView.ProgressId))
				{
					lastEntered = letterView;
					continue;
				}

				return lastEntered;
			}

			return lastEntered;
		}

		private void ResolveNextTutorialTargetInSecondWord()
		{
			var secondWord = GetWordView(1);

			if (secondWord?.LetterViews == null || secondWord.LetterViews.Count == 0)
				return;

			foreach (var letterView in secondWord.LetterViews)
			{
				if (!IsValidLetterCell(letterView)) continue;
				if (_targetLetterView != null && letterView.ProgressId == _targetLetterView.ProgressId) continue;
				if (IsEnteredInProgress(letterView.ProgressId)) continue;

				_nextStepTargetLetterView = letterView;

				return;
			}
		}

		private bool IsTargetEnteredCorrectly()
		{
			if (_targetLetterView == null) return false;
			if (_themeLevelProgressData == null) return false;

			if (_themeLevelProgressData.CompletedLettersIndexes.Contains(_targetLetterView.ProgressId))
				return true;

			if (!_themeLevelProgressData.FilledLetters.TryGetValue(_targetLetterView.ProgressId, out var inputSymbol))
				return false;

			if (string.IsNullOrEmpty(inputSymbol))
				return false;

			return KeyboardData.AreSymbolsEqual(char.ToUpperInvariant(inputSymbol[0]),
				char.ToUpperInvariant(_targetSymbol));
		}

		private async UniTask ShowHintAsync()
		{
			await ShowHintForTargetLetterAsync(_selectedLetterView, _targetLetterView, _tutorialLetterButton,
				_keyboardLetterButton);
		}

		private void TrySendNextStepAnalytics()
		{
			if (_nextStepAnalyticsSent) return;
			if (_nextStepTargetLetterView == null) return;
			if (_targetLetterView != null &&
				_themeLevelProgressData.CompletedLettersIndexes.Contains(_targetLetterView.ProgressId))
				return;

			if (!_themeLevelProgressData.CompletedLettersIndexes.Contains(_nextStepTargetLetterView.ProgressId))
				return;

			_tutorialOnboardingAnalytics.SendOnboardingTutorialStepFinished(NEXT_TUTORIAL_ANALYTICS_STEP_ID);
			_nextStepAnalyticsSent = true;
		}

		private void UpdateSubTutorialPopupPosition()
		{
			if (_tutorialWindow?.SubTutorialPopup == null)
				return;

			var hasFourKeyboardRows =
				_keyboardView?.KeyboardRowsForTutorial?.Count == KEYBOARD_ROWS_COUNT_FOR_SMALL_DEVICE;

			if (hasFourKeyboardRows)
			{
				_tutorialWindow.SubTutorialPopup
							   .SetAnchoredPositionYFromDefault(SUB_TUTORIAL_POPUP_Y_MULTIPLIER_FOR_SMALL_DEVICE);
			}
			else
			{
				_tutorialWindow.SubTutorialPopup.RestoreDefaultAnchoredPositionY();
			}
		}
	}
}
