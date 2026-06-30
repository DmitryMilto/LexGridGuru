using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Client.Scripts.Data;
using ClientMigration.Scripts;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.Scripts.Gameplay
{
	public class WordView : MonoBehaviour
	{
		private const int WORD_FILLED_ANIMATION_STAGGER_DELAY_MS = 60;

		[SerializeField] private List<WordLetterView> _letterViews;
		private List<WordLetterView> _activeLetterViews;
		public List<WordLetterView> LetterViews => _activeLetterViews;

		// CLick, Move To Next Letter, Move To Previous Letter
		public event Action<WordLetterView> OnLetterSelected;
		public event Action OnWordFilled;
		public event Action OnPlayTapSound;

		private int _currentLetterViewIndex;
		public int WordIndex { get; private set; }
		public bool Completed { get; private set; }

		public bool Filled => _activeLetterViews.All(x => !x.IsEmpty);
		public bool HasIncorrectLetters => _activeLetterViews.Any(x => !x.IsEmpty && !x.IsResolved);

		public WordLetterView CurrentLetterView => _activeLetterViews[_currentLetterViewIndex];

		public void Init(WordData wordData, float scaleFactor)
		{
			WordIndex = wordData.WordIndex;
			var lettersData = wordData.LettersData;
			_activeLetterViews = new List<WordLetterView>(lettersData.Count);
			CreateWordLetters(wordData.LettersData.Count, scaleFactor);

			var elementsCount = wordData.LettersData.Count;

			if (wordData.LettersData.Count != _letterViews.Count)
				DDebug.LogError($"WordView: Expected: {wordData.LettersData.Count}, Actual:{_letterViews.Count}");

			for (var i = 0; i < elementsCount; i++)
			{
				var letter = _letterViews[i];

				var letterData = lettersData[i];

				letter.Init(letterData, i);
				letter.gameObject.SetActive(true);

				if (KeyboardData.IsSymbolInterchangeable(letterData.Symbol))
				{
					letter.SetInterchangeableSymbol(letterData.Symbol);
				}

				if (letterData.Index == -1) // special symbol
				{
					letter.SetSpecialSymbol(letterData.Symbol);

					if (KeyboardData.CENTER_SYMBOL != letter.Symbol)
					{
						letter.SetTextToLeftAlignment();
						letter.LayoutElement.minWidth /= 2;
					}
					else
					{
						if (elementsCount == 1) letter.LayoutElement.minWidth /= 2;
					}
				}
				else
				{
					letter.OnLetterClicked += CallLetterSelected;
					letter.OnPlayTapSound += CallPlayTapSound;
					letter.OnSymbolEntered += CheckLetterFilling;
				}

				_activeLetterViews.Add(letter);

				if (!letter.IsEmpty && _currentLetterViewIndex == 0)
				{
					_currentLetterViewIndex = i;
				}
			}

			if (elementsCount == 1 && KeyboardData.SPECIAL_SYMBOLS_DICT.ContainsKey(_letterViews[0].Symbol))
				Completed = true;
		}

		private void CheckLetterFilling(WordLetterView letter)
		{
			if (Filled)
				OnWordFilled?.Invoke();
		}

		private void CallLetterSelected(WordLetterView letterView)
		{
			if (letterView == null || letterView.IsComplete) return;

			_currentLetterViewIndex = letterView.IndexInWord;
			OnLetterSelected?.Invoke(letterView);
		}

		private void CallPlayTapSound() => OnPlayTapSound?.Invoke();

		public void SelectLetter(int index)
		{
			if (index < 0 || index >= _activeLetterViews.Count) return;
			CallLetterSelected(_activeLetterViews[index]);
		}

		public void SetComplete(string word)
		{
			for (var i = 0; i < word.Length; i++)
			{
				_activeLetterViews[i].FillSymbolAfterComplete(word[i]);
			}

			Completed = true;
		}

		private void CreateWordLetters(int count, float scaleFactor = 1f)
		{
			var prefab = _letterViews[0];
			prefab.CorrectSizeIfRequired(scaleFactor);

			for (var i = 0; i < count - 1; i++)
			{
				var letterView = Instantiate(prefab, transform);
				_letterViews.Add(letterView);
			}
		}

		public async UniTask AnimateWordFilledAsync(CancellationToken cancellationToken)
		{
			foreach (var letterView in _activeLetterViews)
			{
				if (letterView.IsSpecialSymbol)
					continue;

				letterView.PlayWordFilledAnimationAsync(cancellationToken).Forget();
				await UniTask.Delay(WORD_FILLED_ANIMATION_STAGGER_DELAY_MS, cancellationToken: cancellationToken);
			}
		}

		public void ResetProgress(WordData wordData)
		{
			Completed = false;
			_currentLetterViewIndex = 0;

			for (var i = 0; i < _letterViews.Count; i++)
			{
				var letterView = _letterViews[i];
				var letterData = wordData.LettersData[i];
				letterView.ResetProgress(letterData);
			}
		}

		private void OnDestroy()
		{
			OnPlayTapSound = null;
		}
	}
}
