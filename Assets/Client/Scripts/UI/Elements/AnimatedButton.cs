using System.Threading;
using Client.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	[RequireComponent(typeof(CanvasGroup))]
	public class AnimatedButton : Button, IAppearable
	{
		[Header("Animated Button Settings")]
		[SerializeField] protected RectTransform _rectTransform;

		[SerializeField] protected CanvasGroup _canvasGroup;

		protected override void Awake()
		{
			base.Awake();
			_rectTransform = GetComponent<RectTransform>();
			_canvasGroup = GetComponent<CanvasGroup>();
		}

		public Tween GetAppearTween(float duration, float delay = 0)
		{
			var sequence = DOTween.Sequence();

			sequence.Join(_rectTransform
						  .DOScale(1f, duration)
						  .SetDelay(delay));

			sequence.Join(_canvasGroup
						  .DOFade(1f, duration)
						  .SetDelay(delay));

			return sequence;
		}

		public virtual void PrepareForAppearAnimation()
		{
			_rectTransform.localScale = Vector2.zero;
			_canvasGroup.alpha = 0f;
		}
	}
}
