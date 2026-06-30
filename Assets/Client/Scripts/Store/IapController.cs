using System.Collections.Generic;
using Client.Scripts.Analytics;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Lives;
using Severex.Core.Purchasing.API;
using Severex.Core.Tools.Extensions;
using Severex.Purchasing;

namespace Client.Store
{
	[UsedImplicitly]
	public class IapController : ABaseIapController
	{
		private readonly DefaultHintCurrencyManager _hintCurrencyManager;
		private readonly LivesController _livesController;
		private readonly PurchaseRestoreStateService _purchaseRestoreStateService;

		private int CountHintsInSpecialOffer { get; set; }

		private static readonly List<ISeverexBuilderProduct> _products = new List<ISeverexBuilderProduct>
		{
			// No Ads
			new SeverexBuilderProduct(GameConstants.Products.RemoveAdsKey, SeverexProductType.NonConsumable,
				new Dictionary<SeverexIdsType, string>
				{
					{ SeverexIdsType.GooglePlay, "com.severex.crossword.word.logic.puzzles.no_ads" },
					{ SeverexIdsType.AppStore, "com.severex.crossword.word.logic.puzzles.no_ads" },
				}, 4.99f, severexProductFuncType: SeverexProductFuncType.NoAds),
			new SeverexBuilderProduct(GameConstants.Products.ExpertPass_Weekly, SeverexProductType.Subscription,
				new Dictionary<SeverexIdsType, string>
				{
					{ SeverexIdsType.GooglePlay, "severex.crostic_guru.expert_pass_weekly" },
					{ SeverexIdsType.AppStore, "severex.crostic_guru.expert_pass_weekly" },
				}, 4.99f, severexProductFuncType: SeverexProductFuncType.NoAds),

			new SeverexBuilderProduct(GameConstants.Products.HintPacks_20, SeverexProductType.Consumable,
				new Dictionary<SeverexIdsType, string>
				{
					{ SeverexIdsType.GooglePlay, "com.severex.crossword.word.logic.puzzles.hints_pack_1" },
					{ SeverexIdsType.AppStore, "com.severex.crossword.word.logic.puzzles.hints_pack_1" },
				}, 2.99f),
			new SeverexBuilderProduct(GameConstants.Products.HintPacks_50, SeverexProductType.Consumable,
				new Dictionary<SeverexIdsType, string>
				{
					{ SeverexIdsType.GooglePlay, "com.severex.crossword.word.logic.puzzles.hints_pack_2" },
					{ SeverexIdsType.AppStore, "com.severex.crossword.word.logic.puzzles.hints_pack_2" },
				}, 4.99f),
			new SeverexBuilderProduct(GameConstants.Products.SpecialOffer, SeverexProductType.NonConsumable,
				new Dictionary<SeverexIdsType, string>
				{
					{ SeverexIdsType.GooglePlay, "com.severex.crossword.word.logic.puzzles.special_offer" },
					{ SeverexIdsType.AppStore, "com.severex.crossword.word.logic.puzzles.special_offer" },
				},
				4.99f, severexProductFuncType: SeverexProductFuncType.NoAds),
			new SeverexBuilderProduct(GameConstants.Products.RestoreAllLives, SeverexProductType.Consumable,
				new Dictionary<SeverexIdsType, string>
				{
					{ SeverexIdsType.GooglePlay, "com.severex.crossword.word.logic.puzzles.restore_all_lives" },
					{ SeverexIdsType.AppStore, "com.severex.crossword.word.logic.puzzles.restore_all_lives" },
				}, 4.99f),
		};

		public IapController(DefaultHintCurrencyManager hintCurrencyManager, LivesController livesController,
							 PurchaseRestoreStateService purchaseRestoreStateService,
							 IIapPlatform platform) : base(platform, _products)
		{
			_hintCurrencyManager = hintCurrencyManager;
			_livesController = livesController;
			_purchaseRestoreStateService = purchaseRestoreStateService;
			OnPurchaseProductFailed += HandleFailedPurchase;
		}

		private void HandleFailedPurchase(PurchaseResultType purchaseResultType, ISeverexProduct product,
										  SeverexPurchaseFailureReason failureReason)
		{
			if (purchaseResultType != PurchaseResultType.purchase_process) return;

			var code = failureReason.ToString();

			var productId = product?.ProductDefinition?.StoreSpecificId ?? product?.ProductDefinition?.ID ?? "unknown";

			AnalyticsManager.LogEvent(AnalyticsConstants.PURCHASE_VALIDATION_ERROR,
				new Dictionary<string, object>
				{
					["product_id"] = productId,
					["code"] = code,
					["purchase_result_type"] = purchaseResultType.ToString()
				}, AnalyticPlatforms.Firebase);
		}

		protected override void OnSuccessPurchaseCustomProduct(ISeverexProduct product)
		{
			if (_purchaseRestoreStateService.IsInProgress) return;
			
			switch (product.ProductDefinition.ID)
			{
				case GameConstants.Products.HintPacks_20:
					_hintCurrencyManager.Add(20, _lastPlacement, GameConstants.Analytics.ProductIds.Shop20Hint);

					break;
				case GameConstants.Products.HintPacks_50:
					_hintCurrencyManager.Add(50, _lastPlacement, GameConstants.Analytics.ProductIds.Shop50Hint);

					break;
				case GameConstants.Products.RestoreAllLives:
					var livesForRestore = _livesController.MaxLives - _livesController.Count;

					if (livesForRestore <= 0) break;

					_livesController.Add(livesForRestore);

					break;
				case GameConstants.Products.SpecialOffer:
					_hintCurrencyManager.Add(CountHintsInSpecialOffer, _lastPlacement,
						product.ProductDefinition.StoreSpecificId);

					break;

				case GameConstants.Products.ExpertPass_Weekly:
					if (!IsSubscriptionWasBoughtOnReact())
					{
						_hintCurrencyManager.Add(SubscriptionService.BONUS_HINTS, _lastPlacement,
							product.ProductDefinition.StoreSpecificId);
					}

					break;
			}
		}

		private bool IsSubscriptionWasBoughtOnReact()
		{
			var wasSubscribed = PlayerPrefsExtensions.GetBool(GameConstants.PlayerPrefsKeys.WasSubscribedInReact);

			if (wasSubscribed)
				PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.WasSubscribedInReact, false);

			return wasSubscribed;
		}

		public void SetCountHintsInSpecialOffer(int countHints)
		{
			CountHintsInSpecialOffer = countHints;
		}
	}
}
