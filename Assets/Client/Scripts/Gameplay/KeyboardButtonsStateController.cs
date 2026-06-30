using System.Collections.Generic;
using Client.Windows;

namespace Client.Scripts.Gameplay
{
	public class KeyboardButtonsStateController
	{
		private readonly HashSet<char> _completedLetters = new();
		private readonly HashSet<char> _correctLetters = new();
		protected GameWindow _gameWindow;

		public void UpdateKeyboardButtonStateIfRequired(char letter, bool isComplete)
		{
			if (isComplete)
			{
				SetCompletedLetters(letter);
			}
			else
			{
				SetCorrectLetters(letter);
			}
		}

		public void Init(GameWindow gameWindow)
		{
			Reset();
			_gameWindow = gameWindow;
		}

		public void InitProgress(ThemeLevelProgressData levelProgressData)
		{
			if (_gameWindow == null || levelProgressData == null) return;

			foreach (var progressId in levelProgressData.CompletedLettersIndexes)
			{
				if (_gameWindow.TryGetLetterViewByProgressId(progressId, out var letterView))
				{
					TryUpdateButtonState(letterView);

					continue;
				}

				if (!_gameWindow.AllLetterViews.TryGetValue(progressId, out var letterViews))
					continue;

				foreach (var fallbackLetterView in letterViews)
				{
					TryUpdateButtonState(fallbackLetterView);
				}
			}
		}

		public virtual void InitFromBoardState()
		{
			if (_gameWindow == null) return;

			foreach (var letterViews in _gameWindow.AllLetterViews.Values)
			{
				foreach (var letterView in letterViews)
				{
					TryUpdateButtonState(letterView);
				}
			}
		}

		public void Reset()
		{
			_completedLetters.Clear();
			_correctLetters.Clear();
		}

		private void TryUpdateButtonState(WordLetterView letterView)
		{
			if (letterView == null || !letterView.IsResolved) return;

			UpdateKeyboardButtonStateIfRequired(letterView.Symbol, letterView.IsComplete);
		}

		protected void SetCompletedLetters(char letter)
		{
			var success = _completedLetters.Add(letter);
			if (success) _gameWindow.KeyboardView.SetButtonCompletedState(letter);
		}

		protected void SetCorrectLetters(char letter)
		{
			var success = _correctLetters.Add(letter);
			if (success) _gameWindow.KeyboardView.SetButtonUsedState(letter);
		}
	}
}
