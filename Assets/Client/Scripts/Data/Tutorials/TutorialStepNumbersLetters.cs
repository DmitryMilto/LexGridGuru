using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Windows;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using Severex.Core.Audio;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;

namespace Client.Scripts.Data.Tutorials
{
	public class TutorialStepNumbersLetters : ATutorialStep
	{
		private readonly AudioManager _audioManager;

		public TutorialStepNumbersLetters(TutorialWindow window, TutorialDataService tutorialDataService,
										  KeyboardView keyboardView, ThemeLevelProgressData progress,
										  LettersMapping lettersMapping, AudioManager audioManager) : base(window,
			tutorialDataService,
			keyboardView, progress, lettersMapping)
		{
			_audioManager = audioManager;
		}

		public override int AnalyticsStepId => 1;
		public override TutorialType StepType => TutorialType.FirstGameplayNumbersLetters;

		private bool _hasClickButton = false;

		public override void Initialize()
		{
			IsCompleted = false;

			var textForStep = LockitKey.GREEN_LETTERS_TUTOR_SLIDE_1.Translate();
			var (example, number) = GetFirstLetterWithNumberFromProgress();
			_tutorialWindow.HighlightAllLetterWithIndex(number);
			var result = textForStep.Replace("{0}", "");
			_tutorialWindow.SubTutorialPopup.SetDescription(result);
			_tutorialWindow.SubTutorialPopup.SetLetterAndNumber(example, number);
			_tutorialWindow.ContinueButton.gameObject.SetActive(true);
			_tutorialWindow.Progress.gameObject.SetActive(false);
		}

		private (string, int) GetFirstLetterWithNumberFromProgress()
		{
			var letterView = GetTargetLetterInFirstWord();
			if (letterView == null) return (string.Empty, int.MaxValue);

			var symbol = _lettersMapping.GetKeyByValue(letterView.Index);
			if (symbol == LettersMapping.EMPTY_SYMBOL) return (string.Empty, int.MaxValue);

			return (symbol.ToString(), letterView.Index);
		}

		public override async UniTask RunStepAsync()
		{
			_tutorialWindow.ContinueButton.onClick.AddListener(OnClickButton);

			try
			{
				await UniTask.WaitUntil(() => _hasClickButton,
					cancellationToken: _tutorialWindow.Canvas.GetCancellationTokenOnDestroy());

				_hasClickButton = false;
				_tutorialWindow.Progress.gameObject.SetActive(true);
				IsCompleted = true;
			}
			finally
			{
				_tutorialWindow.ContinueButton.onClick.RemoveListener(OnClickButton);
			}
		}

		private void OnClickButton()
		{
			_audioManager.Sfx.Play(AudioKeys.click);
			_hasClickButton = true;
		}

		public override async UniTask CleanupAsync()
		{
			_tutorialWindow.SubTutorialPopup.HideAll();
			_tutorialWindow.ContinueButton.gameObject.SetActive(false);
		}
#if RT_DEV && CHEATS
		public override async UniTask CompletedAutoStep_CheatAsync()
		{
			await UniTask.Yield();
			_tutorialWindow.ContinueButton.onClick.Invoke();
		}
#endif
	}
}
