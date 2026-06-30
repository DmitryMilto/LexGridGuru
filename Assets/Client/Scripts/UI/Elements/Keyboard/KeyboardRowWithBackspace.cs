using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Keyboard
{
	public class KeyboardRowWithBackspace : KeyboardRow
	{
		[SerializeField] private Button _backspaceButton;
		
		public Button BackspaceButton => _backspaceButton;

		public void SetBackspaceButtonWidth(float backspaceButtonWidth)
		{
			(_backspaceButton.transform as RectTransform).SetWidth(backspaceButtonWidth);
		}
	}
}
