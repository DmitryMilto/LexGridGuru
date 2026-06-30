using System;
using System.Collections.Generic;
using Client.Scripts.Data;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class GameplayScrollElement : MonoBehaviour, IWordContainer, IScaleCorrectable
	{
		[SerializeField] private Image _background;
		[SerializeField] private TMP_Text _questionText;
		[SerializeField] protected WordView _wordView;
		[SerializeField] private Image _coloredBackground;

		[SerializeField] private PresetChanger _presetChanger;

		[SerializeField] private GameWindowSeparator _topSeparator;

		[SerializeField] private GameWindowSeparator _bottomSeparator;

		// @formatter:off
		[Header("Resize Values")]
		[SerializeField] private HorizontalLayoutGroup _defaultHorizontalLayoutGroup;
		[SerializeField] private LayoutElement _layoutElement;
		[SerializeField] private RectTransform _answerContainer;
		// @formatter:on

		public string Question { get; private set; }

		public event Action<WordLetterView> OnLetterSelected;
		public event Action<IWordContainer> OnWordFilled;
		public event Action OnPlayTapSound;

		public List<WordLetterView> AnswerLetterViews => _wordView.LetterViews;
		public WordView WordView => _wordView;

		public bool RedHighlightIsEnable { get; private set; }

		public void Init(QuestionData data, float scaleFactor)
		{
			Question = data.Question;
			_questionText.text = data.Question;
			_wordView.Init(data.WordData, scaleFactor);

			AddListener();
		}

		public void SetPreset(bool isBig) => ChangeElementPreset(isBig);

		protected virtual void AddListener()
		{
			_wordView.OnLetterSelected += CallOnLetterSelected;
			_wordView.OnPlayTapSound += CallOnPlayTapSound;
			_wordView.OnWordFilled += CallOnWordFilled;
		}

		protected void CallOnWordFilled() => OnWordFilled?.Invoke(this);
		private void CallOnPlayTapSound() => OnPlayTapSound?.Invoke();

		protected void CallOnLetterSelected(WordLetterView wordLetterView) => OnLetterSelected?.Invoke(wordLetterView);

		public void Highlight()
		{
			_topSeparator?.DisableA();
			_bottomSeparator?.DisableA();
			_background.color = Color.white;
			_background.gameObject.SetActive(true);
		}

		public void UnHighlight()
		{
			_topSeparator?.EnableA();
			_bottomSeparator?.EnableA();

			_background.gameObject.SetActive(false);
		}

		private void OnDestroy()
		{
			OnPlayTapSound = null;
		}

		public async UniTask AnimateWordFilledAsync()
		{
			_wordView.AnimateWordFilledAsync(this.GetCancellationTokenOnDestroy()).Forget();

			var color = GameConstants.Colors.GAMEPLAY_GREEN_BACKGROUND_COMPLETED;
			color.a = 0f;
			_coloredBackground.color = color;
			_coloredBackground.gameObject.SetActive(true);

			void SetDefaultBackgroundParams()
			{
				_coloredBackground.color = GameConstants.Colors.GAMEPLAY_RED_BACKGROUND;
				_coloredBackground.gameObject.SetActive(false);
			}

			var sequence = DOTween.Sequence();

			sequence.Append(_coloredBackground.DOFade(1, 0.3f));

			sequence.Append(_coloredBackground.DOFade(0, 0.3f)
											  .SetDelay(2.3f)
											  .SetEase(Ease.Linear)
											  .OnComplete(SetDefaultBackgroundParams));

			await sequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				_coloredBackground.GetCancellationTokenOnDestroy());
		}

		public void ResetProgress(WordData wordData)
		{
			WordView.ResetProgress(wordData);
			DisableRedHighlight();
		}

		public void EnableRedHighlight()
		{
			RedHighlightIsEnable = true;
			_coloredBackground.gameObject.SetActive(true);
		}

		public void DisableRedHighlight()
		{
			RedHighlightIsEnable = false;
			_coloredBackground.gameObject.SetActive(false);
		}

		public void ChangeFontSize(int fontSize)
		{
			_questionText.fontSize = fontSize;
		}

		public void ChangeElementPreset(bool isBig)
		{
			_presetChanger.ChangePreset(isBig);
		}

		public void UpdateQuestionText(string newQuestion)
		{
			Question = newQuestion;
			_questionText.text = newQuestion;
		}

		public void SetSeparators(GameWindowSeparator topSeparator, GameWindowSeparator bottomSeparator)
		{
			if (topSeparator) _topSeparator = topSeparator;
			if (bottomSeparator) _bottomSeparator = bottomSeparator;
		}

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;

			_questionText.fontSize *= scaleFactor;
			_layoutElement.minHeight *= scaleFactor;
			_answerContainer.SetAnchorPositionX(_answerContainer.anchoredPosition.x * scaleFactor);
			_answerContainer.SetWidth(_answerContainer.rect.width * scaleFactor);

			if (!_defaultHorizontalLayoutGroup.isActiveAndEnabled) return;

			var paddedRight = _defaultHorizontalLayoutGroup.padding.right;
			_defaultHorizontalLayoutGroup.padding.right = Mathf.RoundToInt(paddedRight * scaleFactor);
		}
	}
}
