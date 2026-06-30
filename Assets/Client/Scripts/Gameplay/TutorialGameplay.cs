using System;
using System.Collections.Generic;
using System.Linq;
using Client.GameLifecycle.Data;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data.Tutorials;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Windows;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Audio;
using Severex.Core.Tools;
using Severex.Tutorials.UI;
using UnityEngine;
using VContainer;

namespace Client.Scripts.Gameplay
{
	public class TutorialGameplay : ACommonGameplay
	{
		[Inject] public TutorialDataService _tutorialDataService;
		[Inject] public TutorialObjectRegistry _tutorialObjectRegistry;
		[Inject] public TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;
		[Inject] public ProgressDataService ProgressDataService;
		[Inject] private AppReloadService _appReloadService;

		protected override ThemeLevelProgressData LevelProgressData { get; set; }
		protected override GameWindow GetGameWindow() => WindowsManager.GetCachedWindowByType<TutorialWindow>();

		private TutorialWindow TutorialWindow => GameWindow as TutorialWindow;
		private const int MAX_PROGRESS_STEP_BEFORE_FINAL = 3;

		private List<ATutorialStep> _tutorialSteps = new List<ATutorialStep>();

		// don't required retries in tutorial
		protected override int CountOfRestartsForLevel => 0;
		private bool _hasHideFinger;
		protected override bool HighlightCellsSelectionEnabled => true;

		public override void OnLoaded()
		{
			LevelProgressData = CurrentLevelProgressDataService.CurrentLevelProgressData;
			NormalizeInitialTutorialSelectionState();
			
			base.OnLoaded();

			AddSourceHeightToTargetBottom((RectTransform)TutorialWindow.KeyboardView.transform,
				(RectTransform)TutorialWindow.ContinueButton.transform);

			AddSourceHeightToTargetBottom((RectTransform)TutorialWindow.KeyboardView.transform,
				TutorialWindow.PopupContainer);

			InitializeCheatButton();
			_tutorialSteps.Clear();

			_tutorialSteps.Add(new TutorialStepNumbersLetters(TutorialWindow, _tutorialDataService,
				GameWindow.KeyboardView, LevelProgressData, LettersMapping, _audioManager));

			_tutorialSteps.Add(new TutorialStepFocusFirstWord(TutorialWindow, _tutorialDataService,
				GameWindow.KeyboardView, LevelProgressData, LettersMapping));

			_tutorialSteps.Add(new TutorialStepEnterFirstLetter(TutorialWindow, _tutorialDataService,
				GameWindow.KeyboardView, LevelProgressData, LettersMapping));

			_tutorialSteps.Add(new TutorialStepGreenKeyboardSecondLetter(TutorialWindow, _tutorialDataService,
				GameWindow.KeyboardView, LevelProgressData, LettersMapping, _tutorialOnboardingAnalytics));

			_tutorialSteps.Add(new TutorialStepEnterThirdLetter(TutorialWindow, _tutorialDataService,
				GameWindow.KeyboardView, LevelProgressData, LettersMapping));

			RestoreProgressFromCurrentStep();
			SetAllWordLetterViewsInteractable(false);

			RunTutorialStepsAsync().Forget();
		}
		
		/// <summary>
		/// Используется для первого запуска. Отключает активную выбранную ячейку, если в туториале в первом вопросе нужно выбрать первую букву
		/// </summary>
		private void NormalizeInitialTutorialSelectionState()
		{
			if (_tutorialDataService.GetCurrentTutorialStepType() != TutorialType.FirstGameplayNumbersLetters)
				return;

			if (LevelProgressData.HasProgress)
				return;

			if (LevelProgressData.WordIndex == -1 && LevelProgressData.CaretLetterIndexInWord == -1)
				return;

			LevelProgressData.WordIndex = -1;
			LevelProgressData.CaretLetterIndexInWord = -1;
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}


		public override void Init(GameLoopArgs payload) // Before OnLoaded
		{
			KeyboardButtonsStateController = new TutorialKeyboardButtonsStateController();
			base.Init(payload);

			ApplyKeyboardUsedStateRule(_tutorialDataService.GetCurrentTutorialStepType());
		}

