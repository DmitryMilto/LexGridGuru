using System;
using Client.Scripts.Data.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Shop
{
	[RequireComponent(typeof(Button))]
	public class ShopPurchaseItemView : MonoBehaviour
	{
		[Header("Data")]
		[SerializeField] private PurchaseType _type;

		[Header("UI")]
		[SerializeField] private TextMeshProUGUI _title;

		[SerializeField] private TextMeshProUGUI _price;

		[Header("Button")]
		[SerializeField] private Button _button;

		private string _productId;

		public PurchaseType Type => _type;

		public event Action<string> OnPurchasePack;

		public void Initialize(PurchaseInfoData data)
		{
			_title.text = data.Title;
			_price.text = data.Price;
			_productId = data.ProductId;
			gameObject.SetActive(data.IsActive);
			_button.onClick.AddListener(BuyButtonClicked);
		}

		private void OnDestroy()
		{
			_button.onClick.RemoveListener(BuyButtonClicked);
			OnPurchasePack = null;
		}

		private void BuyButtonClicked()
		{
			OnPurchasePack?.Invoke(_productId);
		}
	}
}
