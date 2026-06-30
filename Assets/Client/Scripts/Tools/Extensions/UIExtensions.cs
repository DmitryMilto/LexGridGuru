using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Tools.Extensions
{
	public static class UIExtensions
	{
		public static void SetAlpha(this Graphic target, float alpha)
		{
			var color = target.color;
			color.a = alpha;
			target.color = color;
		}

		public static float GetNormalizedPositionForBottom(this ScrollRect scrollRect, RectTransform targetElement)
		{
			RectTransform content = scrollRect.content;
			RectTransform viewport = scrollRect.viewport;

			// 1. Вычисляем смещение контента
			float contentHeight = content.rect.height;
			float viewportHeight = viewport.rect.height;

			float elementBottomOffset = Mathf.Abs(targetElement.anchoredPosition.y)
										+ targetElement.rect.height;

			// 2. Расчет позиции скролла (в пикселях)
			float scrollPosition = elementBottomOffset - viewportHeight;

			// 3. Нормализация позиции
			float maxScroll = contentHeight - viewportHeight;

			return Mathf.Clamp01(1 - (scrollPosition / maxScroll));
		}

		public static float CalculateScrollNormalizedPosition(ScrollRect scrollRect, RectTransform content,
															  RectTransform target)
		{
			var contentHeight = content.rect.height;
			var viewportHeight = scrollRect.viewport.rect.height;
			var elementPosY = Mathf.Abs(target.anchoredPosition.y);
			var elementHeight = target.rect.height;
			var centerOffset = elementPosY - (viewportHeight - elementHeight) / 2f;
			var normalized = 1f - Mathf.Clamp01(centerOffset / (contentHeight - viewportHeight));

			return normalized;
		}

		public static async UniTask MoveScrollToElementAsync(ScrollRect scrollRect,
															 RectTransform content,
															 List<RectTransform> itemRects,
															 int index,
															 CancellationToken token,
															 bool animated = false)
		{
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, cancellationToken: token);

			if (index < 0 || index >= itemRects.Count)
				return;

			var targetRect = itemRects[index];

			if (targetRect == null)
				return;

			var targetNormalizedPos = CalculateScrollNormalizedPosition(scrollRect, content, targetRect);
			targetNormalizedPos = Mathf.Clamp01(targetNormalizedPos);

			if (animated)
			{
				var currentNormalized = scrollRect.verticalNormalizedPosition;

				await DOTween.To(() => currentNormalized, x => scrollRect.verticalNormalizedPosition = x,
								 targetNormalizedPos, 0.3f)
							 .SetEase(Ease.InOutQuad)
							 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: token);
			}
			else
			{
				scrollRect.verticalNormalizedPosition = targetNormalizedPos;
			}
		}
	}
}
