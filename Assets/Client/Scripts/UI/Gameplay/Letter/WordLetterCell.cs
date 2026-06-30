using Client.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class WordLetterCell : MonoBehaviour, IScaleCorrectable
	{
		[SerializeField] private Image _background;
		[SerializeField] private Image _shadow;
		[SerializeField] private Image _lineFrame;
		[SerializeField] private Image _choiceLineFrame;
		[SerializeField] private Image _questionIcon;
		[SerializeField] private TMP_Text _letter;

		public RectTransform LetterTransformForAnimation => _letter.rectTransform;

		public void SetSymbolText(char symbol)
		{
			_letter.text = char.ToUpper(symbol).ToString();
			_questionIcon.gameObject.SetActive(false);
		}

		public void DisableElementsForSpecialSymbol()
		{
			_questionIcon.gameObject.SetActive(false);
			_background.gameObject.SetActive(false);
			_lineFrame.gameObject.SetActive(false);
			_choiceLineFrame.gameObject.SetActive(false);
			_shadow.gameObject.SetActive(false);
		}

		public void SetCompleteColors()
		{
			_lineFrame.color = GameConstants.Colors.GAMEPLAY_BLUE_BORDER;
			_background.color = GameConstants.Colors.GAMEPLAY_BLUE_BACKGROUND;
			_shadow.color = GameConstants.Colors.GAMEPLAY_BLUE_SHADOW;
			if (_questionIcon.isActiveAndEnabled) _questionIcon.gameObject.SetActive(false);
		}

		public void FillSymbolAfterComplete(char c) => _letter.text = char.ToUpper(c).ToString();

		public void RemoveSymbol()
		{
			_letter.text = null;
			HighlightEmpty();
			_questionIcon.gameObject.SetActive(true);
		}

		private void ShowDefaultFrame()
		{
			_choiceLineFrame.gameObject.SetActive(false);
			_lineFrame.gameObject.SetActive(true);
		}

		private void ApplyHighlightColors()
		{
			_background.color = GameConstants.Colors.GAMEPLAY_ORANGE_BACKGROUND;
			_choiceLineFrame.color = GameConstants.Colors.GAMEPLAY_ORANGE_BORDER;
			_questionIcon.color = GameConstants.Colors.GAMEPLAY_ORANGE_BORDER;
		}

		private void ApplyCompletedState()
		{
			ShowDefaultFrame();
			SetCompleteColors();
		}

		private void ApplyIncorrectState()
		{
			_background.color = GameConstants.Colors.INCORRECT_CELL_BACKGROUND_COLOR;
			_lineFrame.color = GameConstants.Colors.INCORRECT_BORDER_COLOR;
			_choiceLineFrame.color = GameConstants.Colors.INCORRECT_BORDER_COLOR;
			_shadow.color = GameConstants.Colors.INCORRECT_SHADOW_COLOR;
		}

		public void UnHighlightEmpty()
		{
			ShowDefaultFrame();
			_background.color = Color.white;
			_lineFrame.color = GameConstants.Colors.GAMEPLAY_GRAY_BORDER;
			_choiceLineFrame.color = GameConstants.Colors.GAMEPLAY_GRAY_BORDER;
			_questionIcon.color = GameConstants.Colors.GAMEPLAY_GRAY_QUESTION;
			_shadow.color = GameConstants.Colors.GAMEPLAY_GRAY_SHADOW;
			_shadow.gameObject.SetActive(true);

			_questionIcon.gameObject.SetActive(true);
		}

		public void UnHighlightCompleted()
		{
			ApplyCompletedState();
		}

		public void UnHighlightCorrect()
		{
			ApplyCompletedState();
			_shadow.gameObject.SetActive(true);
		}

		public void UnHighlightIncorrect()
		{
			ShowDefaultFrame();
			ApplyIncorrectState();
			_shadow.gameObject.SetActive(true);
		}

		public void DisableQuestionIcon() => _questionIcon.gameObject.SetActive(false);
		public void EnableQuestionIcon() => _questionIcon.gameObject.SetActive(true);

		public void HighlightEmpty()
		{
			ApplyHighlightColors();
			_choiceLineFrame.gameObject.SetActive(true);
			_shadow.gameObject.SetActive(false);
			_lineFrame.gameObject.SetActive(false);
		}

		public void HighlightCorrect()
		{
			ApplyHighlightColors();
			_shadow.gameObject.SetActive(false);
			_lineFrame.gameObject.SetActive(false);
			_choiceLineFrame.gameObject.SetActive(true);
		}

		public void HighlightIncorrect()
		{
			ApplyIncorrectState();
			_shadow.gameObject.SetActive(false);
			_lineFrame.gameObject.SetActive(false);
			_choiceLineFrame.gameObject.SetActive(true);
		}

		public void HighlightComplete()
		{
			ApplyHighlightColors();
			_lineFrame.color = GameConstants.Colors.GAMEPLAY_ORANGE_BORDER;
			_shadow.color = GameConstants.Colors.GAMEPLAY_ORANGE_BACKGROUND;

			_lineFrame.gameObject.SetActive(true);
			_shadow.gameObject.SetActive(true);
		}

		public void SetTextToLeftAlignment()
		{
			_letter.alignment = TextAlignmentOptions.Left;
		}

		public void SetLetterColor(Color color) => _letter.color = color;

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;
			ElementSizeHelper.ScaleOffsets(_questionIcon.rectTransform, scaleFactor);

			_letter.fontSize *= scaleFactor;
			var choiceLineFrameOffsetMin = _choiceLineFrame.rectTransform.offsetMin;
			choiceLineFrameOffsetMin.y *= scaleFactor;
			_choiceLineFrame.rectTransform.offsetMin = choiceLineFrameOffsetMin;
		}
	}
}
