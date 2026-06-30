using System;
using DG.Tweening;
using Severex.Core.Windows;

namespace Client.Scripts.Windows.Popovers
{
	public class ABringToFrontPopover : BaseWindowAnimatedPos
	{
		private ForwardedWidgetsProxy _widgetsForForward;
		private int _ownerId;

		protected virtual void Awake()
		{
			_ownerId = GetInstanceID();
		}

		private void BringWidgetsToFront()
		{
			if (_widgetsForForward == null) return;
			_widgetsForForward.Acquire(_ownerId, _canvas.sortingOrder + 5);
		}

		public override void OnStartShow()
		{
			base.OnStartShow();
			BringWidgetsToFront();
		}

		public override void OnHided()
		{
			base.OnHided();
			ReleaseWidgetsForwardOwnership();
		}

		public override Sequence Close() => base.Close(ReleaseWidgetsForwardOwnership);

		public override Sequence Close(Action closeCallback)
		{
			return base.Close(() =>
			{
				ReleaseWidgetsForwardOwnership();
				closeCallback?.Invoke();
			});
		}

		public void SetWidgetsForForward(ForwardedWidgetsProxy widgetsForForward)
		{
			_widgetsForForward = widgetsForForward;
		}

		private void ReleaseWidgetsForwardOwnership()
		{
			_widgetsForForward?.Release(_ownerId);
		}
		
		protected virtual void ClearCallbacks()
		{
			_widgetsForForward = null;
		}

		protected virtual void OnDestroy()
		{
			ReleaseWidgetsForwardOwnership();
			ClearCallbacks();
		}
	}
}
