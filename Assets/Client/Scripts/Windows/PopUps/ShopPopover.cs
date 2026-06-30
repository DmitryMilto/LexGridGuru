using System;
using System.Collections.Generic;
using Client.Scripts.Data.Shop;
using ClientMigration.Scripts.UI.Elements.Shop;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class ShopPopover : BaseWindowAnimatedMultiple
	{
		[SerializeField] private FreeGiftButton _freeHint;
		[SerializeField] private GameObject _noAdsButton;
		[SerializeField] private ShopExpertPurchaseItem _expertPassButton;
		[SerializeField] private List<ShopPurchaseItemView> _items;

		public event Action OnExpertPassClicked;
		public event Action<string> OnPurchasePacks;
		public event Action OnGiftClicked;
		public event Action OnDestroyEvent;
		public event Action OnClickAnywhere;
		public event Action CloseButtonClicked;

		public FreeGiftButton FreeHint => _freeHint;
		public ShopExpertPurchaseItem ExpertPassButton => _expertPassButton;
		public GameObject NoAdsButton => _noAdsButton;

		public void Initialize(bool isFreeHintAvailable, ExpertPassShopData expertData, List<PurchaseInfoData> infos)
		{
			if (!expertData.IsBought)
			{
				_expertPassButton.gameObject.SetActive(true);
				_expertPassButton.SetText(expertData);
			}

			SetFreeHintAvailable(isFreeHintAvailable);

			foreach (var info in infos)
			{
				var card = _items.Find(c => c.Type == info.Type);

				if (card == null) continue;
				card.Initialize(info);
			}

			AddListeners();
		}

		public void SetNoAdsButtonActive(bool isActive)
		{
			_noAdsButton.SetActive(!isActive);
		}

		public void SetExpertPassButtonActive(bool isActive)
		{
			_expertPassButton.gameObject.SetActive(!isActive);
		}

		public void SetFreeHintAvailable(bool isFreeHintAvailable)
		{
			if (isFreeHintAvailable)
				_freeHint.SetAvailableState();
			else
				_freeHint.SetTimerState();
		}

		private void AddListeners()
		{
			_expertPassButton.Button.onClick.AddListener(CallOnExpertPassClicked);
			_freeHint.Button.onClick.AddListener(CallOnGiftClicked);

			foreach (var item in _items)
			{
				item.OnPurchasePack += PurchasePackHandler;
			}

			return;

			void PurchasePackHandler(string productId)
			{
				ClickAnywhereHandler();
				OnPurchasePacks?.Invoke(productId);
			}
		}

		private void CallOnExpertPassClicked()
		{
			ClickAnywhereHandler();
			OnExpertPassClicked?.Invoke();
		}

		private void CallOnGiftClicked()
		{
			ClickAnywhereHandler();
			OnGiftClicked?.Invoke();
		}

		private void ClickAnywhereHandler() => OnClickAnywhere?.Invoke();

		private void OnDestroy()
		{
			OnDestroyEvent?.Invoke();
			OnClickAnywhere = null;
			OnExpertPassClicked = null;
			OnPurchasePacks = null;
			OnGiftClicked = null;
			OnDestroyEvent = null;
			CloseButtonClicked = null;
		}

		protected override void OnCloseButtonClicked()
		{
			CloseButtonClicked?.Invoke();
			base.OnCloseButtonClicked();
		}
	}
}
