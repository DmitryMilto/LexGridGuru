using System;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Windows.Popovers;
using DG.Tweening;
using Severex.Ads;
using Severex.Analytics.Services;
using Severex.Core.Lives;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
	public class NotEnoughLivesWindow : ABringToFrontPopover
	{
		[Inject] public LivesController LivesController { get; set; }
		[Inject] public ShopService ShopService { get; set; }
		[Inject] public GameEconomyAnalytics GameEconomyAnalytics;
		[Inject] public LevelProgressionAnalytics LevelProgressionAnalytics;
		[Inject] public IAdsController AdsController;
		[Inject] public AlertPopupsBehaviorService AlertPopupsBehaviorService;

		[SerializeField] private CanvasGroup _contentCanvasGroup;

		[Header("Buy button:")]
		[SerializeField] private TextMeshProUGUI _priceText;

		[SerializeField] private Button _buyButton;

		[Header("Reward button:")]
		[SerializeField] private Button _rewardButton;

		[SerializeField] private TMP_Text _rewardText;

		private Action _onClosed;
		private int _livesSmallPackCount;

		public event Action OnDestroyed;
		public Button RewardButton => _rewardButton;
		public Button BuyButton => _buyButton;

		public void Initialize(Action onClosed = null)
		{
			_onClosed = onClosed;
			_priceText.text = $"{LockitKey.RESTORE_LIVES.Translate()} {ShopService.GetRestoreAllLivesPrice()}";
			_rewardText.text = string.Format(LockitKey.MORE_LIVES.Translate(), "1");
		}

		public void BlockInput()
		{
			_contentCanvasGroup.blocksRaycasts = false;
		}

		public void UnblockInput()
		{
			_contentCanvasGroup.blocksRaycasts = true;
		}

		public override void OnShowed()
		{
			base.OnShowed();
			UnblockInput();
		}

		public override Sequence Close()
		{
			BlockInput();

			LevelProgressionAnalytics.SendOutOfLivesPopupAction("close");

			return base.Close(() =>
			{
				_onClosed?.Invoke();
				ClearCallbacks();
			});
		}

		protected override void ClearCallbacks()
		{
			base.ClearCallbacks();
			_onClosed = null;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			OnDestroyed?.Invoke();
			OnDestroyed = null;
		}
	}
}
