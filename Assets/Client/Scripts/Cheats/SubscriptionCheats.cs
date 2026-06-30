#if CHEATS
using Client.Managers;
using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;
using Severex.Cheats;

namespace Client.Scripts.Cheats
{
	[UsedImplicitly]
	public class SubscriptionCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly ShopService _shopService;
		private readonly SubscriptionService _subscriptionService;
		private readonly ClientAdsController _clientAdsController;

		private const string TAB_NAME = "Sub/Shop";

		public SubscriptionCheats(CheatsWindowController cheatsWindowController,
								  SubscriptionService subscriptionService, ShopService shopService,
								  ClientAdsController clientAdsController)
		{
			_cheatsWindowController = cheatsWindowController;
			_subscriptionService = subscriptionService;
			_shopService = shopService;
			_clientAdsController = clientAdsController;
		}

		public void Build()
		{
			InitSubscription();
			InitShopCheats();
		}

		private void InitSubscription()
		{
			var s = _cheatsWindowController.GetSection("Subscription", TAB_NAME);

			s.AddDynamicLabel(() =>
				$"Activation: {_subscriptionService.IsActiveSubscription}");
			s.AddDynamicLabel(() =>
				$"Give hints for subscription: {_subscriptionService.TryGiveHintsForSubscription()}");

			s.AddDynamicLabel(() => $"End date: {_subscriptionService.GetDateEndSubscription_Cheat()}");

			s.AddLineBreaker();

			s.AddButton("Subscription", ActivatedSubscription,
				isEnabled: () => !_subscriptionService.IsActiveSubscription);

			s.AddButton("Unsubscribe", DeactivatedSubscription,
				isEnabled: () => _subscriptionService.IsActiveSubscription);
		}

		private void InitShopCheats()
		{
			var s = _cheatsWindowController.GetSection("Shop", TAB_NAME);
			s.AddButton("Reset Timer", _shopService.CheatResetTimerFreeGift);
		}

		private void ActivatedSubscription()
		{
			_clientAdsController.ChangeActivationAds_Cheat(false);
			_subscriptionService.ActivatedSubscriptionForDay_Cheat();
		}

		private void DeactivatedSubscription()
		{
			_clientAdsController.ChangeActivationAds_Cheat(true);
			_subscriptionService.DeactivatedSubscriptionForDay_Cheat();
		}
	}
}
#endif
