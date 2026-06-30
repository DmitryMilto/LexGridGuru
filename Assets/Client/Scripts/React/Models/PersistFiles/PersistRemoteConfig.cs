using System;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
	[Serializable]
	public class PersistRemoteConfig : PersistData
	{
		[JsonProperty("ab_group_name")]
		public string AbGroupName;

		[JsonProperty("ab_test_name")]
		public string AbTestName;

		[JsonProperty("admobMultiplier")]
		public string AdmobMultiplier;

		[JsonProperty("adsForBooks")]
		public string AdsForBooks;

		[JsonProperty("adsRevenueThreshold")]
		public string AdsRevenueThreshold;

		[JsonProperty("classesConfig")]
		public string ClassesConfig;

		[JsonProperty("cpaConditionMet")]
		public string CpaConditionMet;

		[JsonProperty("cpeEventLevelsCount")]
		public string CpeEventLevelsCount;

		[JsonProperty("dailyGoalsConfig")]
		public string DailyGoalsConfig;

		[JsonProperty("daily_expert_pass")]
		public string DailyExpertPass;

		[JsonProperty("daily_hints_expert_pass")]
		public string DailyHintsExpertPass;

		[JsonProperty("double_points_expert_pass")]
		public string DoublePointsExpertPass;

		[JsonProperty("enableChristmas")]
		public string EnableChristmas;

		[JsonProperty("enableClasses")]
		public string EnableClasses;

		[JsonProperty("enableConsentStatusRepeatedEvents")]
		public string EnableConsentStatusRepeatedEvents;

		[JsonProperty("enableDailyGoals")]
		public string EnableDailyGoals;

		[JsonProperty("enableHalloweenButton")]
		public string EnableHalloweenButton;

		[JsonProperty("enableLocalNotifications")]
		public string EnableLocalNotifications;

		[JsonProperty("enableNewAdDisplayEvents")]
		public string EnableNewAdDisplayEvents;

		[JsonProperty("enabledLetterFailEvent")]
		public string EnabledLetterFailEvent;

		[JsonProperty("enabledLetterWinEvent")]
		public string EnabledLetterWinEvent;

		[JsonProperty("expandKeyboard")]
		public string ExpandKeyboard;

		[JsonProperty("fontSize")]
		public string FontSize;

		[JsonProperty("freeFiftyFifty")]
		public string FreeFiftyFifty;

		[JsonProperty("freeHintInterval")]
		public string FreeHintInterval;

		[JsonProperty("freeHints")]
		public string FreeHints;

		[JsonProperty("gamesWithoutInters")]
		public string GamesWithoutInters;

		[JsonProperty("games_count_for_rate_us")]
		public string GamesCountForRateUs;

		[JsonProperty("games_count_for_repeat_rate_us")]
		public string GamesCountForRepeatRateUs;

		[JsonProperty("goalRankPointsCount")]
		public string GoalRankPointsCount;

		[JsonProperty("goalRewardType")]
		public string GoalRewardType;

		[JsonProperty("hintNotificationDelay")]
		public string HintNotificationDelay;

		[JsonProperty("hintsPerGift")]
		public string HintsPerGift;

		[JsonProperty("home_more_games_button_period")]
		public string HomeMoreGamesButtonPeriod;

		[JsonProperty("ignorePlacement")]
		public string IgnorePlacement;

		[JsonProperty("increaseYourReward")]
		public string IncreaseYourReward;

		[JsonProperty("interDelays")]
		public string InterDelays;

		[JsonProperty("keyboardWithExtraSymbols")]
		public string KeyboardWithExtraSymbols;

		[JsonProperty("leaderboardBotsProgressPercents")]
		public string LeaderboardBotsProgressPercents;

		[JsonProperty("levelAdBreakProgressThreshold")]
		public string LevelAdBreakProgressThreshold;

		[JsonProperty("levelsCountForBooks")]
		public string LevelsCountForBooks;

		[JsonProperty("livesAfterInstall")]
		public string LivesAfterInstall;

		[JsonProperty("livesTimer")]
		public string LivesTimer;

		[JsonProperty("mistakesCount")]
		public string MistakesCount;

		[JsonProperty("more_game_android_url")]
		public string MoreGameAndroidUrl;

		[JsonProperty("more_game_ios_url")]
		public string MoreGameIosUrl;

		[JsonProperty("new_session_delay")]
		public string NewSessionDelay;

		[JsonProperty("noAdsProductId")]
		public string NoAdsProductId;

		[JsonProperty("numberOfHintsForPurchase")]
		public string NumberOfHintsForPurchase;

		[JsonProperty("numberOfHintsForPurchaseBig")]
		public string NumberOfHintsForPurchaseBig;

		[JsonProperty("offerWelcome2Hints")]
		public string OfferWelcome2Hints;

		[JsonProperty("offerWelcome2Level")]
		public string OfferWelcome2Level;

		[JsonProperty("offerWelcome2SalePercentValue")]
		public string OfferWelcome2SalePercentValue;

		[JsonProperty("offerWelcome2Time")]
		public string OfferWelcome2Time;

		[JsonProperty("offerWelcomeHints")]
		public string OfferWelcomeHints;

		[JsonProperty("offerWelcomeLevel")]
		public string OfferWelcomeLevel;

		[JsonProperty("offerWelcomeSalePercentValue")]
		public string OfferWelcomeSalePercentValue;

		[JsonProperty("offerWelcomeTime")]
		public string OfferWelcomeTime;

		[JsonProperty("onboardingGameEndEvents")]
		public string OnboardingGameEndEvents;

		[JsonProperty("quizNotificationDelay")]
		public string QuizNotificationDelay;

		[JsonProperty("revenueThresholdSteps")]
		public string RevenueThresholdSteps;

		[JsonProperty("serverRequestTimeout")]
		public string ServerRequestTimeout;

		[JsonProperty("showBanner")]
		public string ShowBanner;

		[JsonProperty("showNewOffers")]
		public string ShowNewOffers;

		[JsonProperty("specialGiftEnable")]
		public string SpecialGiftEnable;

		[JsonProperty("specialGiftsPerDay")]
		public string SpecialGiftsPerDay;

		[JsonProperty("specialOfferHints")]
		public string SpecialOfferHints;

		[JsonProperty("specialOfferLevels")]
		public string SpecialOfferLevels;

		[JsonProperty("specialOfferProductId")]
		public string SpecialOfferProductId;

		[JsonProperty("sub_bonus_hints_expert_pass")]
		public string SubBonusHintsExpertPass;

		[JsonProperty("subscriptionProductId")]
		public string SubscriptionProductId;

		[JsonProperty("tcfV2CheckPeriod")]
		public string TcfV2CheckPeriod;

		[JsonProperty("themesSuburlDE")]
		public string ThemesSuburlDe;

		[JsonProperty("themesSuburlEN")]
		public string ThemesSuburlEn;

		[JsonProperty("themesSuburlES")]
		public string ThemesSuburlEs;

		[JsonProperty("themesSuburlFR")]
		public string ThemesSuburlFr;

		[JsonProperty("themesSuburlPL")]
		public string ThemesSuburlPl;

		[JsonProperty("themesSuburlRU")]
		public string ThemesSuburlRu;

		[JsonProperty("thresholdEventsPeriod")]
		public string ThresholdEventsPeriod;

		[JsonProperty("thresholdProductPrices")]
		public string ThresholdProductPrices;

		[JsonProperty("trophyLevels")]
		public string TrophyLevels;

		[JsonProperty("urlsConfig")]
		public string UrlsConfig;

		[JsonProperty("winDelay")]
		public string WinDelay;
	}
}
