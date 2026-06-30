using System;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class ExpertPassPopover : BaseWindowAnimatedMultiple
	{
		// formation:off
		[Header("Points Card")]
		[SerializeField] private TextMeshProUGUI _pointsText;

		[Header("Hint Now Card")]
		[SerializeField] private TextMeshProUGUI _hintNowText;

		[Header("Hint Every Day Card")]
		[SerializeField] private TextMeshProUGUI _hintEveryDayText;

		[Header("Buy Ads Card")]
		[SerializeField] private GameObject _buyAdsObject;

		[Header("Week")]
		[SerializeField] private TextMeshProUGUI _descriptionText;

		[Header("Buttons")]
		[SerializeField] private Button _continueButton;

		public event Action OnContinueButtonClick;
		public event Action OnPlaySound;
		public event Action CloseButtonClicked;
		public event Action Destroyed;

		// formation:on
		public struct ViewData
		{
			public int GiveHintsNow;
			public int GiveHintsEveryDay;
			public bool IsBuyAds;
			public string Price;
		}

		public void Initialize(ViewData data)
		{
			_pointsText.text = LockitKey.BENEFIT_POINTS.Translate();
			_hintNowText.text = string.Format(LockitKey.BENEFIT_HINTS.Translate(), data.GiveHintsNow);
			_hintEveryDayText.text = string.Format(LockitKey.BENEFIT_DAILY_HINTS.Translate(), data.GiveHintsEveryDay);

			_descriptionText.text = string.Format(LockitKey.SUB_DESCRIPTION.Translate(),
				string.Format(LockitKey.SUB_PRICE_FORMAT.Translate(), data.Price));

			_buyAdsObject.SetActive(!data.IsBuyAds);
		}

		public void ClosePopup()
		{
			Close();
		}

		protected override void OnCloseButtonClicked()
		{
			CloseButtonClicked?.Invoke();
			base.OnCloseButtonClicked();
		}

		private void Awake()
		{
			_continueButton.onClick.AddListener(ContinueButtonClick);
		}

		private void OnDestroy()
		{
			Destroyed?.Invoke();
			_continueButton.onClick.RemoveAllListeners();
			OnContinueButtonClick = null;
			OnPlaySound = null;
			Destroyed = null;
			CloseButtonClicked = null;
		}

		private void ContinueButtonClick()
		{
			OnPlaySound?.Invoke();
			OnContinueButtonClick?.Invoke();
		}
	}
}
