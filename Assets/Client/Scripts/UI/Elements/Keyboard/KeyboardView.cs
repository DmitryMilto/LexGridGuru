using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Keyboard
{
	public class KeyboardView : MonoBehaviour
	{
		[SerializeField] private KeyboardCreatorHelper _creatorHelper;
		[SerializeField] private List<KeyboardRow> _keyboardRows;

		[SerializeField] protected Color _greenColor;
		[SerializeField] protected Color _blockedColor;
		[SerializeField] protected Color _originalColor;

		[SerializeField] protected Color _pressedColor;
		[SerializeField] protected Color _pressedGreenColor;

		[SerializeField] protected Color _pressedTextColor;
		[SerializeField] protected Color _originalTextColor;
		[SerializeField] protected Color _blockedTextColor;

		private Button _backspaceButton;
		private Dictionary<char, KeyboardButtonStateData> _buttonsStateDataBySymbol;
		public List<KeyboardRow> KeyboardRowsForTutorial => _keyboardRows;

		public event Action OnClick;
		public event Action<string> OnButtonUp;
		public event Action OnBackspaceButtonClick;

		public void Init(List<List<KeyboardLetterData>> keyboardData)
		{
			var longestRowLettersCount = GetLongestRowLettersCount(keyboardData);
			_buttonsStateDataBySymbol = new Dictionary<char, KeyboardButtonStateData>(keyboardData.Count);

			if (_keyboardRows.Count == 0)
			{
				_creatorHelper.InitSizes(longestRowLettersCount, keyboardData.Count);
				_keyboardRows = _creatorHelper.CreateRows(keyboardData);
				_keyboardRows.Add(_creatorHelper.CreateRowWithBackspace(keyboardData[^1].Count));
			}

			_backspaceButton = (_keyboardRows[^1] as KeyboardRowWithBackspace).BackspaceButton;

			for (var i = 0; i < _keyboardRows.Count; i++)
			{
				var keyboardRow = _keyboardRows[i];
				_keyboardRows[i].Init(keyboardData[i]);
				RegisterRowButtons(keyboardRow, keyboardData[i]);
				keyboardRow.OnButtonUp += CallOnButtonUp;
				keyboardRow.OnClick += CallOnButtonClick;
			}

			ResetAllButtonStates();

			_backspaceButton.onClick.AddListener(CallBackspaceButtonClick);
		}

		private void CallBackspaceButtonClick() => OnBackspaceButtonClick?.Invoke();
		private void CallOnButtonClick() => OnClick?.Invoke();

		private void CallOnButtonUp(string symbol) => OnButtonUp?.Invoke(symbol);

		private void RemoveListeners()
		{
			foreach (var row in _keyboardRows)
			{
				row.RemoveListeners();
			}

			_backspaceButton?.onClick.RemoveAllListeners();
			OnBackspaceButtonClick = null;
			OnClick = null;
			OnButtonUp = null;
		}

		private void OnDestroy()
		{
			RemoveListeners();
		}

		public void ChangeKeyboardType(List<List<KeyboardLetterData>> keyboardData)
		{
			var longestRowLettersCount = GetLongestRowLettersCount(keyboardData);
			_buttonsStateDataBySymbol = new Dictionary<char, KeyboardButtonStateData>();
			_creatorHelper.InitSizes(longestRowLettersCount, keyboardData.Count);
			_creatorHelper.ResizeRows(keyboardData, _keyboardRows);

			for (int i = 0; i < _keyboardRows.Count; i++)
			{
				var keyboardRow = _keyboardRows[i];
				keyboardRow.ReInit(keyboardData[i]);
				RegisterRowButtons(keyboardRow, keyboardData[i]);
			}
		}

		public void SetButtonUsedState(char symbol)
		{
			if (!TryGetButtonStateData(symbol, out var buttonStateData)) return;
			buttonStateData.State = KeyboardButtonState.Used;
			buttonStateData.LetterButton.SetInteractable(true);

			buttonStateData.LetterButton.SetBackgroundState(_greenColor, _pressedGreenColor, _originalTextColor,
				_originalTextColor);
		}

		public void SetButtonCompletedState(char symbol)
		{
			if (!TryGetButtonStateData(symbol, out var buttonStateData)) return;

			buttonStateData.State = KeyboardButtonState.Blocked;
			buttonStateData.LetterButton.SetInteractable(false);
			buttonStateData.LetterButton.SetBlockedState(_blockedColor, _blockedTextColor);
		}

		public void ResetAllButtonStates()
		{
			if (_buttonsStateDataBySymbol == null) return;

			foreach (var buttonStateData in _buttonsStateDataBySymbol.Values)
			{
				buttonStateData.State = KeyboardButtonState.Default;
				buttonStateData.LetterButton.SetInteractable(true);

				buttonStateData.LetterButton.ResetState(_originalColor, _originalTextColor, _pressedColor,
					_pressedTextColor);
			}
		}

		
		private bool TryGetButtonStateData(char symbol, out KeyboardButtonStateData buttonStateData)
		{
			buttonStateData = null;

			if (_buttonsStateDataBySymbol == null)
				return false;

			return _buttonsStateDataBySymbol.TryGetValue(symbol, out buttonStateData);
		}

		private void RegisterRowButtons(KeyboardRow keyboardRow, List<KeyboardLetterData> rowData)
		{
			var letters = keyboardRow.Letters;
			var lettersCount = Mathf.Min(letters.Count, rowData.Count);

			for (var letterIndex = 0; letterIndex < lettersCount; letterIndex++)
			{
				var letterButton = letters[letterIndex];
				var symbol = rowData[letterIndex].Letter.ToUpper();

				if (letterButton == null || string.IsNullOrEmpty(symbol))
					continue;

				_buttonsStateDataBySymbol[symbol[0]] = new KeyboardButtonStateData(letterButton);
				letterButton.ResetState(_originalColor, _originalTextColor, _pressedColor, _pressedTextColor);
			}
		}

		private static int GetLongestRowLettersCount(List<List<KeyboardLetterData>> keyboardData)
		{
			var longestRowLettersCount = 0;

			for (var i = 0; i < keyboardData.Count; i++)
			{
				longestRowLettersCount = Mathf.Max(longestRowLettersCount, keyboardData[i].Count);
			}

			return longestRowLettersCount;
		}
	}
}
