using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Buttons
{
	public class ButtonWithScaled : Button
	{
		private Sequence _animation;

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			if (!gameObject.activeInHierarchy)
				return;

			base.DoStateTransition(state, instant);

			var scale = 1f;

			switch (state)
			{
				case SelectionState.Pressed:
					scale = 0.85f;

					break;
				default:
					scale = 1;

					break;
			}

			StartScaleTween(scale, instant);
		}
		protected override void InstantClearState()
		{
			base.InstantClearState();
			image.transform.localScale = Vector3.one;
		}

		private void StartScaleTween(float scale, bool instant)
		{
			_animation?.Kill();
			_animation = DOTween.Sequence();
			_animation.Append(image.transform.DOScale(scale, instant ? 0f : 0.3f));
		}

		protected override void OnDestroy()
		{
			_animation?.Kill();
		}
	}
}
