using Client;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Settings
{
	public class FontSetButton : Button
	{
		[SerializeField] private Image _background;
		[SerializeField] private TMP_Text _text;

		private FontSize _fontSize;
		public FontSize FontSize => _fontSize;

		public void Init(FontSize fontSize)
		{
			_fontSize = fontSize;
		}

		public void HighLight()
		{
			_background.gameObject.SetActive(true);
			_text.color = Color.white;
		}

		public void UnhighLight()
		{
			_background.gameObject.SetActive(false);
			_text.color = GameConstants.Colors.GRAY_FONT_SET_BUTTON;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			onClick?.RemoveAllListeners();
		}
	}
}
