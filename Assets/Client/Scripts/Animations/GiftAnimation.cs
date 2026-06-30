using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;

namespace Client.Scripts.Animations
{
	public class GiftAnimation : MonoBehaviour
	{
		[SerializeField] private SkeletonGraphic _giftSpine;
		[SerializeField] private RectTransform _rectTransform;
		[SerializeField] private CanvasGroup _canvasGroup;

		public async UniTask AppearAsync(CancellationToken token)
		{
			_canvasGroup.alpha = 0;
			_canvasGroup.gameObject.SetActive(true);

			await DOTween.Sequence()
						 .Append(_canvasGroup.DOFade(1, 0.4f).SetEase(Ease.OutBack))
						 .Join(transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack))
						 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			// TODO: можно включить idle-анимацию "закрытого состояния"
		}

		public async UniTask OpenAsync(CancellationToken token)
		{
			_giftSpine.AnimationState.SetAnimation(0, "small_box_tutor", false);
			await UniTask.Delay(TimeSpan.FromSeconds(0.3f), cancellationToken: token);
		}

		public async UniTask HideBoxAsync(CancellationToken token)
		{
			await DOTween.Sequence()
						 .Append(_canvasGroup.DOFade(0, 0.2f).SetEase(Ease.OutBack))
						 .Join(transform.DOScale(0.5f, 0.2f).SetEase(Ease.OutBack))
						 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			gameObject.SetActive(false);
		}

		public Sequence HideBoxSequence()
		{
			var sequence = DOTween.Sequence();

			sequence.Append(_canvasGroup.DOFade(0, 0.2f).SetEase(Ease.OutBack))
					.Join(transform.DOScale(0.5f, 0.2f).SetEase(Ease.OutBack)) ;

			return sequence;
		}
	}
}
