using System;
using System.Collections.Generic;
using Client.Windows;
using Google.Protobuf.Collections;

namespace Client.Scripts.Gameplay
{
	public class CommonGameplayProgressFiller
	{
		private GameWindow _gameWindow;
		private WordsValidator _wordsValidator;
		private IncorrectSoundValidator _incorrectSoundValidator;
		private LettersMapping _lettersMapping;

		public CommonGameplayProgressFiller(WordsValidator wordsValidator,
											IncorrectSoundValidator incorrectSoundValidator)
		{
			_wordsValidator = wordsValidator;
			_incorrectSoundValidator = incorrectSoundValidator;
		}

		public void Init(GameWindow gameWindow, LettersMapping lettersMapping)
		{
			_gameWindow = gameWindow;
			_lettersMapping = lettersMapping;
		}

		public void InitProgress(ThemeLevelProgressData progressData)
		{
			var hasCompletedLetters = progressData.CompletedLettersIndexes.Count > 0;
			var hasFilledLetters = progressData.FilledLetters.Count > 0;

			if (!hasCompletedLetters && !hasFilledLetters)
				return;

			if (hasCompletedLetters)
				SetCompletedLettersProgress(progressData.CompletedLettersIndexes);

			if (hasFilledLetters)
				SetFilledLettersProgress(progressData.FilledLetters);

			_gameWindow.FinalizeCompletedLetterGroups();
			FinalizeRestoredWordsState();
		}

		// After letter-level restore, rebuild word-level UI state derived from those letters.
		private void FinalizeRestoredWordsState()
		{
			foreach (var wordContainer in _gameWindow.AllWordsContainers)
			{
				FinalizeRestoredWordState(wordContainer);
			}
		}

		private void FinalizeRestoredWordState(IWordContainer wordContainer)
		{
			var wordView = wordContainer.WordView;
			var allLettersResolved = true;
			var allLettersFilled = true;
			var hasIncorrectLetters = false;

			foreach (var letter in wordView.LetterViews)
			{
				if (!letter.IsResolved)
					allLettersResolved = false;

				if (letter.IsEmpty)
				{
					allLettersFilled = false;
				}
				else if (!letter.IsResolved)
				{
					hasIncorrectLetters = true;
				}

				if (!allLettersResolved && !allLettersFilled && hasIncorrectLetters)
					break;
			}

			if (allLettersResolved)
			{
				var word = _wordsValidator.ValidateWordAndCorrect(wordView.WordIndex, wordView);
				if (word != null) wordView.SetComplete(word);
			}

			if (hasIncorrectLetters)
				wordContainer.EnableRedHighlight();

			if (allLettersFilled && !wordView.Completed)
				_incorrectSoundValidator.ShouldPlayIncorrectSound(wordView.WordIndex);
		}

		public void SetCaretToPosition(ThemeLevelProgressData progressData)
		{
			foreach (var wordContainer in _gameWindow.AllWordsContainers)
			{
				if (wordContainer.WordView.WordIndex == progressData.WordIndex)
				{
					var caretIndex = ResolveCaretIndex(wordContainer.WordView, progressData.CaretLetterIndexInWord);
					_gameWindow.InitSelectElement(wordContainer, caretIndex);

					return;
				}
			}
		}

		private int ResolveCaretIndex(WordView wordView, int preferredIndex)
		{
			var letters = wordView?.LetterViews;

			if (letters == null || letters.Count == 0)
				return preferredIndex;

			if (preferredIndex < 0)
				preferredIndex = 0;
			else if (preferredIndex >= letters.Count)
				preferredIndex = letters.Count - 1;

			if (!letters[preferredIndex].IsResolved)
				return preferredIndex;

			var fallbackIndex = -1;

			for (var offset = 1; offset <= letters.Count; offset++)
			{
				var nextIndex = (preferredIndex + offset) % letters.Count;
				var letter = letters[nextIndex];

				if (letter == null || letter.IsResolved)
					continue;

				if (letter.IsEmpty)
					return nextIndex;

				if (fallbackIndex < 0)
					fallbackIndex = nextIndex;
			}

			return fallbackIndex >= 0 ? fallbackIndex : preferredIndex;
		}

		private void SetCompletedLettersProgress(RepeatedField<int> completedLettersIndexes)
		{
			foreach (var progressId in completedLettersIndexes)
			{
				ApplyCompletedLetterProgress(progressId);
			}
		}

		private void SetFilledLettersProgress(MapField<int, string> filledLettersIndexes)
		{
			foreach (var lettersIndex in filledLettersIndexes)
			{
				if (!Char.TryParse(lettersIndex.Value, out var symbol))
					continue;

				ApplyFilledLetterProgress(lettersIndex.Key, symbol);
			}
		}

		private void ApplyCompletedLetterProgress(int progressId)
		{
			if (!_gameWindow.TryGetLetterViewByProgressId(progressId, out var letterView))
				return;

			var symbol = _lettersMapping.GetKeyByValue(letterView.Index);
			letterView.SetLetterSymbol(symbol);
			_gameWindow.SetLetterViewCorrect(letterView);
		}

		private void ApplyFilledLetterProgress(int progressId, char symbol)
		{
			if (!_gameWindow.TryGetLetterViewByProgressId(progressId, out var letterView))
				return;

			letterView.SetLetterSymbol(symbol);
			
			if (!letterView.IsResolved)
				letterView.UnHighlight();
		}

		public void CollectSetedLetterSymbol(ThemeLevelProgressData levelProgressData, string letter,
											 WordLetterView letterView)
		{
			if (letterView == null) return;

			var filledLetters = levelProgressData.FilledLetters;
			var progressId = letterView.ProgressId;

			if (!filledLetters.ContainsKey(progressId))
				filledLetters.TryAdd(progressId, letter);
			else
				filledLetters[progressId] = letter;
		}

		public void CollectCompletedLetter(ThemeLevelProgressData levelProgressData, WordLetterView letterView)
		{
			if (letterView == null) return;

			var progressId = letterView.ProgressId;

			if (levelProgressData.CompletedLettersIndexes.Contains(progressId)) return;

			levelProgressData.CompletedLettersIndexes.Add(progressId);
			levelProgressData.FilledLetters.Remove(progressId);
		}

		public void RemoveLetterFromSave(ThemeLevelProgressData levelProgressData, WordLetterView letterView)
		{
			if (letterView == null) return;

			levelProgressData.FilledLetters.Remove(letterView.ProgressId);
		}

		public void ResetProgress(ThemeLevelProgressData levelProgressData)
		{
			levelProgressData.TotalWrongLetters = 0;
			levelProgressData.CompletedLettersIndexes.Clear();
			levelProgressData.FilledLetters.Clear();
		}

		public void SetCaretIndex(ThemeLevelProgressData levelProgressData, int letterIndexInWord) =>
			levelProgressData.CaretLetterIndexInWord = letterIndexInWord;

		public void SetWordIndex(ThemeLevelProgressData levelProgressData, int wordIndex) =>
			levelProgressData.WordIndex = wordIndex;
	}
}
