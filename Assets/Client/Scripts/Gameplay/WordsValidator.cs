using System;
using System.Collections.Generic;
using ClientMigration.Scripts;

namespace Client.Scripts.Gameplay
{
	public class WordsValidator
	{
		private List<string> _scrollWords;
		private List<string> _phraseWords;
		public event Action OnAllWordsValidated;

		public void Init(List<string> scrollWords, List<string> phraseWords)
		{
			_scrollWords = scrollWords ?? new List<string>();
			_phraseWords = phraseWords ?? new List<string>();
		}

		public string ValidateWordAndCorrect(int index, WordView word)
		{
			if (!TryGetWordByIndex(index, out var rightWord)) return null;

			var rightCounter = 0;

			for (var i = 0; i < rightWord.Length; i++)
			{
				if (AreSymbolsEqual(word.LetterViews[i].Symbol, rightWord[i]))
				{
					rightCounter++;
				}
			}

			return rightCounter == rightWord.Length ? rightWord : null;
		}

		public bool IsLetterCorrect(int wordIndex, int letterIndexInWord, char inputChar)
		{
			if (!TryGetWordByIndex(wordIndex, out var rightWord)) return false;
			if (letterIndexInWord < 0 || letterIndexInWord >= rightWord.Length) return false;

			return AreSymbolsEqual(inputChar, rightWord[letterIndexInWord]);
		}

		private bool AreSymbolsEqual(char inputChar, char targetChar) =>
			KeyboardData.AreSymbolsEqual(inputChar, targetChar);

		public void ValidateAllWords(List<IWordContainer> allWords)
		{
			var hasScrollWords = false;
			var hasPhraseWords = false;
			var isScrollWordsCompleted = true;
			var isPhraseWordsCompleted = true;

			foreach (var wordContainer in allWords)
			{
				switch (wordContainer)
				{
					case GameplayScrollElement:
						hasScrollWords = true;
						isScrollWordsCompleted &= wordContainer.WordView.Completed;
						break;
					case PhraseWordViewContainer:
						hasPhraseWords = true;
						isPhraseWordsCompleted &= wordContainer.WordView.Completed;
						break;
				}
			}

			var isWinByScrollWords = hasScrollWords && isScrollWordsCompleted;
			var isWinByPhraseWords = hasPhraseWords && isPhraseWordsCompleted;

			if (isWinByScrollWords || isWinByPhraseWords)
				OnAllWordsValidated?.Invoke();
		}

		public void RemoveListeners()
		{
			OnAllWordsValidated = null;
		}

		public string GetRightWord(int index)
		{
			if (!TryGetWordByIndex(index, out var rightWord)) return null;
			return rightWord;
		}

		private bool TryGetWordByIndex(int index, out string rightWord)
		{
			rightWord = null;

			if (index < 0) return false;

			if (index < _scrollWords.Count)
			{
				rightWord = _scrollWords[index];
				return true;
			}

			var phraseIndex = index - _scrollWords.Count;

			if (phraseIndex < 0 || phraseIndex >= _phraseWords.Count) return false;

			rightWord = _phraseWords[phraseIndex];
			return true;
		}
	}
}
