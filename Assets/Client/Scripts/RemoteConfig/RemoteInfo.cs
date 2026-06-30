using System.Collections.Generic;
using Severex.RemoteConfig;

// ALL OVERRIDES FOR ModuleRemoteValues AND AdsRemoteInfo WILL HAVE TO BE ADDED TO FirebaseModuleValuesOverrideStage

namespace Client.RemoteConfig
{
	public enum RemoteKey
	{
		levels_list_group,
		keyboardWithExtraSymbols,
		cpaConditionMet,
		ab_group_name,
		games_count_for_repeat_rate_us,
		enableConsentStatusRepeatedEvents,
		learningEventsEnable,
		games_count_for_rate_us,
		specialOfferLevels,
		specialOfferHints,
		showNewOffers,
		showBanner,
		ignorePlacement,
		gamesWithoutInters,
		enableNewAdDisplayEvents,
		admobMultiplier,
		interDelays,
		levelAdBreakProgressThreshold,
		airfluxDelay,
		adsRevenueThreshold,
		revenueThresholdSteps,
		thresholdProductPrices,
		thresholdEventsPeriod,
		goalRankPointsCount,
		freeHintInterval,
		increaseYourReward,
		specialGiftEnable,
		hintsPerGift,
		specialGiftsPerDay,

		freeHints,
		themesSuburlRU,
		themesSuburlEN,
		themesSuburlDE,
		themesSuburlES,
		themesSuburlFR,
		themesSuburlPL,

		test_events_banners
	}
	// ALL OVERRIDES FOR ModuleRemoteValues AND AdsRemoteInfo WILL HAVE TO BE ADDED TO FirebaseModuleValuesOverrideStage
	public class RemoteInfo : IRemoteDefaultValues<RemoteKey>
	{
		public static readonly Dictionary<RemoteKey, RemoteConfigValue> _defaults =
			new()
			{
				{
					RemoteKey.levels_list_group,
					new RemoteConfigValue(string.Empty, "levels_list_group", couldBeEmptyString: true)
				},

				{ RemoteKey.keyboardWithExtraSymbols, new RemoteConfigValue(false, "keyboardWithExtraSymbols") },
				{
					RemoteKey.cpaConditionMet,
					new RemoteConfigValue("\"count_active_day\": 4,\"count_active_game_start\":2}", "cpaConditionMet")
				},
				{ RemoteKey.ab_group_name, new RemoteConfigValue("", "ab_group_name") },
				{
					RemoteKey.games_count_for_repeat_rate_us,
					new RemoteConfigValue(20, "games_count_for_repeat_rate_us")
				},
				{
					RemoteKey.enableConsentStatusRepeatedEvents,
					new RemoteConfigValue(true, "enableConsentStatusRepeatedEvents")
				},
				{ RemoteKey.learningEventsEnable, new RemoteConfigValue(false, "learningEventsEnable") },
				{ RemoteKey.games_count_for_rate_us, new RemoteConfigValue(10, "games_count_for_rate_us") },
				{ RemoteKey.specialOfferLevels, new RemoteConfigValue("3,8", "specialOfferLevels") },
				{ RemoteKey.specialOfferHints, new RemoteConfigValue(20, "specialOfferHints") },
				{ RemoteKey.showNewOffers, new RemoteConfigValue(false, "showNewOffers") },
				{ RemoteKey.showBanner, new RemoteConfigValue(true, "showBanner") },
				{ RemoteKey.ignorePlacement, new RemoteConfigValue("settings_close", "ignorePlacement") },
				{ RemoteKey.gamesWithoutInters, new RemoteConfigValue(1, "gamesWithoutInters") },
				{ RemoteKey.enableNewAdDisplayEvents, new RemoteConfigValue(true, "enableNewAdDisplayEvents") },
				{ RemoteKey.admobMultiplier, new RemoteConfigValue(0, "admobMultiplier") },
				{
					RemoteKey.interDelays,
					new RemoteConfigValue("[{\"delayBetweenLevels\":90,\"delayOnLevel\":6000,\"levels\":[0]}]",
						nameof(RemoteKey.interDelays))
				},
				{
					RemoteKey.levelAdBreakProgressThreshold,
					new RemoteConfigValue(70, nameof(RemoteKey.levelAdBreakProgressThreshold))
				},
				{ RemoteKey.airfluxDelay, new RemoteConfigValue(-1, "airfluxDelay") },
				{ RemoteKey.adsRevenueThreshold, new RemoteConfigValue(0, "adsRevenueThreshold") },
				{ RemoteKey.revenueThresholdSteps, new RemoteConfigValue("0.37,0.18,0.10", "revenueThresholdSteps") },
				{
					RemoteKey.thresholdProductPrices,
					new RemoteConfigValue(
						"\"hints_pack_id\":2.99,\"com.severex.cross.word.puzzle.logic.hints_pack_2\":4.99,\"com.severex.cross.word.puzzle.logic.reviews_pack_1\":3.99,\"reviews_pack_id\":5.99,\"com.severex.cross.word.puzzle.logic.special_offer\":4.99,\"no_ads\":4.99,\"severex.crostic.expert_pass_weekly\":4.99,\"com.europosit.figgerits.words.logic.puzzle.welcome_offer_first\":0.99,\"com.europosit.figgerits.words.logic.puzzle.welcome_offer_second\":2.99}",
						"thresholdProductPrices")
				},
				{ RemoteKey.thresholdEventsPeriod, new RemoteConfigValue(14, "thresholdEventsPeriod") },
				{ RemoteKey.goalRankPointsCount, new RemoteConfigValue(100, "goalRankPointsCount") },
				{ RemoteKey.freeHintInterval, new RemoteConfigValue(360, "freeHintInterval") },
				{
					RemoteKey.increaseYourReward,
					new RemoteConfigValue("\"enable\":false,\"hintsCount\":2}", "increaseYourReward")
				},
				{ RemoteKey.specialGiftEnable, new RemoteConfigValue(true, "specialGiftEnable") },
				{ RemoteKey.hintsPerGift, new RemoteConfigValue(2, "hintsPerGift") },
				{ RemoteKey.specialGiftsPerDay, new RemoteConfigValue(2, "specialGiftsPerDay") },
				{ RemoteKey.themesSuburlRU, new RemoteConfigValue("themegroup/Main_RU_new/", "themesSuburlRU") },
				{ RemoteKey.themesSuburlEN, new RemoteConfigValue("themegroup/EN_test2_VD/", "themesSuburlEN") },
				{ RemoteKey.themesSuburlDE, new RemoteConfigValue("themegroup/Main_DE/", "themesSuburlDE") },
				{ RemoteKey.themesSuburlES, new RemoteConfigValue("themegroup/C_test_Main_ES/", "themesSuburlES") },
				{ RemoteKey.themesSuburlFR, new RemoteConfigValue("themegroup/Test_new_FR/", "themesSuburlFR") },
				{ RemoteKey.themesSuburlPL, new RemoteConfigValue("themegroup/Main_PL/", "themesSuburlPL") },
				{ RemoteKey.freeHints, new RemoteConfigValue(5, "freeHints") },
				{ RemoteKey.test_events_banners, new RemoteConfigValue(0, nameof(RemoteKey.test_events_banners)) },
			};
		// ALL OVERRIDES FOR ModuleRemoteValues AND AdsRemoteInfo WILL HAVE TO BE ADDED TO FirebaseModuleValuesOverrideStage
		public Dictionary<RemoteKey, RemoteConfigValue> Defaults => _defaults;
	}
}