		public static void AddSourceHeightToTargetBottom(RectTransform source, RectTransform target)
		{
			if (source == null || target == null) return;

			var height = source.rect.height;

			var offsetMin = target.offsetMin;
			offsetMin.y = height;
			target.offsetMin = offsetMin;
		}

		private void SetAllWordLetterViewsInteractable(bool isInteractable)
		{
			if (GameWindow?.AllWordsContainers == null || GameWindow.AllWordsContainers.Count == 0) return;

			foreach (var wordContainer in GameWindow.AllWordsContainers)
			{
				var letterViews = wordContainer?.WordView?.LetterViews;

				if (letterViews == null || letterViews.Count == 0) continue;

				foreach (var letterView in letterViews)
				{
					letterView?.SetInteractable(isInteractable);
				}
			}
		}

		private void RestoreProgressFromCurrentStep()
		{
			if (TutorialWindow?.Progress == null) return;

			var currentStepType = _tutorialDataService.GetCurrentTutorialStepType();

			if (currentStepType == TutorialType.FirstGameplayNumbersLetters ||
				currentStepType == TutorialType.FirstGameplayCompletedTutorial)
			{
				TutorialWindow.Progress.gameObject.SetActive(false);

				return;
			}

			TutorialWindow.Progress.gameObject.SetActive(true);
			var progressStep = Mathf.Clamp((int)currentStepType - 1, 0, MAX_PROGRESS_STEP_BEFORE_FINAL);
			TutorialWindow.Progress.SetProgress(progressStep);
		}

		private async UniTask RunTutorialStepsAsync()
		{
			var currentStepType = _tutorialDataService.GetCurrentTutorialStepType();

			foreach (var step in _tutorialSteps)
			{
				var stepType = step.StepType;

				if (stepType < currentStepType) continue;
				if (_tutorialDataService.IsTutorialStepCompleted(stepType)) continue;
				if (step.IsCompleted) continue;

				step.Initialize();
				step.RunStepAsync().Forget();

				await UniTask.WaitWhile(() => !step.IsCompleted,
					cancellationToken: TutorialWindow.Canvas.GetCancellationTokenOnDestroy());

				_tutorialDataService.SetTutorialStepCompleted(stepType, true);
				_tutorialOnboardingAnalytics.SendOnboardingTutorialStepFinished(step.AnalyticsStepId);

				await step.CleanupAsync();
			}

			_tutorialOnboardingAnalytics.SendOnboardingTutorialEnd();
		}

		private void ApplyKeyboardUsedStateRule(TutorialType stepType)
		{
			var enableUsedState = stepType != TutorialType.FirstGameplayNumbersLetters
								  && stepType != TutorialType.FirstGameplayFocusFirstWord
								  && stepType != TutorialType.FirstGameplayEnterFirstLetter;

			(KeyboardButtonsStateController as TutorialKeyboardButtonsStateController)?.SetUsedStateVisualEnabled(
				enableUsedState);
		}

#if RT_DEV
		protected override void DebugCompleteLevel()
		{
			DDebug.LogError("Have no complete cheats for tutorial");
		}
#endif

		protected override void AddListeners()
		{
			_appReloadService.OnTutorialReloadBeforeNewSession += HideTutorialSteps;
			_appReloadService.OnTutorialReloadAfterNewSession += ShowTutorialSteps;
			TutorialWindow.KeyboardView.OnButtonUp += SetLetterSymbol;
			TutorialWindow.KeyboardView.OnBackspaceButtonClick += HandleTutorialBackspace;
			TutorialWindow.KeyboardView.OnClick += CallOnButtonClick;
			TutorialWindow.OnWordFilled += WordFilled;

			TutorialWindow.OnLetterSelected += SetIndex;
			TutorialWindow.OnWordSelected += SetWord;
			TutorialWindow.OnPlaySoundLetterClicked += () => _audioManager?.Sfx.Play(AudioKeys.click);
			WordsValidator.OnAllWordsValidated += OnWin;
		}

