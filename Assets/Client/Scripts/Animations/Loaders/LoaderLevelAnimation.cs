using DG.Tweening;
using Severex.Core.UI.Elements;
using UnityEngine;

namespace Client.Scripts.Animations.Loaders
{
	public class LoaderLevelAnimation : LoaderAnimation
	{
		public Transform[] points; // массив точек
		private float jumpHeight = 45f; // высота прыжка
		private float jumpDuration = 0.15f; // длительность прыжка
		private float delayBetween = 0.15f; // задержка между точками
		private float overshootPercent = 0.75f; // на сколько ниже от старта (50%)

		private Sequence seq;

		public override void Play()
		{
			seq = DOTween.Sequence();

			seq.AppendInterval(0.2f);

			for (var i = 0; i < points.Length; i++)
			{
				var rt = points[i] as RectTransform;
				var startPos = rt.anchoredPosition;
				var overshootY = startPos.y - (jumpHeight * overshootPercent);

				var jumpSeq = DOTween.Sequence()
									 .Append(rt.DOAnchorPosY(startPos.y + jumpHeight, jumpDuration)
											   .SetEase(Ease.OutQuad))
									 .Append(rt.DOAnchorPosY(overshootY, jumpDuration)
											   .SetEase(Ease.InQuad))
									 .Append(rt.DOAnchorPosY(startPos.y, jumpDuration)
											   .SetEase(Ease.OutQuad));

				seq.Insert(i * delayBetween, jumpSeq);
			}

			seq.SetLoops(int.MaxValue, LoopType.Restart);
		}

		public override void Stop()
		{
			seq?.Pause();
		}

		private void OnDestroy()
		{
			seq?.Kill();
		}
	}
}
