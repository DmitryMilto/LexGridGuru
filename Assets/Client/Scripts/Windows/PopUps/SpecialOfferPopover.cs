using System;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class SpecialOfferPopover : BaseWindowAnimatedMultiple
	{
		public struct ViewData
		{
			public string Price;
			public int CountHints;
		}

		[SerializeField] private TextMeshProUGUI _priceText;
		[SerializeField] private TextMeshProUGUI _countHintsText;
		[SerializeField] private TextMeshProUGUI _removeAdsText;

		[SerializeField] private Button _buyButton;

		public event Action OnBuyClickOffer;
		public event Action OnCloseClick;

		public void Initialize(ViewData data)
		{
			_priceText.text = data.Price;
			_countHintsText.text = $"+{data.CountHints}";
			_removeAdsText.text = $"{LockitKey.SPECIAL_OFFER_ADS_1.Translate()} {LockitKey.SPECIAL_OFFER_ADS_2.Translate()}";
		}

		private void Start()
		{
			_buyButton.onClick.AddListener(BuyOffer);
		}

		private void OnDestroy()
		{
			OnBuyClickOffer = null;
			OnCloseClick = null;
			_buyButton.onClick.RemoveListener(BuyOffer);
		}

		private void BuyOffer()
		{
			OnBuyClickOffer?.Invoke();
		}

		protected override void OnCloseButtonClicked()
		{
			OnCloseClick?.Invoke();
			base.OnCloseButtonClicked();
		}
	}
}
