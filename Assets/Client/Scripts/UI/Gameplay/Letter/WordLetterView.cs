using System;
using System.Threading;
using Client.Scripts.Data;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class WordLetterView : MonoBehaviour, IScaleCorrectable
	{
		[SerializeField] private WordLetterCell _wordLetterCell;
		[SerializeField] private WordLetterCircle _wordLetterCircle;
		[SerializeField] private TMP_Text _letterIndexText;
		[SerializeField] private Button _button;
		[SerializeField] private LayoutElement _layoutElement;

		[SerializeField] private RectTransform _hintSpineContainer;

		// @formatter:off
		[Header("Resize Values")]
		[SerializeField] private RectTransform _rectTransform;
		// @formatter:on

		private char _interchangeableSymbol;
		private Sequence _correctInputAnimationSequence;
		private Sequence _incorrectInputAnimationSequence;

		private bool HasInterchangeableSymbol => _interchangeableSymbol != LettersMapping.EMPTY_SYMBOL;

		private const int INCORRECT_INPUT_BLOCK_DURATION_MS = 500;

		public event Action<WordLetterView> OnLetterClicked;
		public event Action<WordLetterView> OnSymbolEntered;
		public event Action OnPlayTapSound;

		public int IndexInWord { get; private set; }
		public int Index { get; private set; }
		public int ProgressId { get; private set; }
		public char Symbol { get; private set; }

		public bool IsEmpty => Symbol == LettersMapping.EMPTY_SYMBOL;
		public bool IsResolved => IsCorrect || IsComplete;
		public bool IsInputBlocked { get; private set; }

		private bool IsCorrect { get; set; }
		public bool IsComplete { get; private set; }
		public bool IsSpecialSymbol { get; private set; }
		public LayoutElement LayoutElement => _layoutElement;
		public RectTransform HintSpineContainer => _hintSpineContainer;

		public void Init(LetterData data, int indexInWord)
		{
			Index = data.Index;
			IndexInWord = indexInWord;
			ProgressId = data.ProgressId;

			SetIndex(data.Index);
			ApplyOpenedStateIfRequired(data);
			_button.onClick.AddListener(CallLetterClicked);
		}

		public void SetLetterSymbol(char symbol)
		{
			if (IsSpecialSymbol) return;

			Symbol = symbol;

			if (IsComplete && _interchangeableSymbol != LettersMapping.EMPTY_SYMBOL)
				_wordLetterCell.SetSymbolText(_interchangeableSymbol);
			else
				_wordLetterCell.SetSymbolText(symbol);

			OnSymbolEntered?.Invoke(this);
		}

		public void Highlight()
		{
			if (IsSpecialSymbol) return;

			if (IsEmpty)
			{
				HighlightEmpty();

				return;
			}

			if (IsCorrect)
			{
				HighlightCorrect();

				return;
			}

			if (!IsEmpty && !IsResolved)
				HighlightIncorrect();
		}

		public void DisableQuestionIcon()
		{
			if (IsSpecialSymbol) return;
			_wordLetterCell.DisableQuestionIcon();
		}

		public void UnHighlight()
		{
			if (IsSpecialSymbol) return;

			if (IsEmpty)
			{
				UnHighlightEmpty();

				return;
			}

			if (IsCorrect)
			{
				UnHighlightCorrect();

				return;
			}

			if (!IsEmpty && !IsResolved)
				UnHighlightIncorrect();
		}

		public bool RemoveSymbol()
		{
			if (IsSpecialSymbol) return false;
			if (IsResolved) return false;
			if (IsEmpty) return false;

			Symbol = LettersMapping.EMPTY_SYMBOL;
			_wordLetterCell.RemoveSymbol();

			return true;
		}

		public void SetTextToLeftAlignment() => _wordLetterCell.SetTextToLeftAlignment();

		public void SetInteractable(bool isInteractable)
		{
			if (_button == null) return;
			_button.interactable = isInteractable;
		}

		private void CallLetterClicked()
		{
			if (IsSpecialSymbol || IsComplete) return;
			OnLetterClicked?.Invoke(this);
			OnPlayTapSound?.Invoke();
		}

		public void CallLetterSelectedByOneHandNavigation()
		{
			if (IsSpecialSymbol || IsComplete) return;
			OnLetterClicked?.Invoke(this);
		}

		private void OnDestroy()
		{
			ResetCorrectInputAnimation();
			ResetIncorrectInputAnimation();
			IsInputBlocked = false;
			OnPlayTapSound = null;
			_button.onClick.RemoveAllListeners();
		}

		public void SetCorrect()
		{
			if (IsSpecialSymbol || IsResolved) return;

			ResetIncorrectInputAnimation();
			IsCorrect = true;
			_wordLetterCell.SetCompleteColors();
		}

		public void SetComplete()
		{
			if (IsSpecialSymbol || IsComplete) return;

			ResetIncorrectInputAnimation();
			IsCorrect = true;
			IsComplete = true;
			_wordLetterCell.SetCompleteColors();
			_letterIndexText.gameObject.SetActive(false);
		}

		public void SetSpecialSymbol(char symbol)
		{
			IsSpecialSymbol = true;
			IsCorrect = true;
			IsComplete = true;
			Symbol = symbol;
			_wordLetterCell.SetSymbolText(symbol);
			_wordLetterCell.DisableElementsForSpecialSymbol();
			_wordLetterCircle.gameObject.SetActive(false);
			_button.onClick.RemoveAllListeners();
			_letterIndexText.gameObject.SetActive(false);
		}

		public void FillSymbolAfterComplete(char c)
		{
			Symbol = c;
			_wordLetterCell.FillSymbolAfterComplete(c);
		}

		public void SetIndex(int dataSymbol) => _letterIndexText.text = dataSymbol.ToString();

		public void SetInterchangeableSymbol(char letterDataSymbol) => _interchangeableSymbol = letterDataSymbol;

		public UniTask PlayCorrectInputAnimationAsync(CancellationToken cancellationToken) =>
			PlayScaleAnimationAsync(cancellationToken);

		public UniTask PlayWordFilledAnimationAsync(CancellationToken cancellationToken) =>
			PlayScaleAnimationAsync(cancellationToken);

		public UniTask PlayIncorrectInputAnimationAsync(CancellationToken cancellationToken) =>
			PlayIncorrectInputAnimationInternalAsync(cancellationToken);

		private async UniTask PlayScaleAnimationAsync(CancellationToken cancellationToken)
		{
			const float correctInputScaleUp = 1.08f;
			const float correctInputScaleDown = 0.98f;
			const float correctInputScaleUpDuration = 0.2f;
			const float correctInputScaleDownDuration = 0.1f;
			const float correctInputScaleResetDuration = 0.06f;

			if (IsSpecialSymbol) return;

			var animationTarget = transform;

			if (animationTarget == null) return;

			ResetCorrectInputAnimation();
			ResetIncorrectInputAnimation();

			_correctInputAnimationSequence = DOTween.Sequence();

			_correctInputAnimationSequence.Append(animationTarget.DOScale(correctInputScaleUp,
				correctInputScaleUpDuration).SetEase(Ease.OutQuad));

			_correctInputAnimationSequence.Append(animationTarget.DOScale(correctInputScaleDown,
				correctInputScaleDownDuration).SetEase(Ease.InOutQuad));

			_correctInputAnimationSequence.Append(animationTarget.DOScale(1f,
				correctInputScaleResetDuration).SetEase(Ease.OutQuad));

			try
			{
				await _correctInputAnimationSequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
					cancellationToken);
			}
			catch (OperationCanceledException)
			{
				// Expected when the letter view is destroyed or the animation is replaced.
			}
			finally
			{
				if (_correctInputAnimationSequence == null || !_correctInputAnimationSequence.IsActive())
					animationTarget.localScale = Vector3.one;
			}
		}

		private async UniTask PlayIncorrectInputAnimationInternalAsync(CancellationToken cancellationToken)
		{
			const float incorrectInputShakeOffsetLarge = 8f;
			const float incorrectInputShakeOffsetSmall = 5f;
			const float incorrectInputShakeStartDuration = 0.10f;
			const float incorrectInputShakeMiddleDuration = 0.14f;
			const float incorrectInputShakeEndDuration = 0.13f;
			const float incorrectInputShakeReturnDuration = 0.11f;

			if (IsSpecialSymbol) return;

			var animationTarget = _wordLetterCell.LetterTransformForAnimation;

			if (animationTarget == null) return;

			ResetIncorrectInputAnimation();
			_incorrectInputAnimationSequence = DOTween.Sequence();

			IsInputBlocked = true;

			_incorrectInputAnimationSequence.Append(animationTarget.DOAnchorPosX(-incorrectInputShakeOffsetLarge,
				incorrectInputShakeStartDuration).SetEase(Ease.OutQuad));

			_incorrectInputAnimationSequence.Append(animationTarget.DOAnchorPosX(incorrectInputShakeOffsetLarge,
				incorrectInputShakeMiddleDuration).SetEase(Ease.InOutQuad));

			_incorrectInputAnimationSequence.Append(animationTarget.DOAnchorPosX(-incorrectInputShakeOffsetSmall,
				incorrectInputShakeEndDuration).SetEase(Ease.InOutQuad));

			_incorrectInputAnimationSequence.Append(animationTarget.DOAnchorPosX(incorrectInputShakeOffsetSmall,
				incorrectInputShakeEndDuration).SetEase(Ease.InOutQuad));

			_incorrectInputAnimationSequence.Append(animationTarget.DOAnchorPosX(0f,
				incorrectInputShakeReturnDuration).SetEase(Ease.OutQuad));

			try
			{
				await UniTask.WhenAll(_incorrectInputAnimationSequence.ToUniTask(
						TweenCancelBehaviour.KillAndCancelAwait,
						cancellationToken),
					UniTask.Delay(INCORRECT_INPUT_BLOCK_DURATION_MS, cancellationToken: cancellationToken));
			}
			catch (OperationCanceledException)
			{
				// Expected when the letter view is destroyed or the animation is replaced.
			}
			finally
			{
				IsInputBlocked = false;

				if (_incorrectInputAnimationSequence == null || !_incorrectInputAnimationSequence.IsActive())
					animationTarget.anchoredPosition = Vector2.zero;
			}
		}

		public void HighlightEmptyForFontPopup() => _wordLetterCell.HighlightEmpty();
		private void HighlightEmpty() => _wordLetterCell.HighlightEmpty();

		private void HighlightCorrect() => _wordLetterCell.HighlightCorrect();

		private void HighlightIncorrect() => _wordLetterCell.HighlightIncorrect();

		private void UnHighlightEmpty() => _wordLetterCell.UnHighlightEmpty();

		private void UnHighlightCorrect() => _wordLetterCell.UnHighlightCorrect();

		private void UnHighlightIncorrect() => _wordLetterCell.UnHighlightIncorrect();

		public async UniTask AnimateCompleteAsync()
		{
			if (IsSpecialSymbol) return;
			ResetCorrectInputAnimation();

			_letterIndexText.gameObject.SetActive(false);

			_wordLetterCircle.transform.localScale = Vector3.zero;
			_wordLetterCircle.PrepareForAnimation();

			_wordLetterCircle.gameObject.SetActive(true);

			await _wordLetterCircle.AnimateCompleteAsync(_wordLetterCircle.GetCancellationTokenOnDestroy());
		}

		public void ResetProgress(LetterData data)
		{
			if (IsSpecialSymbol) return;

			ResetCorrectInputAnimation();
			ResetIncorrectInputAnimation();
			IsCorrect = false;
			IsComplete = false;
			Symbol = LettersMapping.EMPTY_SYMBOL;

			_letterIndexText.gameObject.SetActive(true);
			_wordLetterCircle.Reset();
			_wordLetterCell.RemoveSymbol();
			UnHighlightEmpty();
			ApplyOpenedStateIfRequired(data);
		}

		private void ApplyOpenedStateIfRequired(LetterData data)
		{
			if (!data.IsOpened) return;
			if (data.Symbol == LettersMapping.EMPTY_SYMBOL) return;

			Symbol = data.Symbol;
			IsCorrect = true;
			IsComplete = false;
			_wordLetterCell.SetSymbolText(data.Symbol);
			_wordLetterCell.SetCompleteColors();
		}

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;

			_layoutElement.minWidth *= scaleFactor;

			_rectTransform.sizeDelta = new Vector2(_rectTransform.rect.width * scaleFactor,
				_rectTransform.rect.height * scaleFactor);

			_wordLetterCell.CorrectSizeIfRequired(scaleFactor);
			_wordLetterCircle.CorrectSizeIfRequired(scaleFactor);
			_letterIndexText.fontSize *= scaleFactor;
			_letterIndexText.rectTransform.SetAnchorPositionY(_letterIndexText.rectTransform.anchoredPosition.y * scaleFactor);
		}

		public void PrepareToHintAnimation() => _wordLetterCell.SetLetterColor(Color.white);

		public void CompleteAfterHintAnimation() =>
			_wordLetterCell.SetLetterColor(GameConstants.Colors.GAMEPLAY_WORD_LETTER_VIEW_BLACK);

		private void ResetCorrectInputAnimation()
		{
			_correctInputAnimationSequence?.Kill();
			_correctInputAnimationSequence = null;

			var animationTarget = transform;

			if (animationTarget != null)
				animationTarget.localScale = Vector3.one;
		}

		private void ResetIncorrectInputAnimation()
		{
			_incorrectInputAnimationSequence?.Kill();
			_incorrectInputAnimationSequence = null;

			var animationTarget = _wordLetterCell.LetterTransformForAnimation;

			if (animationTarget != null)
				animationTarget.anchoredPosition = Vector2.zero;
		}
	}
}
