using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	public class CustomSlider : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField] private Image fill;

		[Header("Points")]
		[SerializeField] private Image leftPoint;

		[SerializeField] private Image middlePoint;
		[SerializeField] private Image rightPoint;

		[Header("Colors")]
		[SerializeField] private Color activeColor = Color.green;

		[SerializeField] private Color inactiveColor = Color.gray;

		[Header("Animation")]
		[SerializeField] private float duration = 0.5f;

		private Sequence _sequence;

		private Sequence CreateProgressSequence(float currentValue, float targetValue)
		{
			_sequence = DOTween.Sequence();

			UpdateFill(targetValue);
			_sequence.Append(DOTween.To(() => currentValue,
				val => UpdateFill(val),
				targetValue,
				duration).SetEase(Ease.InOutQuad));

			var progressNotZero = targetValue > 0;
			middlePoint.gameObject.SetActive(progressNotZero);
			
			var pos = new Vector2(CalcEndX(targetValue), 0);

			_sequence.Join(middlePoint.rectTransform.DOAnchorPos(pos, duration)
									  .SetEase(Ease.InOutQuad));

			return _sequence;
		}

		public async UniTask SetProgressAsync(float currentValue, float targetValue, CancellationToken token)
		{
			targetValue = Mathf.Clamp01(targetValue);
			currentValue = Mathf.Clamp01(currentValue);

			if (Mathf.Approximately(currentValue, targetValue))
			{
				fill.fillAmount = targetValue;
				UpdateFill(targetValue);

				DDebug.Log(
					$"[CustomSlider] PlayProgressSequenceAsync: currentValue ({currentValue}) is approximately equal to targetValue ({targetValue}). No animation needed.");

				return;
			}

			_sequence?.Kill();

			_sequence = CreateProgressSequence(currentValue, targetValue);

			await _sequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			fill.fillAmount = targetValue;
			UpdateFill(targetValue);
		}

		public async UniTask SetProgressAsync(float progress, CancellationToken cancellationToken)
		{
			await UniTask.DelayFrame(2, cancellationToken: cancellationToken);
			SetProgress(progress);
		}
		
		public void SetProgress(float targetValue)
		{
			if (middlePoint == null) return;
			var progressNotZero = targetValue > 0;
			middlePoint.gameObject.SetActive(progressNotZero);

			var endPos = CalcEndX(targetValue);
			middlePoint.rectTransform.anchoredPosition = new Vector2(endPos, 0);
			UpdateFill(targetValue);
		}

		private float CalcEndX(float progress) =>
			progress * fill.rectTransform.rect.width - rightPoint.rectTransform.rect.width / 2;

		private void UpdateFill(float val)
		{
			fill.fillAmount = val;

			leftPoint.color = val > 0.01f ? activeColor : inactiveColor;

			rightPoint.color = val >= 0.99f ? activeColor : inactiveColor;

			middlePoint.color = val > 0.01f ? activeColor : inactiveColor;
		}

		private Vector2 GetPositionMiddlePoint(float targetValue)
		{
			var parentRect = fill.rectTransform.parent as RectTransform;

			var leftPos = parentRect.InverseTransformPoint(leftPoint.rectTransform.position);
			var rightPos = parentRect.InverseTransformPoint(rightPoint.rectTransform.position);

			var endPos = Vector2.Lerp(leftPos, rightPos, targetValue);

			return endPos;
		}
	}
}
