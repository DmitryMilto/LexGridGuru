using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
	public class AdBreakWindow : BaseWindow
	{
		private const float BACKGROUND_END_SCALE = 1f;
		private const float BACKGROUND_SCALE_DURATION = 0.32f;
		private const float ICON_FADE_DURATION = 0.2f;

		[SerializeField] private RectTransform _background;
		[SerializeField] private Image _coffeeIcon;

		private Action _onShowed;

		public void Initialize(Action onShowed)
		{
			_onShowed = onShowed;
		}

		public override void OnShowed()
		{
			base.OnShowed();
			PlayOpenAnimationAndCompleteAsync().Forget();
		}

		private async UniTask PlayOpenAnimationAsync()
		{
			if (_background == null || _coffeeIcon == null)
				return;

			_background.DOKill();
			_coffeeIcon.DOKill();

			var scaleTask = _background
							.DOScale(BACKGROUND_END_SCALE, BACKGROUND_SCALE_DURATION)
							.SetEase(Ease.OutQuad)
							.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, this.GetCancellationTokenOnDestroy());

			var fadeTask = _coffeeIcon
						   .DOFade(1f, ICON_FADE_DURATION)
						   .SetEase(Ease.OutSine)
						   .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, this.GetCancellationTokenOnDestroy());

			await UniTask.WhenAll(scaleTask, fadeTask);
		}

		private async UniTaskVoid PlayOpenAnimationAndCompleteAsync()
		{
			await PlayOpenAnimationAsync();

			var callback = _onShowed;
			_onShowed = null;
			callback?.Invoke();
		}

		private void OnDestroy()
		{
			_background?.DOKill();
			_coffeeIcon?.DOKill();
			_onShowed = null;
		}
	}
}
