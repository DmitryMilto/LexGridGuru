using System;
using System.Collections.Generic;
using Severex.Core.Tools;
using UnityEngine;

namespace ClientMigration.Scripts.UI.Elements.Keyboard
{
	public class KeyboardRow : MonoBehaviour
	{
		[SerializeField] protected RectTransform _lettersContent;

		private List<LetterButton> _letters;
		public event Action OnClick;
		public event Action<string> OnButtonUp;

		public RectTransform LettersContent => _lettersContent;
		public IReadOnlyList<LetterButton> Letters => _letters;
		public List<LetterButton> LettersForTutorial => _letters;
		public int CountOfLetters => _letters.Count;

		public void Init(List<KeyboardLetterData> rowData)
		{
			if (_letters == null)
				throw new NullReferenceException("keyboard row letters is null");

			for (int i = 0; i < _letters.Count; i++)
			{
				var letter = _letters[i];

				if (rowData.Count <= i)
				{
					letter.gameObject.SetActive(false);

					continue;
				}

				var letterData = rowData[i];
				letter.Init(letterData);

				AddListenersForLetters(letter);
			}
		}

		private void OnClickButton() => OnClick?.Invoke();

		private void CallOnButtonUp(string symbol) => OnButtonUp?.Invoke(symbol);

		public void RemoveListeners()
		{
			foreach (var letter in _letters)
			{
				letter.RemoveListeners();
			}

			OnClick = null;
			OnButtonUp = null;
		}

		public void ReInit(List<KeyboardLetterData> rowData)
		{
			for (int i = 0; i < _letters.Count; i++)
			{
				var letter = _letters[i];

				if (rowData.Count <= i)
				{
					letter.gameObject.SetActive(false);

					continue;
				}

				var letterData = rowData[i];
				letter.Init(letterData);
			}
		}

		public void CorrectLetterSizeAndPos(float letterWidth, float letterHeight, float pos, float lettersOffset)
		{
			for (var i = 0; i < _letters.Count; i++)
			{
				var letter = _letters[i];
				var letterRectTransform = letter.transform as RectTransform;

				letterRectTransform.sizeDelta = new Vector2(letterWidth, letterHeight);
				letterRectTransform.anchoredPosition = new Vector2(pos, 0);
				pos += lettersOffset + letterWidth;
			}
		}

		public void DeleteLetters(int count)
		{
			var lettersCount = _letters.Count;

			while (_letters.Count > lettersCount - count)
			{
				var lastIndex = _letters.Count - 1;
				var letter = _letters[lastIndex];

				_letters.RemoveAt(lastIndex);
				Destroy(letter.gameObject);
			}
		}

		public void AddListenersForLetters(LetterButton letter)
		{
			letter.OnClick += OnClickButton;
			letter.PointerUp += CallOnButtonUp;
		}

		public void SetLettersListCount(int count) => _letters = new List<LetterButton>(count);
		public void AddLetterAfterCreate(LetterButton letter) => _letters.Add(letter);
	}
}
