using Severex.Core.Tools;

namespace Client.Scripts.Gameplay
{
	public class TutorialKeyboardButtonsStateController : KeyboardButtonsStateController
	{
		private bool _isUsedStateVisualEnabled;
		public override void InitFromBoardState()
		{
			DDebug.Log($"[TutorialKeyboardButtonsStateController] InitFromBoardState");
			if (_gameWindow == null) return;

			if (_isUsedStateVisualEnabled)
			{
				DDebug.Log($"[TutorialKeyboardButtonsStateController] SetUsedStateVisualEnabled true");
				base.InitFromBoardState();
				return;
			}

			foreach (var letterViews in _gameWindow.AllLetterViews.Values)
			{
				foreach (var letterView in letterViews)
				{
					if (letterView == null || letterView.IsEmpty) continue;

					if (!letterView.IsComplete) continue;
					DDebug.Log($"[TutorialKeyboardButtonsStateController] SetUsedStateVisualEnabled false {letterView.Symbol}");
					SetCompletedLetters(letterView.Symbol);
				}
			}
		}
		
		public void SetUsedStateVisualEnabled(bool enabled)
		{
			_isUsedStateVisualEnabled = enabled;
		}
	}
}
