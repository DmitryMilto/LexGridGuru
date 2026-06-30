using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	public class ScrollBarHideAnimation : MonoBehaviour
	{
		private const float VELOCITY_THRESHOLD = 5f;
		private const float DURATION = 0.3f;
		private const float DELAY = 0.5f;

		[SerializeField] private ScrollRect _scrollRect;
		[SerializeField] private Image _handle;

		private Tween _fadeTween;

		private bool _isScrolling;

		public void InitAnimation()
		{
			_scrollRect.onValueChanged.AddListener(ChangeValueHandler);
			StartHideScrollBarHandle();
		}

		private void StartHideScrollBarHandle()
		{
			if (_handle == null) return;

			_fadeTween?.Kill();

			_fadeTween = _handle
						 .DOFade(0, DURATION)
						 .SetDelay(DELAY);
		}

		private void ChangeValueHandler(Vector2 arg)
		{
			if (_scrollRect.velocity.y is > VELOCITY_THRESHOLD or < -VELOCITY_THRESHOLD)
			{
				if (_isScrolling) return;
				_isScrolling = true;

				_fadeTween?.Kill();

				if (_handle != null)
					_handle.SetAlpha(1);
			}
			else
			{
				if (_isScrolling != true) return;

				_isScrolling = false;
				StartHideScrollBarHandle();
			}
		}

		private void OnDestroy()
		{
			_fadeTween?.Kill();
			_fadeTween = null;
			_scrollRect?.onValueChanged.RemoveAllListeners();
		}
	}
}
