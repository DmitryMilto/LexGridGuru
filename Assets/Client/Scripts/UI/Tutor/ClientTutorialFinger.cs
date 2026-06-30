using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Client.UI.Tutor
{
	[RequireComponent(typeof(Canvas))]
	public class ClientTutorialFinger : MonoBehaviour
	{
		[SerializeField] private CanvasGroup canvasGroup;
		[SerializeField] private Canvas _canvas;
		private Tween _moveTween;
		protected bool _isRotated;

		public void SetPosition(Vector3 worldPosition, bool rotate)
		{
			_isRotated = rotate;

			transform.rotation =
				rotate ? Quaternion.Euler(0, 180, 0) : Quaternion.identity;

			transform.position = worldPosition;
		}

		public CanvasGroup CanvasGroup => canvasGroup;
		public void ShowFast() => canvasGroup.alpha = 1;
		public void HideFast() => canvasGroup.alpha = 0;

		public async UniTask ShowAsync(float duration, CancellationToken token, Ease ease = default)
		{
			await canvasGroup.DOFade(1, duration)
							 .SetEase(ease)
							 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public async UniTask HideAsync(float duration, CancellationToken token, Ease ease = default)
		{
			await canvasGroup.DOFade(0, duration)
							 .SetEase(ease)
							 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public async UniTask ActivateMoveAnimation(float duration, CancellationToken token, float distance = 50f)
		{
			var position = new Vector2(_isRotated ? transform.position.x - distance : transform.position.x + distance,
				transform.position.y - distance);

			_moveTween = transform.DOMove(position, duration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
			await _moveTween.WithCancellation(token);
		}

		public void DeactivateMoveAnimation() => _moveTween?.Kill();

		private void OnDestroy()
		{
			DeactivateMoveAnimation();
		}
	}
}