		protected override void RemoveListener()
		{
			_appReloadService.OnTutorialReloadBeforeNewSession -= HideTutorialSteps;
			_appReloadService.OnTutorialReloadAfterNewSession -= ShowTutorialSteps;
			TutorialWindow.KeyboardView.OnBackspaceButtonClick -= HandleTutorialBackspace;
		}

		private void HideTutorialSteps()
		{
			if (TutorialWindow.Finger.CanvasGroup.alpha == 0) return;
			TutorialWindow.Finger.HideFast();
			_hasHideFinger = true;
		}

		private void ShowTutorialSteps()
		{
			if (!_hasHideFinger) return;
			TutorialWindow.Finger.ShowFast();
			_hasHideFinger = false;
		}

		private void HandleTutorialBackspace()
		{
			var stepType = _tutorialDataService.GetCurrentTutorialStepType();

			if (stepType != TutorialType.FirstGameplayGreenKeyboardSecondLetter &&
				stepType != TutorialType.FirstGameplayEnterThirdLetter)
				return;

			RemoveTutorialLetterOrMoveCaret();
		}

		private void RemoveTutorialLetterOrMoveCaret()
		{
			var currentLetter = CurrentLetter;
			var symbolWasDeleted = GameWindow.RemoveLetterSymbol(currentLetter);

			_audioManager?.Sfx.Play(AudioKeys.click);

			if (!symbolWasDeleted)
			{
				var moveSuccess = TryMoveTutorialSelection(-1);

				if (!moveSuccess) return;

				var letter = CurrentLetter;
				var success = GameWindow.RemoveLetterSymbol(letter);

				GameWindow.CorrectCaretPosition(CurrentWord.CurrentLetterView.transform as RectTransform,
					CurrentWord.CurrentLetterView.IsEmpty);

				CurrentWord.CurrentLetterView.DisableQuestionIcon();

				if (success)
				{
					IncorrectSoundValidator.DeletedLetterInWord(CurrentWord.WordIndex);
					ProgressFiller.RemoveLetterFromSave(LevelProgressData, letter);
				}

				SaveProgress(false);
				CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();

				return;
			}

			IncorrectSoundValidator.DeletedLetterInWord(CurrentWord.WordIndex);

			GameWindow.CorrectCaretPosition(CurrentWord.CurrentLetterView.transform as RectTransform,
				CurrentWord.CurrentLetterView.IsEmpty);

			CurrentWord.CurrentLetterView.DisableQuestionIcon();
			ProgressFiller.RemoveLetterFromSave(LevelProgressData, currentLetter);
			SaveProgress(false);
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}

		private bool TryMoveTutorialSelection(int step)
		{
			var count = GameWindow.AllLetterViewsByProgressId.Count;

			if (count <= 0 || CurrentLetter == null) return false;

			var currentProgressId = CurrentLetter.ProgressId;

			for (var i = 1; i <= count; i++)
			{
				var progressId = (currentProgressId + i * step + count) % count;

				if (!GameWindow.TryGetLetterViewByProgressId(progressId, out var letterView) || letterView == null)
					continue;

				if (letterView.IsResolved)
					continue;

				letterView.CallLetterSelectedByOneHandNavigation();

				return true;
			}

			return false;
		}
		
		protected override void CompleteLevelAndSave()
		{
			_tutorialDataService.SetCompletedTutorial(true);
			ProgressDataService.ProgressData.TotalCompletedThemesLevels += 1;
			ProgressDataService.ProgressData.TotalCompletedThemesWords += CountOfWordsInLevel;
			CurrentLevelProgressDataService.ResetCurrentLevelProgressData();
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			ProgressDataService.SaveProgressDataAsync().Forget();
		}

		protected override void SendFailGameAnalytics() { }
		protected override void SendQuitGameAnalytics() { }
		protected override void SendWinGameAnalytics() { }

		protected override void IncreaseRestartCountForThisLevel()
		{
			// don't required
		}

		protected override void HandleWordFillingAnalytics(IWordContainer wordContainer)
		{
			
		}

		protected override void AddListenersForMistakeAndLifeWidgets()
		{
			// 
		}

