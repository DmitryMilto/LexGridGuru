using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Client.Scripts.Windows.Popovers
{
	public class MistakesLimitPopover : ABringToFrontPopover
	{
		[SerializeField] private Button _backToMenuButton;
		[SerializeField] private Button _restartButton;
		[SerializeField] private Button _reviveButton;
		private event Action OnClose;

		public void Initialize(UnityAction onBackToMenu, UnityAction onRestart, UnityAction onRevive = null,
							   Action onClose = null)
		{
			_backToMenuButton.onClick.AddListener(onBackToMenu);
			_restartButton.onClick.AddListener(onRestart);
			_reviveButton.onClick.AddListener(onRevive);

			if (onClose != null)
				OnClose += onClose;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_backToMenuButton?.onClick.RemoveAllListeners();
			_restartButton?.onClick.RemoveAllListeners();
			_reviveButton?.onClick.RemoveAllListeners();
			OnClose = null;
		}

		protected override void OnCloseButtonClicked()
		{
			base.OnCloseButtonClicked();
			OnClose?.Invoke();
		}
	}
}
