using System;
using Client.Tools.Extensions;
using Severex.Core.Coins;
using Severex.Core.Windows;
using UnityEngine;
using VContainer;

namespace Client.UI
{
	public class CoinsPanel : CurrencyItemPanel
	{
		[SerializeField] private RectTransform _rectTransform;

		private CoinCurrencyManager _coins;
		private WindowsManager _windowsManager;

		public RectTransform RectTransform => _rectTransform;

		public event Action OnClickEvent;

		[Inject]
		public void Construct(CoinCurrencyManager coins, WindowsManager windowsManager)
		{
			_coins = coins;
			_windowsManager = windowsManager;
		}

		public override void OnActivate()
		{
			base.OnActivate();

			_coins.Data.OnVisibleChanged += UpdateView;
		}

		public override void OnDeactivate()
		{
			base.OnDeactivate();

			_coins.Data.OnVisibleChanged -= UpdateView;
		}

		protected override void Start()
		{
			base.Start();

			UpdateView();
		}

		private void UpdateView(int value)
		{
			UpdateView();
		}

		public override void UpdateView()
		{
			base.UpdateView();

			gameObject.SetActive(true);
			_button.enabled = true;
			_text.text = _coins.Data.GetVisibleValue().ToCurrencyStringShort();
		}

		protected override void OnClick()
		{
			// _windowsManager.Open<ShopWindow>();
			OnClickEvent?.Invoke();

			base.OnClick();
		}
	}
}
