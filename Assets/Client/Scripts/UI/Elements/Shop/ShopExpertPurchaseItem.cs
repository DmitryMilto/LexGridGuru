using System;
using Client.Scripts.Data.Shop;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Shop
{
	public class ShopExpertPurchaseItem : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _title;
		[SerializeField] private TextMeshProUGUI _description;
		[SerializeField] private Button _button;

		public Button Button => _button;

		public void SetText(ExpertPassShopData expertPass)
		{
			_title.text = string.Format(LockitKey.SUBSCRIBE_FROM_SHOP_DESC_1.Translate(), expertPass.Count);
			_description.text = LockitKey.SUBSCRIBE_FROM_SHOP_DESC_2.Translate();
		}

		private void OnDestroy()
		{
			_button.onClick.RemoveAllListeners();
		}
	}
}
