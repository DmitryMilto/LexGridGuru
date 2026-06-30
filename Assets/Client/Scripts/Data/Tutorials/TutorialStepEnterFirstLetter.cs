using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Windows;
using Client.UI.Tutorial;
using ClientMigration.Scripts;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;

namespace Client.Scripts.Data.Tutorials
{
	public class TutorialStepEnterFirstLetter : ATutorialStep
	{
		private WordLetterView _targetLetterView;
		private char _targetSymbol = LettersMapping.EMPTY_SYMBOL;

		public TutorialStepEnterFirstLetter(TutorialWindow window, TutorialDataService tutorialDataService,
											KeyboardView keyboardView, ThemeLevelProgressData progress,
											LettersMapping lettersMapping) : base(window, tutorialDataService,
			keyboardView, progress, lettersMapping) { }

		public override int AnalyticsStepId => 3;
		public override TutorialType StepType => TutorialType.FirstGameplayEnterFirstLetter;

		public override void Initialize()
		{
			IsCompleted = false;
			_targetLetterView = GetTargetLetterInFirstWord();

			_targetSymbol = _targetLetterView == null
								? LettersMapping.EMPTY_SYMBOL
								: _lettersMapping.GetKeyByValue(_targetLetterView.Index);
			
			_tutorialWindow.SubTutorialPopup.HideAll();
			_tutorialWindow.SubTutorialPopup.SetDescription(LockitKey.CHOOSE_A_LETTER.Translate());
		}

		public override async UniTask RunStepAsync()
		{
			await _tutorialWindow.Progress.SetProgressAsync((int)StepType - 1, _tutorialWindow.Canvas.GetCancellationTokenOnDestroy());
			if (_targetLetterView == null || _targetSymbol == LettersMapping.EMPTY_SYMBOL)
			{
				IsCompleted = true;

				return;
			}
			DDebug.Log($"[TutorialStep_{AnalyticsStepId}] Entering {_targetSymbol}");

			SelectTargetLetter(_targetLetterView);

			GetKeyboardButtonsForSymbol(_targetSymbol, out var tutorialLetterButton, out var keyboardLetterButton);
			var pointerUp = false;

			try
			{
				if (keyboardLetterButton != null)
				{
					keyboardLetterButton.PointerUp += OnPointerUp;
				}

				if (tutorialLetterButton != null)
				{
					tutorialLetterButton.SetActive(true);
					await ShowFingerForWord(tutorialLetterButton.GetPositionFrame());
				}
				else if (keyboardLetterButton != null)
				{
					await ShowFingerForWord(keyboardLetterButton.transform.position);
				}
				else
				{
					await ShowFingerForWord(_keyboardView.transform.position);
				}

				await UniTask.WaitUntil(() => pointerUp && IsEnteredInProgress(_targetLetterView.ProgressId),
					cancellationToken: _tutorialWindow.Canvas.GetCancellationTokenOnDestroy());

				IsCompleted = true;
			}
			finally
			{
				if (keyboardLetterButton != null)
				{
					keyboardLetterButton.PointerUp -= OnPointerUp;
				}

				if (tutorialLetterButton != null)
				{
					tutorialLetterButton.SetActive(false);
				}

				_tutorialWindow.Finger.DeactivateMoveAnimation();
			}

			return;

			void OnPointerUp(string symbol)
			{
				if (string.IsNullOrEmpty(symbol)) return;
				if (!KeyboardData.AreSymbolsEqual(char.ToUpperInvariant(symbol[0]),
						char.ToUpperInvariant(_targetSymbol)))
					return;
				pointerUp = true;
			}
		}

		public override async UniTask CleanupAsync()
		{
			await HideFinger();
		}
		
#if RT_DEV && CHEATS
		public override async UniTask CompletedAutoStep_CheatAsync()
		{
			if (_targetLetterView == null)
				return;

			SelectTargetLetter(_targetLetterView);

			await SimulateKeyboardInputAsync_Cheat(_targetSymbol);
		}
#endif
	}
}
