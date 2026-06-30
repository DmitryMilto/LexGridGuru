using System;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class ChangeLanguageConfirmationPopup : BaseWindowAnimatedPos
	{
	
		[SerializeField] private Button _cancelButton;
		[SerializeField] private Button _acceptButton;
		public Button CancelButton => _cancelButton;
		public Button AcceptButton => _acceptButton;

		private void OnDestroy()
		{
			_cancelButton.onClick.RemoveAllListeners();
			_acceptButton.onClick.RemoveAllListeners();
		}
	}
}
