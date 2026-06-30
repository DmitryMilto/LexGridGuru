using System;
using System.Collections.Generic;
using Severex.Core.Tools.Extensions;
using UnityEngine;

namespace ClientMigration.Scripts.UI.Elements.Keyboard
{
	public class KeyboardCreatorHelper : MonoBehaviour
	{
		private const float LETTERS_OFFSET = 12;
		private const float TOP_AND_BOTTOM_OFFSET = 36;
		private const float MIN_HEIGHT = 120;
		private const float VERTICAL_OFFSET_BETWEEN_ROWS = 30;
		private const float MAX_HEIGHT = 148;

		private float ScreenWidth => _keyboardViewRT.rect.width;

		[SerializeField] private KeyboardView _keyboardView;
		[SerializeField] private RectTransform _keyboardRowsContent;

		[SerializeField] private RectTransform _restOfOtherScreen;
		[SerializeField] private RectTransform _keyboardViewRT;

		// @formatter:off
		[Header("Prefabs")]
		[SerializeField] private KeyboardRow _keyboardRowPrefab;
		[SerializeField] private KeyboardRowWithBackspace _keyboardRowWithBackspacePrefab;
		[SerializeField] private LetterButton _letterButtonPrefab;

		private float _letterHeight;
		private float _letterWidth;
		// @formatter:on

		public float InitSizes(int countOfLongestRowLetters, int countOfRows)
		{
			var leftAndRightOffsets = 2 * LETTERS_OFFSET;
			var allLettersOffset = LETTERS_OFFSET * (countOfLongestRowLetters - 1);

			_letterWidth = (ScreenWidth - (leftAndRightOffsets + allLettersOffset)) /
						   countOfLongestRowLetters;

			_letterHeight = MathF.Max(_letterWidth * 1.3333f, MIN_HEIGHT);
			_letterHeight = MathF.Min(_letterHeight, MAX_HEIGHT);

			var keyboardHeight = TOP_AND_BOTTOM_OFFSET * 2 + VERTICAL_OFFSET_BETWEEN_ROWS * (countOfRows - 1) +
								 countOfRows * _letterHeight;

			_keyboardViewRT.SetHeight(keyboardHeight);
			_restOfOtherScreen.offsetMin = new Vector2(_keyboardRowsContent.offsetMin.x, keyboardHeight);

			return keyboardHeight;
		}

		public List<KeyboardRow> CreateRows(List<List<KeyboardLetterData>> keyboardData)
		{
			var keyboardRows = new List<KeyboardRow>(keyboardData.Count);

			float pos = -TOP_AND_BOTTOM_OFFSET;

			for (var i = 0; i < keyboardData.Count - 1; i++)
			{
				var row = Instantiate(_keyboardRowPrefab, _keyboardRowsContent);
				StretchHorizontalEdge(row.transform as RectTransform);

				(row.transform as RectTransform).SetAnchorPositionY(pos);
				(row.transform as RectTransform).SetHeight(_letterHeight);

				CreateLettersInRow(row, keyboardData[i].Count);
				keyboardRows.Add(row);

				pos -= (_letterHeight + VERTICAL_OFFSET_BETWEEN_ROWS);
			}

			return keyboardRows;
		}

		public KeyboardRowWithBackspace CreateRowWithBackspace(int letterCount)
		{
			var rowWithBackspace = Instantiate(_keyboardRowWithBackspacePrefab, _keyboardRowsContent);
			StretchHorizontalEdge(rowWithBackspace.transform as RectTransform, false);

			(rowWithBackspace.transform as RectTransform).SetAnchorPositionY(TOP_AND_BOTTOM_OFFSET);
			(rowWithBackspace.transform as RectTransform).SetHeight(_letterHeight);

			CreateLettersInRow(rowWithBackspace, letterCount);

			var allLettersWidth = LETTERS_OFFSET * (letterCount - 1) + letterCount * _letterWidth;
			var backspaceButtonWidth = (ScreenWidth - allLettersWidth) / 2 - LETTERS_OFFSET * 2;

			rowWithBackspace.SetBackspaceButtonWidth(backspaceButtonWidth);

			return rowWithBackspace;
		}

