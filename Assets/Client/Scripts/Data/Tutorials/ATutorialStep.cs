using System;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Windows;
using Client.UI.Tutorial;
using Client.Windows;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using Severex.Tutorials.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Data.Tutorials
{
	public abstract class ATutorialStep
	{
		public bool IsCompleted { get; protected set; }
		protected bool IsFastCompleted { get; set; } = false;

		protected readonly TutorialDataService _tutorialDataService;
		protected readonly TutorialWindow _tutorialWindow;
		protected readonly KeyboardView _keyboardView;
		protected readonly ThemeLevelProgressData _themeLevelProgressData;
		protected readonly LettersMapping _lettersMapping;
		protected WordLetterView _selectedLetterView;

		protected const float TUTORIAL_STEP_DURATION = 0.5f;
		protected float IdleHintDelaySeconds = 8f;

		public abstract int AnalyticsStepId { get; }
		public abstract TutorialType StepType { get; }

		protected ATutorialStep(TutorialWindow window,
								TutorialDataService tutorialDataService, KeyboardView keyboardView,
								ThemeLevelProgressData progress, LettersMapping lettersMapping)
		{
			_tutorialDataService = tutorialDataService;
			_tutorialWindow = window;
			_keyboardView = keyboardView;
			_themeLevelProgressData = progress;
			_lettersMapping = lettersMapping;
		}

		public abstract void Initialize();
		public abstract UniTask RunStepAsync();
		public abstract UniTask CleanupAsync();

		protected async UniTask ShowFingerForWord(Vector3 position)
		{
			var isRotated = Screen.width - position.x < 150f;
			_tutorialWindow.Finger.SetPosition(position, isRotated);

			await _tutorialWindow.Finger.ShowAsync(TUTORIAL_STEP_DURATION / 3,
				_tutorialWindow.Canvas.GetCancellationTokenOnDestroy());

			_tutorialWindow.Finger
						   .ActivateMoveAnimation(TUTORIAL_STEP_DURATION,
							   _tutorialWindow.Canvas.GetCancellationTokenOnDestroy()).Forget();
		}

		protected async UniTask HideFinger()
		{
			await _tutorialWindow.Finger.HideAsync(TUTORIAL_STEP_DURATION / 3,
				_tutorialWindow.Canvas.GetCancellationTokenOnDestroy());
		}

		protected TutorialLetterButton GetTutorialLetterButton(int letterId)
		{
			return GetKeyboardLetterButton(letterId) as TutorialLetterButton;
		}

		protected LetterButton GetKeyboardLetterButton(int letterId)
		{
			var rows = _keyboardView.KeyboardRowsForTutorial;
			if (rows == null || rows.Count == 0) return null;

			var success = TryParseSimpleId(letterId, out var row, out var col);

			if (success)
				return rows[row].LettersForTutorial[col];

			var firstRowLetters = rows[0].LettersForTutorial;
			if (firstRowLetters == null || firstRowLetters.Count == 0) return null;

			return firstRowLetters[0];
		}

		// Парсинг id формата rcc (0-базовый row/col).
		// Валидность row/col проверяется по фактическому размеру текущей клавиатуры.
		private bool TryParseSimpleId(int id, out int row, out int col)
		{
			row = 0;
			col = 0;

			if (id < 0)
				return false;

			row = id / 100;
			col = id % 100;

			var rows = _keyboardView?.KeyboardRowsForTutorial;
			if (rows == null || rows.Count == 0)
				return false;

			if (row < 0 || row >= rows.Count)
				return false;

			var letters = rows[row].LettersForTutorial;
			if (letters == null || letters.Count == 0)
				return false;

			if (col < 0 || col >= letters.Count)
				return false;

			return true;
		}

		protected WordLetterView GetTargetLetterInFirstWord() => GetTargetLetterInWord(0);

		protected WordLetterView GetTargetLetterInWord(int wordIndex)
		{
			if (_tutorialWindow?.AllScrollElements == null || _tutorialWindow.AllScrollElements.Count == 0)
				return null;

			if (wordIndex < 0 || wordIndex >= _tutorialWindow.AllScrollElements.Count)
				return null;

			var word = _tutorialWindow.AllScrollElements[wordIndex]?.WordView;
			var letters = word?.LetterViews;

			if (letters == null || letters.Count == 0) return null;

			foreach (var letterView in letters)
			{
				if (!IsValidLetterCell(letterView)) continue;
				if (letterView.IsResolved) continue;
				if (IsEnteredInProgress(letterView.ProgressId)) continue;

				return letterView;
			}

			return null;
		}

		protected bool IsValidLetterCell(WordLetterView letterView)
		{
			return letterView != null &&
				   !letterView.IsSpecialSymbol &&
				   letterView.Index > 0 &&
				   letterView.ProgressId >= 0;
		}

		protected WordView GetWordView(int wordIndex)
		{
			if (_tutorialWindow?.AllScrollElements == null || _tutorialWindow.AllScrollElements.Count == 0)
				return null;

			if (wordIndex < 0 || wordIndex >= _tutorialWindow.AllScrollElements.Count)
				return null;

			return _tutorialWindow.AllScrollElements[wordIndex]?.WordView;
		}
		
		protected bool IsEnteredInProgress(int progressId)
		{
			if (_themeLevelProgressData != null)
			{
				if (_themeLevelProgressData.CompletedLettersIndexes.Contains(progressId)
					|| _themeLevelProgressData.FilledLetters.ContainsKey(progressId))
				{
					return true;
				}
			}

			if (_tutorialWindow?.AllLetterViewsByProgressId == null) return false;
			if (!_tutorialWindow.AllLetterViewsByProgressId.TryGetValue(progressId, out var letterView)) return false;

			return letterView != null && letterView.IsResolved;
		}

		protected void SetAllWordLettersInteractable(bool isInteractable)
		{
			var wordsContainers = _tutorialWindow?.AllWordsContainers;
			if (wordsContainers == null || wordsContainers.Count == 0) return;

			foreach (var wordContainer in wordsContainers)
			{
				var letters = wordContainer?.WordView?.LetterViews;
				if (letters == null || letters.Count == 0) continue;

				foreach (var letterView in letters)
				{
					letterView?.SetInteractable(isInteractable);
				}
			}
		}

		protected void SetOnlyOneWordLetterInteractable(WordLetterView targetLetterView)
		{
			SetAllWordLettersInteractable(false);

			if (targetLetterView == null) return;
			targetLetterView.SetInteractable(true);
		}

		protected void SetAllKeyboardLettersRaycastTarget(bool isActive)
		{
			var rows = _keyboardView?.KeyboardRowsForTutorial;

			if (rows == null || rows.Count == 0) return;

			foreach (var row in rows)
			{
				var letters = row?.LettersForTutorial;

				if (letters == null || letters.Count == 0) continue;

				foreach (var letterButton in letters)
				{
					if (letterButton is TutorialLetterButton tutorialLetterButton)
						tutorialLetterButton.SetRaycastTarget(isActive);
				}
			}
		}

		protected void SetBackspaceInteractable(bool isInteractable)
		{
			var rows = _keyboardView?.KeyboardRowsForTutorial;

			if (rows == null || rows.Count == 0) return;

			if (rows[^1] is not KeyboardRowWithBackspace rowWithBackspace) return;

			var backspaceButton = rowWithBackspace.BackspaceButton;

			if (backspaceButton == null) return;

			backspaceButton.interactable = isInteractable;

			var image = backspaceButton.GetComponent<Image>();

			if (image != null)
				image.raycastTarget = isInteractable;
		}

		protected void EnableWholeKeyboardInput()
		{
			SetAllKeyboardLettersRaycastTarget(true);
			SetBackspaceInteractable(true);
		}

		protected bool HasAnyIncorrectLetter()
		{
			var wordsContainers = _tutorialWindow?.AllWordsContainers;

			if (wordsContainers == null || wordsContainers.Count == 0)
				return false;

			foreach (var wordContainer in wordsContainers)
			{
				var letters = wordContainer?.WordView?.LetterViews;

				if (letters == null || letters.Count == 0)
					continue;

				foreach (var letterView in letters)
				{
					if (letterView == null || letterView.IsSpecialSymbol)
						continue;

					if (!letterView.IsEmpty && !letterView.IsResolved)
						return true;
				}
			}

			return false;
		}

		protected void ResetFingerHint()
		{
			_tutorialWindow.Finger.DeactivateMoveAnimation();
			_tutorialWindow.Finger.HideFast();
		}

		protected bool TryGetIncorrectSelectedLetterSymbol(WordLetterView selectedLetterView, out char symbol)
		{
			symbol = LettersMapping.EMPTY_SYMBOL;

			if (selectedLetterView == null)
				return false;

			if (selectedLetterView.IsEmpty || selectedLetterView.IsResolved)
				return false;

			symbol = _lettersMapping.GetKeyByValue(selectedLetterView.Index);

			return symbol != LettersMapping.EMPTY_SYMBOL;
		}

		protected async UniTask ShowFingerForKeyboardSymbolAsync(char symbol)
		{
			var keyboardId = _tutorialDataService.GetUniqueKeyboardIdsForWord(char.ToLowerInvariant(symbol).ToString());
			var tutorialLetterButton = GetTutorialLetterButton(keyboardId);
			var keyboardLetterButton = tutorialLetterButton as TutorialLetterButton ?? GetKeyboardLetterButton(keyboardId);

			if (tutorialLetterButton != null)
			{
				tutorialLetterButton.SetActive(true);
				await ShowFingerForWord(tutorialLetterButton.GetPositionFrame());

				return;
			}

			if (keyboardLetterButton != null)
			{
				await ShowFingerForWord(keyboardLetterButton.transform.position);

				return;
			}

			await ShowFingerForWord(_keyboardView.transform.position);
		}

		protected void GetKeyboardButtonsForSymbol(char symbol, out TutorialLetterButton tutorialLetterButton,
			out LetterButton keyboardLetterButton)
		{
			tutorialLetterButton = null;
			keyboardLetterButton = null;

			if (symbol == LettersMapping.EMPTY_SYMBOL)
				return;

			var keyboardId = _tutorialDataService.GetUniqueKeyboardIdsForWord(char.ToLowerInvariant(symbol).ToString());
			tutorialLetterButton = GetTutorialLetterButton(keyboardId);
			keyboardLetterButton = tutorialLetterButton as TutorialLetterButton ?? GetKeyboardLetterButton(keyboardId);
		}

		protected async UniTask ShowHintForTargetLetterAsync(WordLetterView selectedLetterView, WordLetterView targetLetterView,
			TutorialLetterButton tutorialLetterButton, LetterButton keyboardLetterButton)
		{
			if (targetLetterView == null)
			{
				await ShowFingerForWord(_keyboardView.transform.position);

				return;
			}

			if (TryGetIncorrectSelectedLetterSymbol(selectedLetterView, out var selectedIncorrectSymbol))
			{
				await ShowFingerForKeyboardSymbolAsync(selectedIncorrectSymbol);

				return;
			}

			if (selectedLetterView == null || selectedLetterView.ProgressId != targetLetterView.ProgressId)
			{
				await ShowFingerForWord(targetLetterView.transform.position);

				return;
			}

			if (tutorialLetterButton != null)
			{
				tutorialLetterButton.SetActive(true);
				await ShowFingerForWord(tutorialLetterButton.GetPositionFrame());

				return;
			}

			if (keyboardLetterButton != null)
			{
				await ShowFingerForWord(keyboardLetterButton.transform.position);

				return;
			}

			await ShowFingerForWord(_keyboardView.transform.position);
		}

		protected void SelectTargetLetter(WordLetterView targetLetterView)
		{
			if (targetLetterView == null || _tutorialWindow?.AllScrollElements == null) return;

			foreach (var scrollElement in _tutorialWindow.AllScrollElements)
			{
				var wordView = scrollElement?.WordView;

				if (wordView?.LetterViews == null) continue;

				foreach (var letterView in wordView.LetterViews)
				{
					if (letterView == null || letterView.ProgressId != targetLetterView.ProgressId) continue;

					_tutorialWindow.InitSelectElement(scrollElement, targetLetterView.IndexInWord);

					return;
				}
			}
		}

		protected async UniTask RunHintLoopUntilCompletedAsync(
			Func<bool> isCompleted,
			Func<UniTask> showHintAsync,
			Action<string> onKeyboardButtonUp = null,
			Action onLoopIteration = null,
			bool keepHintAfterBackspaceWhenShownForIncorrectInput = true)
		{
			if (isCompleted == null || showHintAsync == null)
				return;

			var hintShown = false;
			var hintShownForIncorrectInput = false;
			var lastInputAt = Time.unscaledTime;
			var token = _tutorialWindow.Canvas.GetCancellationTokenOnDestroy();

			_tutorialWindow.OnLetterSelected += HandleLetterSelected;
			_keyboardView.OnButtonUp += HandleKeyboardButtonUp;
			_keyboardView.OnBackspaceButtonClick += HandleBackspaceButtonClick;

			try
			{
				while (!isCompleted())
				{
					onLoopIteration?.Invoke();

					var hasIncorrectLetter = HasAnyIncorrectLetter();
					if (!hintShown && (hasIncorrectLetter || Time.unscaledTime - lastInputAt >= IdleHintDelaySeconds))
					{
						await showHintAsync();
						hintShown = true;
						hintShownForIncorrectInput = hasIncorrectLetter;
					}

					await UniTask.Yield(token);
				}
			}
			finally
			{
				_tutorialWindow.OnLetterSelected -= HandleLetterSelected;
				_keyboardView.OnButtonUp -= HandleKeyboardButtonUp;
				_keyboardView.OnBackspaceButtonClick -= HandleBackspaceButtonClick;
			}

			void HandleLetterSelected(WordLetterView letterView)
			{
				_selectedLetterView = letterView;
				lastInputAt = Time.unscaledTime;
				ResetHintIfNeeded();
			}

			void HandleKeyboardButtonUp(string symbol)
			{
				onKeyboardButtonUp?.Invoke(symbol);

				if (string.IsNullOrEmpty(symbol))
					return;

				lastInputAt = Time.unscaledTime;
				ResetHintIfNeeded();
			}

			void HandleBackspaceButtonClick()
			{
				if (keepHintAfterBackspaceWhenShownForIncorrectInput && hintShownForIncorrectInput)
					return;

				lastInputAt = Time.unscaledTime;
				ResetHintIfNeeded();
			}

			void ResetHintIfNeeded()
			{
				if (!hintShown)
					return;

				ResetFingerHint();
				hintShown = false;
				hintShownForIncorrectInput = false;
			}
		}

#if CHEATS
		public abstract UniTask CompletedAutoStep_CheatAsync();
		
		protected async UniTask<bool> SimulateKeyboardInputAsync_Cheat(char symbol)
		{
			if (symbol == LettersMapping.EMPTY_SYMBOL)
				return false;

			var letterButton =
				GetTutorialLetterButton(_tutorialDataService.GetUniqueKeyboardIdsForWord(char.ToLowerInvariant(symbol).ToString()))
				?? GetKeyboardLetterButton(_tutorialDataService.GetUniqueKeyboardIdsForWord(char.ToLowerInvariant(symbol).ToString()));

			if (letterButton == null)
				return false;

			letterButton.OnPointerDown(null);
			await UniTask.Yield();
			letterButton.OnPointerUp(null);
			await UniTask.Yield();

			return true;
		}
#endif
	}
}