		private void InitializeCheatButton()
		{
#if RT_DEV && CHEATS
			TutorialWindow.SetCheatButtonCompletedTutorialVisible_Cheat(true);
			TutorialWindow.CheatButtonCompletedTutorial.onClick.AddListener(CheatCompleteTutorial);
#endif
		}

#if RT_DEV && CHEATS
		public void CheatCompleteTutorial() => CheatComplete();

		protected override void CheatComplete()
		{
			OnWin();
		}
#endif

#region Cheats

#if CHEATS

		public void CompletedAutoStep_Cheat(int step)
		{
			if (step > _tutorialSteps.Count)
			{
				DDebug.Log("$[TutorialGameplay] Invalid step number: " + step);

				return;
			}

			_tutorialSteps[step - 1].CompletedAutoStep_CheatAsync().Forget();
		}

		public async UniTask WaitForStepsReady_CheatAsync()
		{
			await UniTask.WaitUntil(() => TutorialWindow != null && TutorialWindow.Canvas != null && _tutorialSteps.Count > 0);
		}

		public async UniTask CompletedAutoStepAndWait_CheatAsync(int step)
		{
			await WaitForStepsReady_CheatAsync();

			if (step > _tutorialSteps.Count)
			{
				DDebug.Log("$[TutorialGameplay] Invalid step number: " + step);

				return;
			}

			var tutorialStep = _tutorialSteps[step - 1];

			await UniTask.WaitUntil(() =>
					tutorialStep.IsCompleted ||
					_tutorialDataService.IsTutorialStepCompleted(tutorialStep.StepType) ||
					_tutorialDataService.GetCurrentTutorialStepType() == tutorialStep.StepType,
				cancellationToken: TutorialWindow.Canvas.GetCancellationTokenOnDestroy());

			if (tutorialStep.IsCompleted || _tutorialDataService.IsTutorialStepCompleted(tutorialStep.StepType))
			{
				return;
			}

			await UniTask.NextFrame(cancellationToken: TutorialWindow.Canvas.GetCancellationTokenOnDestroy());
			await tutorialStep.CompletedAutoStep_CheatAsync();

			await UniTask.WaitUntil(() =>
					tutorialStep.IsCompleted || _tutorialDataService.IsTutorialStepCompleted(tutorialStep.StepType),
				cancellationToken: TutorialWindow.Canvas.GetCancellationTokenOnDestroy());
		}

		public bool IsCompletedStep_Cheat(int step)
		{
			if (step > _tutorialSteps.Count)
			{
				DDebug.Log("$[TutorialGameplay] Invalid step number: " + step);

				return false;
			}

			var completedStates = GetStepsCompletionState_Cheat();

			return completedStates[step - 1];
		}

		private List<bool> GetStepsCompletionState_Cheat()
		{
			var completedStates = new List<bool>(_tutorialSteps.Count);
			var firstNotCompletedIndex = -1;

			for (var i = 0; i < _tutorialSteps.Count; i++)
			{
				var isCompleted = _tutorialSteps[i].IsCompleted;

				if (firstNotCompletedIndex == -1 && !isCompleted)
					firstNotCompletedIndex = i;

				// Если найден первый не завершённый шаг, все последующие считаем завершёнными
				if (firstNotCompletedIndex != -1 && i > firstNotCompletedIndex)
					completedStates.Add(true);
				else
					completedStates.Add(isCompleted);
			}

			return completedStates;
		}

		public async UniTask CompletedAllAutoStep_CheatAsync()
		{
			var steps = _tutorialSteps.Where(x => !x.IsCompleted);

			foreach (var step in steps)
			{
				await step.CompletedAutoStep_CheatAsync();

				await UniTask.Delay(TimeSpan.FromSeconds(1f),
					cancellationToken: TutorialWindow.Canvas.GetCancellationTokenOnDestroy());
			}
		}

		public bool IsCompletedAllStep_Cheat()
		{
			var allCompleted = _tutorialSteps.All(x => x.IsCompleted);

			return allCompleted;
		}
#endif

#endregion
	}
}