		private void CreateLettersInRow(KeyboardRow row, int count)
		{
			var allLettersOffset = LETTERS_OFFSET * (count - 1);
			var lettersWidth = allLettersOffset + count * _letterWidth;
			var pos = (ScreenWidth - lettersWidth) / 2;

			row.SetLettersListCount(count);

			for (var i = 0; i < count; i++)
			{
				var letter = Instantiate(_letterButtonPrefab, row.LettersContent);
				row.AddLetterAfterCreate(letter);
				var letterRectTransform = letter.transform as RectTransform;

				letterRectTransform.sizeDelta = new Vector2(_letterWidth, _letterHeight);
				letterRectTransform.anchoredPosition = new Vector2(pos, 0);
				pos += LETTERS_OFFSET + _letterWidth;
			}
		}

		private void StretchHorizontalEdge(RectTransform rt, bool top = true)
		{
			float height = rt.rect.height;

			if (top)
			{
				rt.anchorMin = new Vector2(0f, 1f);
				rt.anchorMax = new Vector2(1f, 1f);
				rt.pivot = new Vector2(0.5f, 1f);
			}
			else
			{
				rt.anchorMin = new Vector2(0f, 0f);
				rt.anchorMax = new Vector2(1f, 0f);
				rt.pivot = new Vector2(0.5f, 0f);
			}

			// Сброс горизонтальных отступов (ширина растягивается), вертикальные не нужны
			rt.offsetMin = Vector2.zero;
			rt.offsetMax = Vector2.zero;

			// Ширина управляется якорями, высоту фиксируем
			rt.sizeDelta = new Vector2(0f, height);
			rt.anchoredPosition = Vector2.zero;
		}

		public void ResizeRows(List<List<KeyboardLetterData>> keyboardData, List<KeyboardRow> rows)
		{
			float pos = -TOP_AND_BOTTOM_OFFSET;

			for (var i = 0; i < rows.Count - 1; i++)
			{
				var row = rows[i];
				var rowData = keyboardData[i];
				StretchHorizontalEdge(row.transform as RectTransform);

				(row.transform as RectTransform).SetAnchorPositionY(pos);
				(row.transform as RectTransform).SetHeight(_letterHeight);

				ResizeLettersInRows(row, rowData);
				pos -= (_letterHeight + VERTICAL_OFFSET_BETWEEN_ROWS);
			}

			var rowWithBackspace = rows[^1] as KeyboardRowWithBackspace;
			var rowWithBackspaceData = keyboardData[^1];

			StretchHorizontalEdge(rowWithBackspace.transform as RectTransform, false);

			(rowWithBackspace.transform as RectTransform).SetAnchorPositionY(TOP_AND_BOTTOM_OFFSET);
			(rowWithBackspace.transform as RectTransform).SetHeight(_letterHeight);

			ResizeLettersInRows(rowWithBackspace, rowWithBackspaceData);

			var letterCount = rowWithBackspaceData.Count;
			var allLettersWidth = LETTERS_OFFSET * (letterCount - 1) + letterCount * _letterWidth;
			var backspaceButtonWidth = (ScreenWidth - allLettersWidth) / 2 - LETTERS_OFFSET * 2;

			rowWithBackspace.SetBackspaceButtonWidth(backspaceButtonWidth);
		}

		private void ResizeLettersInRows(KeyboardRow row, List<KeyboardLetterData> letterData)
		{
			CorrectSymbolsCountIfRequired(row, letterData);
			var count = letterData.Count;
			var allLettersOffset = LETTERS_OFFSET * (count - 1);
			var lettersWidth = allLettersOffset + count * _letterWidth;
			var pos = (ScreenWidth - lettersWidth) / 2;

			row.CorrectLetterSizeAndPos(_letterWidth, _letterHeight, pos, LETTERS_OFFSET);
		}

		private void CorrectSymbolsCountIfRequired(KeyboardRow row, List<KeyboardLetterData> letterData)
		{
			if (letterData.Count == row.CountOfLetters) return;

			if (letterData.Count < row.CountOfLetters)
			{
				row.DeleteLetters(row.CountOfLetters - letterData.Count);
			}
			else
			{
				var lettersToAdd = letterData.Count - row.CountOfLetters;

				for (var i = 0; i < lettersToAdd; i++)
				{
					var letter = Instantiate(_letterButtonPrefab, row.LettersContent);
					row.AddLetterAfterCreate(letter);
					row.AddListenersForLetters(letter);
				}
			}
		}
	}
}
