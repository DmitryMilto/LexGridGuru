using System;
using DG.Tweening;
using Severex.Core.VContainer;
using Severex.Core.Windows;
using Severex.Spine;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
	public class NoVideoAvailableWindow : BaseWindowAnimatedPos, IAutoInjectable
	{
		[SerializeField] private SpineAnimator _animation;
		[SerializeField] private Button _button;
		
		public event Action OnTryAgainClick;
		

		private void Start()
		{
			_button.onClick.AddListener(TryAgainClick);
		}

		private void TryAgainClick()
		{
			OnTryAgainClick?.Invoke();
			_windowsManager.Close(this);
		}

		public override Sequence Show()
		{
			var anim = _animation.HasAnimationsReferenceAssets[0];
			_animation.SetAnimation(0, anim, false);

			return base.Show();
		}

		private void OnDestroy()
		{
			OnTryAgainClick = null;
			_button.onClick.RemoveAllListeners();
		}
	}
}
