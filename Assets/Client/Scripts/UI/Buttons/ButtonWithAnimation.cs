using System;
using System.Threading;
using ClientMigration.Scripts.UI.Elements;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.UI.Buttons
{
	public class ButtonWithAnimation : AnimatedButton
	{
		[SerializeField] private TextMeshProUGUI _textButton;
		[SerializeField] private Image _backgroundImage;

		public void SetInteractable(bool interactable)
		{
			_canvasGroup.interactable = interactable;
			_canvasGroup.blocksRaycasts = interactable;
		}

		public void SetColorBackground(Color color)
		{
			if (_backgroundImage != null)
				_backgroundImage.color = color;
		}

		public async UniTask SetColorBackgroundAsync(Color color, float duration, CancellationToken token,
													 float delay = 0, Ease ease = Ease.OutExpo)
		{
			if (_backgroundImage == null) return;

			try
			{
				var back = _backgroundImage.DOColor(color, duration).SetDelay(delay).SetEase(ease)
										   .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

				await UniTask.WhenAll(back);
			}
			catch (OperationCanceledException)
			{
				SetColorBackground(color);
			}
		}

		public void SetColorText(Color color)
		{
			if (_textButton != null)
				_textButton.color = color;
		}

		public async UniTask SetColorTextAsync(Color color, float duration, CancellationToken token,
											   float delay = 0, Ease ease = Ease.OutExpo)
		{
			if (_textButton == null) return;

			try
			{
				await UniTask.WhenAll(_textButton.DOColor(color, duration).SetDelay(delay).SetEase(ease)
												 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token));
			}
			catch (OperationCanceledException)
			{
				SetColorText(color);
			}
		}

		public async UniTask SwitchTextAsync(string newText, float duration, CancellationToken token,
											 float delay = 0, Ease ease = Ease.OutExpo)
		{
			if (_textButton == null)
				return;

			try
			{
				await UniTask.WhenAll(_textButton.DOFade(0f, duration / 2).SetDelay(delay).SetEase(ease)
												 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token));

				_textButton.text = newText;

				await UniTask.WhenAll(_textButton.DOFade(1f, duration / 2).SetEase(ease)
												 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token));
			}
			catch (OperationCanceledException)
			{
				_textButton.text = newText;
				_textButton.color = new Color(_textButton.color.r, _textButton.color.g, _textButton.color.b, 1f);
			}
		}

		public Tween GetAppearTween(float duration, float delay = 0, bool show = true, Ease easy = Ease.OutExpo)
		{
			var value = show ? 1f : 0f;
			var sequence = DOTween.Sequence();

			sequence.Join(_rectTransform
						  .DOScale(value, duration)
						  .SetDelay(delay)
						  .SetEase(easy));

			sequence.Join(_canvasGroup
						  .DOFade(value, duration)
						  .SetDelay(delay)
						  .SetEase(easy));

			return sequence;
		}

		public async UniTask GetAppearAsync(float duration, CancellationToken token, float delay = 0, bool show = true,
											Ease easy = Ease.OutExpo)
		{
			_canvasGroup.interactable = false;

			await GetAppearTween(duration, delay, show, easy).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				token);

			_canvasGroup.interactable = show;
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			SetScale(true).Forget();
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			SetScale(false).Forget();
		}

		private async UniTask SetScale(bool active)
		{
			await transform.DOScale(active ? 1.1f : 1f, 0.1f).SetEase(Ease.OutExpo)
						   .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait);
		}

		public override void PrepareForAppearAnimation()
		{
			base.PrepareForAppearAnimation();
			_canvasGroup.interactable = false;
		}
	}
}
