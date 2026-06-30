using TMPro;
using UnityEngine;

namespace Client.Scripts.Gameplay
{
	public class PresetChanger : MonoBehaviour
	{
		[SerializeField] private GameObject _defaultPresetContainer;
		[SerializeField] private GameObject _bigPresetContainer;

		[SerializeField] private RectTransform _defaultQuestionContainer;
		[SerializeField] private RectTransform _defaultAnswerContainer;

		[SerializeField] private RectTransform _bigQuestionContainer;
		[SerializeField] private RectTransform _bigAnswerContainer;

		[SerializeField] private TMP_Text _question;
		[SerializeField] private RectTransform _answer;

		public void ChangePreset(bool isBig)
		{
			if (isBig)
			{
				_question.rectTransform.SetParent(_bigQuestionContainer);
				_question.rectTransform.SetSiblingIndex(1);
				_answer.SetParent(_bigAnswerContainer);
				_answer.SetSiblingIndex(3);
				_question.alignment = TextAlignmentOptions.Center;
				_answer.pivot = Vector2.one / 2;
			}
			else
			{
				_question.rectTransform.SetParent(_defaultQuestionContainer);
				_answer.SetParent(_defaultAnswerContainer);
				_question.alignment = TextAlignmentOptions.Left;
				_answer.anchorMin = new Vector2(0, 0.5f);
				_answer.anchorMax = new Vector2(0, 0.5f);
				_answer.pivot = new Vector2(0, 0.5f);
				_answer.anchoredPosition = Vector2.zero;
			}

			_defaultPresetContainer.gameObject.SetActive(!isBig);
			_bigPresetContainer.gameObject.SetActive(isBig);
		}
	}
}
