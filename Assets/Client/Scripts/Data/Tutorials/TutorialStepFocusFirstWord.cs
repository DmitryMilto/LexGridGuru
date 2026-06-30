using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Windows;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;

namespace Client.Scripts.Data.Tutorials
{
	public class TutorialStepFocusFirstWord : ATutorialStep
	{
		private WordLetterView _targetLetterView;
		private bool _targetClicked;

		public TutorialStepFocusFirstWord(TutorialWindow window, TutorialDataService tutorialDataService, KeyboardView keyboardView, ThemeLevelProgressData progress, LettersMapping lettersMapping) : base(window, tutorialDataService, keyboardView, progress, lettersMapping)
		{
		}

		public override int AnalyticsStepId => 2;
		public override TutorialType StepType => TutorialType.FirstGameplayFocusFirstWord;

		public override void Initialize()
		{
			IsCompleted = false;
			_targetClicked = false;
			_targetLetterView = GetTargetLetterInFirstWord();
			SetOnlyOneWordLetterInteractable(_targetLetterView);

			_tutorialWindow.SubTutorialPopup.HideAll();
			_tutorialWindow.SubTutorialPopup.SetDescription(LockitKey.CHOOSE_A_CELL.Translate());
		}

		public override async UniTask RunStepAsync()
		{
			await _tutorialWindow.Progress.SetProgressAsync((int)StepType - 1, _tutorialWindow.Canvas.GetCancellationTokenOnDestroy());
			if (_targetLetterView == null)
			{
				IsCompleted = true;
				return;
			}
			
			_tutorialWindow.OnLetterSelected += OnLetterSelected;

			try
			{
				await ShowFingerForWord(_targetLetterView.transform.position);
				await UniTask.WaitUntil(() => _targetClicked, cancellationToken: _tutorialWindow.Canvas.GetCancellationTokenOnDestroy());
				IsCompleted = true;
			}
			finally
			{
				_tutorialWindow.OnLetterSelected -= OnLetterSelected;
				_tutorialWindow.Finger.DeactivateMoveAnimation();
			}
		}

		public override async UniTask CleanupAsync()
		{
			SetAllWordLettersInteractable(false);
			await HideFinger();
		}

		private void OnLetterSelected(WordLetterView letterView)
		{
			if (_targetLetterView == null || letterView == null) return;
			_targetClicked = letterView.ProgressId == _targetLetterView.ProgressId;
		}
		
#if RT_DEV && CHEATS
		public override async UniTask CompletedAutoStep_CheatAsync()
		{
			await UniTask.Yield();

			if (_targetLetterView == null || _tutorialWindow?.AllScrollElements is not { Count: > 0 })
				return;

			_tutorialWindow.InitSelectElement(_tutorialWindow.AllScrollElements[0], _targetLetterView.IndexInWord);
		}
#endif
	}
}
