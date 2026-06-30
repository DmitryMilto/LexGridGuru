using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Settings
{
	public class KeyboardTypeViewElement : SelectableElement<KeyboardType>
	{
		[SerializeField] private Image _keyboardIcon;
		protected override string GetTextValue(KeyboardType elementValue) => elementValue.ToString();

		public void SetKeyboardIcon(Sprite icon)
		{
			_keyboardIcon.sprite = icon;
		}
	}
}
