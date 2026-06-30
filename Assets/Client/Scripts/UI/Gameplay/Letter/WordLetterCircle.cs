using System.Threading;
using Client.Windows;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class WordLetterCircle : MonoBehaviour, IScaleCorrectable
	{
		[SerializeField] private Image _circleBackground;
		[SerializeField] private GameObject _crossIcon;
		[SerializeField] private Image _additionalCircleForCompleteAnimation;
		private Sequence _sequence;

		public void PrepareForAnimation()
		{
			_circleBackground.color = GameConstants.Colors.GAMEPLAY_GREEN_CIRCLE_COMPLETED;
		}

		public void Reset()
		{
			_sequence?.Kill();
			gameObject.transform.localScale = Vector3.zero;
		}

		public async UniTask AnimateCompleteAsync(CancellationToken token)
		{
			_sequence = DOTween.Sequence();

			_sequence.Append(transform.DOScale(Vector3.one, 0.2f));

			_sequence.Append(_additionalCircleForCompleteAnimation.transform
																  .DOScale(Vector3.one * 1.5f, 0.5f)
																  .SetEase(Ease.OutCirc));

			_sequence.Join(_additionalCircleForCompleteAnimation.DOFade(0, 0.8f));

			_sequence.Append(transform.DOScale(Vector3.zero, 0.5f)
									  .SetDelay(1f));

			await _sequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;

			ElementSizeHelper.ScaleOffsets(_circleBackground.rectTransform, scaleFactor);

			((RectTransform)transform).sizeDelta *= scaleFactor;
			((RectTransform)transform).anchoredPosition *= scaleFactor;
		}
	}
}
