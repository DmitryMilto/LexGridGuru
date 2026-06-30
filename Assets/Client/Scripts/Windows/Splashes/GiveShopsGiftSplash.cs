using System;
using Client.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using Severex.Spine;
using TMPro;
using UnityEngine;

namespace Client.Scripts.Windows.Splashes
{
	public class GiveShopsGiftSplash : BaseWindowAnimatedMultiple
	{
		[SerializeField] private SpineAnimator _giftSpine;
		[SerializeField] private CanvasGroup _giftCanvas;

		[Header("Hint")]
		[SerializeField] private CanvasGroup _hintContainer;

		[SerializeField] private RectTransform _hintContainerTransform;

		[SerializeField] private TextMeshProUGUI _hintText;

		[Header("Rays")]
		[SerializeField] private ShineRotator _shineRotator;

		private float jumpHeight = 400f;
		private float duration = 0.6f;

		public event Action OnPlatSoundSfx;

		public void Initialize(int count)
		{
			var format = count > 1
							 ? count > 2 ? LockitKey.PLUS_HINT_COUNT_2 : LockitKey.PLUS_HINT_COUNT_1
							 : LockitKey.PLUS_HINT_COUNT;

			_hintText.text = string.Format(format.Translate(), count);
			PrepareForShow();
		}

		private void PrepareForShow()
		{
			_hintContainer.alpha = 0f;
			_hintContainerTransform.localScale = Vector3.zero;
		}

		public override Sequence Show()
		{
			var seq = DOTween.Sequence();
			seq.Append(base.Show());
			seq.AppendCallback(() => ShowAsync().Forget());

			return seq;
		}

		private async UniTask ShowAsync()
		{
			_shineRotator.Play();
			_giftSpine.SetAnimation(0, _giftSpine.HasAnimationsReferenceAssets[0], false);
			OnPlatSoundSfx?.Invoke();
			DDebug.Log("GiveShopsGiftSplash ShowAsync started");
			await UniTask.Delay(TimeSpan.FromSeconds(2.3f), cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			var seqUp = DOTween.Sequence();

			seqUp.Join(_hintContainerTransform
					   .DOAnchorPosY(_hintContainerTransform.anchoredPosition.y + jumpHeight, duration)
					   .SetEase(Ease.OutExpo));

			seqUp.Join(_hintContainerTransform.DOScale(1f, duration).SetEase(Ease.OutExpo));
			seqUp.Join(_hintContainer.DOFade(1f, duration));

			await seqUp.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, _canvas.GetCancellationTokenOnDestroy());

			var fadeGift = _giftCanvas.DOFade(0, duration / 2).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				_canvas.GetCancellationTokenOnDestroy());

			var fadeHint = _hintContainer.DOFade(1f, duration / 2)
										 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
											 _canvas.GetCancellationTokenOnDestroy());

			await UniTask.Delay(TimeSpan.FromSeconds(0.5f), cancellationToken: _canvas.GetCancellationTokenOnDestroy());
			await UniTask.WhenAll(fadeGift, fadeHint);
			CloseNative();
		}

		private void OnDestroy()
		{
			OnPlatSoundSfx = null;
			_shineRotator.Stop();
		}
	}
}
