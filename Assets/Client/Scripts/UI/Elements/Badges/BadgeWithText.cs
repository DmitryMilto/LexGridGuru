using Client.UI;
using Severex.Core.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	public class BadgeWithText : AButtonBadge
	{
		[SerializeField] private TMP_Text _counterText;
		[SerializeField] private Image _badgeFrame;
		[SerializeField] private Image _badgeBackground;
		
		public Image BadgeFrame => _badgeFrame;
		public Image BadgeBackground => _badgeBackground;

		public override void DisableBadge()
		{
			if (this == null)
			{
				DDebug.Log("[BadgeWithText][Disable] Badge is not initialized or null.");
				return;
			}
			if (gameObject == null)
			{
				DDebug.Log("[BadgeWithText][Disable]  Badge is not initialized or null.");
				return;
			}
			gameObject.SetActive(false);
		}
		public void EnableBadge()
		{
			if (this == null)
			{
				DDebug.Log("[BadgeWithText][Enable] Badge is not initialized or null.");
				return;
			}
			if (gameObject == null)
			{
				DDebug.Log("[BadgeWithText][Enable] Badge is not initialized or null.");
				return;
			}
			gameObject.SetActive(true);
		}
		public void SetBadgeText(string text)
		{
			if (_counterText == null)
			{
				DDebug.Log("[BadgeWithText] Counter text is not initialized or null.");
				return;
			}
			_counterText.text = text;
		}

		public void SetFrameColor(Color color)
		{
			if (_badgeFrame == null)
			{
				DDebug.LogError("[BadgeWithText] Badge frame is not initialized or null.");
				return;
			}
			_badgeFrame.color = color;
		}
		
	}
}
