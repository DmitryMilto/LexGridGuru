using System;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Shop
{
	public class FreeGiftButton : MonoBehaviour
	{
		private readonly Color32 _lockedColor = new(190, 203, 218, 255);
		private readonly Color32 _activeColor = new(255, 153, 0, 255);

		[SerializeField] private Button _button;
		[SerializeField] private TextMeshProUGUI _timer;
		[SerializeField] private GameObject _getGiftText;

		[Header("Colors")]
		[SerializeField] private Image _icon;

		[SerializeField] private Image _background;
		public Button Button => _button;

		public void SetAvailableState()
		{
			_icon.color = _activeColor;
			_background.color = _activeColor;
			_timer.gameObject.SetActive(false);
			_getGiftText.gameObject.SetActive(true);
		}
		
		public void SetTimerState()
		{
			_icon.color = _lockedColor;
			_background.color = _lockedColor;
			_timer.gameObject.SetActive(true);
			_getGiftText.gameObject.SetActive(false);
		}

		public void SetTimer(TimeSpan time)
		{
			_timer.text = $"{(int)time.TotalHours}:{time.Minutes:D2}:{time.Seconds:D2}";
		}
		
		private void OnDestroy()
		{
			_button.onClick.RemoveAllListeners();
		}
	}
}
