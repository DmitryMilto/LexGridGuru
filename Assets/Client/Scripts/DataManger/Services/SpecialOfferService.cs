#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Client.RemoteConfig;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Game;
using Client.Scripts.Game.Loadings;
using Client.Store;
using JetBrains.Annotations;
using Severex.Core.Purchasing.API;
using Severex.Core.Tools;
using Severex.Core.Windows;
using Severex.RemoteConfig;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class SpecialOfferService : IDisposable
	{
		private readonly WindowsManager _windowsManager;
		private readonly UserDataService _userDataService;
		private readonly IapController _iapController;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;
		private SpecialOfferAnalyticsData _specialOfferAnalyticsData;
		private bool _isBuyingInProgress;

		public int OfferHintsCount { get; private set; }
		private List<int> OfferLevels { get; set; }
		private SpecialOfferPopover Popup { get; set; }

		public event Action OnCloseSpecialOffer;

		public void LoadData()
		{
			OfferHintsCount = RemoteConfigManager.GetInt(RemoteKey.specialOfferHints);
			var levels = RemoteConfigManager.GetString(RemoteKey.specialOfferLevels);

			OfferLevels = levels
						  .Split(',', StringSplitOptions.RemoveEmptyEntries)
						  .Select(int.Parse)
						  .ToList();
		}

		public SpecialOfferService(WindowsManager windowsManager, UserDataService userDataService,
								   IapController iapController, WindowsAnalyticsService windowsAnalyticsService)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
			_iapController = iapController;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void AddListener()
		{
			RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetchComplete;
		}

		public void Dispose()
		{
			RemoteConfigManager.OnFetchComplete -= OnRemoteConfigFetchComplete;
		}

		private void OnRemoteConfigFetchComplete(bool fetch)
		{
			if (!fetch) return;

			OfferHintsCount = RemoteConfigManager.GetInt(RemoteKey.specialOfferHints);
			var levels = RemoteConfigManager.GetString(RemoteKey.specialOfferLevels);

			OfferLevels = levels
						  .Split(',', StringSplitOptions.RemoveEmptyEntries)
						  .Select(int.Parse)
						  .ToList();
		}

		public bool TryShowSpecialOffer()
		{
			if (_iapController.IsNoAds) return false;

			var level = _userDataService.CompletedLevelsCount - 1;
			var result = OfferLevels.Contains(level);
			DDebug.Log($"[SpecialOfferService] TryShowSpecialOffer for level {level}: {result}");

			if (OfferLevels.Count == 1) return OfferLevels[0] != -1 && result;

			return result;
		}

		public void OpenSpecialOffer(SpecialOfferAnalyticsData specialOfferAnalyticsData)
		{
			_specialOfferAnalyticsData = specialOfferAnalyticsData;
			Popup = _windowsManager.GetWindow<SpecialOfferPopover>();

			_iapController.SetCountHintsInSpecialOffer(OfferHintsCount);

			var data = new SpecialOfferPopover.ViewData
			{
				CountHints = OfferHintsCount,
				Price = _iapController.GetPriceString(GameConstants.Products.SpecialOffer)
			};

			Popup.OnBuyClickOffer += BuyOffer;
			Popup.OnCloseClick += OnClosePopup;
			Popup.Initialize(data);
			_windowsManager.Open(Popup);
			_windowsAnalyticsService.SendSpecialOfferPopupShow(specialOfferAnalyticsData);
		}

		private void BuyOffer()
		{
			if (_isBuyingInProgress) return;

			var productInfo = _iapController.GetProductInfo(GameConstants.Products.SpecialOffer);
			var sink = GetSink(productInfo);
			var source = GetSources(productInfo);

			if (!NetworkConnectionChecker.IsConnected)
				_windowsAnalyticsService.SendCustomNoConnectionShow(NoInternetPlace.SpecialOffer, "no_internet");

			_isBuyingInProgress = true;
			_windowsManager.Open<NativeWindowLoadingPopup>();

			_iapController.BuyProduct(
				GameConstants.Products.SpecialOffer, GameConstants.PurchasePlacement.SpecialOffer, sink, source,
				TryBuySpecialOffer);

			var specialOfferAnalyticsData = _specialOfferAnalyticsData;
			specialOfferAnalyticsData.Action = "purchase";
			_windowsAnalyticsService.SendSpecialOfferPopupAction(specialOfferAnalyticsData);
		}

		private void TryBuySpecialOffer(bool success)
		{
			_windowsManager.Close<NativeWindowLoadingPopup>();
			_isBuyingInProgress = false;
			DDebug.Log($"[SpecialOfferService] TryBuySpecialOffer result: {success}");

			if (!success) return;
			_windowsManager.Close(Popup);
			DoCloseActions();
		}

		private void OnClosePopup()
		{
			DoCloseActions();
			var specialOfferAnalyticsData = _specialOfferAnalyticsData;
			specialOfferAnalyticsData.Action = "close";
			_windowsAnalyticsService.SendSpecialOfferPopupAction(specialOfferAnalyticsData);
		}

		private void DoCloseActions()
		{
			OnCloseSpecialOffer?.Invoke();
			Popup = null;
		}

		private BuyProductSink GetSink(ISeverexProduct productInfo)
		{
			if (productInfo == null) throw new ArgumentNullException(nameof(productInfo));
			var storeSpecificId = productInfo.ProductDefinition.StoreSpecificId;
			return new BuyProductSink(storeSpecificId, GameConstants.Analytics.Params.MoneyKey);
		}

		private BuyProductSource[] GetSources(ISeverexProduct productInfo)
		{
			var storeSpecificId = productInfo.ProductDefinition.StoreSpecificId;
			return new BuyProductSource[]
			{
				new(
					storeSpecificId,
					GameConstants.Analytics.Params.NoAdsKey,
					1,
					GameConstants.Analytics.Params.UnitKey),
				new(
					storeSpecificId,
					GameConstants.Analytics.Params.HintKey,
					OfferHintsCount,
					GameConstants.Analytics.Params.UnitKey)
			};
		}

		public struct SpecialOfferAnalyticsData
		{
			public string ThemeName;
			public string ThemeID;
			public long LevelID;
			public int Level;
			public int LevelTotalMode;
			public string Action;
			public string Type;
			public string Placement;
		}
	}
}
