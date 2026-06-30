using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	[RequireComponent(typeof(RectTransform))]
	public abstract class ATopPanel : MonoBehaviour
	{
		[SerializeField] protected CanvasGroup _canvasGroup;
		[SerializeField] protected RectTransform _containerRectTransform;
		[SerializeField] protected Button _settingsButton;

		public CanvasGroup CanvasGroup => _canvasGroup;
		public Button SettingsButton => _settingsButton;
		public RectTransform ContainerRectTransform => _containerRectTransform;

		public virtual void PrepareToAppearAnimation(float offsetY = 300) =>
			_containerRectTransform?.SetAnchorPositionY(_containerRectTransform.anchoredPosition.y + offsetY);
		
		public Tween ShowByAlphaAsync(float duration) => DoFade(1, duration);
		public Tween HideByAlphaAsync(float duration) => DoFade(0, duration);
		private Tween DoFade(float targetValue, float duration) => _canvasGroup.DOFade(targetValue, duration);

		public async UniTask ShowByAlphaAsync(float duration, CancellationToken token) =>
			await DoFade(1, duration, token);

		public async UniTask HideByAlphaAsync(float duration, CancellationToken token) =>
			await DoFade(0, duration, token);

		private async UniTask DoFade(float targetValue, float duration, CancellationToken token) =>
			await _canvasGroup.DOFade(targetValue, duration)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		
		public virtual Tween AppearFromTop(float duration) => _containerRectTransform?.DOAnchorPosY(0, duration);

		public virtual Tween HideToTop(float duration, float offsetY = 300) =>
			_containerRectTransform?.DOAnchorPosY(_containerRectTransform.anchoredPosition.y + offsetY, duration);

		public virtual async UniTask AppearFromTop(float duration, CancellationToken token) =>
			await AppearFromTop(duration).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

		public virtual async UniTask HideToTop(float duration, CancellationToken token, float offsetY = 300f) =>
			await HideToTop(duration, offsetY).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

		protected virtual void RemoveAllListeners()
		{
			_settingsButton?.onClick.RemoveAllListeners();
		}

		private void OnDestroy()
		{
			RemoveAllListeners();
		}
	}
}
