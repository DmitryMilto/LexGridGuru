using System;
using DG.Tweening;
using Severex.Core.VContainer;
using Severex.Core.Windows;
using Severex.Spine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
	public class NoInternetConnectionWindow : BaseWindowAnimatedPos, IAutoInjectable
	{
		[SerializeField] private SpineAnimator _animation;
		[SerializeField] private Button _button;
		[SerializeField] private TMP_Text _description;
		
		public event Action OnTryAgainClick;

		public void SetDescription(string text)
		{
			_description.text = text;
		}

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
