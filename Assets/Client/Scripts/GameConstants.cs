// ReSharper disable InconsistentNaming
using Severex.Core.Audio.Core;
using UnityEngine;

namespace Client
{
	public class GameConstants
	{
		public const string PrivacyUrl = "https://severex.io/privacy/";
		public const string TermsUrl = "https://severex.io/terms/";
		public const string GdprAcceptValueKey = "gdpr_accept_value";
		public const string PlusTemplate = "+{0}";

		public static class Audio
		{
			public static readonly AnimationCurve EaseInOut = AnimationCurve.EaseInOut(0, 0, 1, 1);
			public static readonly FadeParams AmbientFadeParams = new(0.4f, EaseInOut);
		}

		public static class Localization
		{
			public const string LanguageCurrentKey = "lang";
		}

		public static class Products
		{
			// No Ads
			public const string RemoveAdsKey = "remove_ads";

			public const string HintPacks_20 = "hints_20";
			public const string HintPacks_50 = "hints_50";

			public const string ExpertPass_Weekly = "expert_pass_weekly";

			public const string SpecialOffer = "special_offer";
			public const string RestoreAllLives = "restore_all_lives";
		}

		public static class Timer
		{
			public const string TimerTemplateSeconds = "time_s";
			public const string TimerTemplateMinutes = "time_m";
			public const string TimerTemplateHours = "time_h";
			public const string TimerTemplateDays = "time_d";

			public const string FormatTemplate1 = "<mspace=0.6em>{0:D2}</mspace>";
			public const string FormatTemplate2 = "<mspace=0.6em>{0:D2}</mspace>:<mspace=0.6em>{1:D2}</mspace>";

			public const string FormatTemplate3 =
				"<mspace=0.6em>{0:D2}</mspace>:<mspace=0.6em>{1:D2}</mspace>:<mspace=0.6em>{2:D2}</mspace>";
		}

		public static class Lives
		{
			public const string CurrencyPrefsKey = "lcc";
			public const string LastRestoreTimePrefsKey = "llrt";
			public const string EndUnlimitedTimePrefsKey = "leut";
			public const string SkipInterstitialPrefsKey = "lsi";
			public const string LiveOnDepositPrefsKey = "lod";
			public const string DepositDateTimePrefsKey = "edt";
		}

		public static class Coins
		{
			public const string CurrencyPrefsKey = "ccc";

			public const int RewardCount = 20;
		}

		public static class Hints
		{
			public const string LastFreeHintTimeKey = "lhft";
		}

		public class PlayerPrefsKeys
		{
			public const string TutorialCompletedPrefsKey = "tc";
			public const string FirstGameplayTutorialCompletedPrefsKey = "fgtc";
			public const string FirstMenuTutorialCompletedPrefsKey = "fmtc";
			public const string CompletedLevelsCountKey = "cml";
			public const string StartedLevelsCountKey = "slc";
			public const string TotalCompletedGamesCountKey = "tcgc";
			public const string UserId = "uid";
			public const string BonusTime = "bonus_time";
			public const string RemoveListLastModifiedKey = "rllm";
			public const string LastInterstitialShowTimeKey = "last_inter";
			public const string NextLevelIndex = "nli";
			public const string LastPlayedLevelIndex = "lpli";
			public const string Theme = "cur_theme";
			public const string ContactUsTerms = "cnt_terms";
			public const string SubscriptionLastDateGiveHints = "sldgh";

			// react
			public const string ABTestName = "abtn";
			public const string ABGroupName = "abgn";
			public const string WasSubscribedInReact = "rwsbsc";
		}

		public static class Analytics
		{
			public const string NotificationPermissionAcceptKey = "anpa";

			public static class RestartReasons
			{
				public const string LoseScreenRestart = "lose_screen_restart";
				public const string LoseScreenExit = "lose_screen_exit_play";
				public const string LevelExit = "level_exit_play";
				public const string AppRestart = "app_restart_play";
			}

			public static class Params
			{
				public const string GalleryKey = "gallery";
				public const string LevelKey = "level";
				public const string ContinueKey = "continue";
				public const string BuyKey = "buy";
				public const string AdsKey = "ads";
				public const string CloseKey = "close";
				public const string NoAdsKey = "no_ads";
				public const string UnitKey = "unit";
				public const string NoInternetKey = "no_internet";
				public const string NoAdKey = "no_ad";
				public const string PurchaseFailKey = "purchase_fail";
				public const string BoosterBackKey = "booster_back";
				public const string BoosterWinKey = "booster_win";
				public const string MainLevelsListGroupName = "main_levels_list";
				public const string ShopKey = "shop";
				public const string NullKey = "null";
				public const string MoneyKey = "money";
				public const string HintKey = "hint";
				public const string Live = "live";
			}

			public static class ProductIds
			{
				public const string ShopFreeHint = "shop_free_hint";
				public const string GameScreenHint = "game_screen_hint";
				public const string Shop20Hint = "shop_20_hint";
				public const string Shop50Hint = "shop_50_hint";
				public const string ShopReward = "shop_reward";
				public const string SpecialGift = "special_gift";

				public const string OutOfLivesPopupBuy = "out_of_lives_popup_buy";
				public const string OutOfLivesPopupAd = "out_of_lives_popup_ad";
			}

			public static class PlacementNames
			{
				public const string MainScreen = "main_screen";
				public const string GameScreen = "game_screen";
				public const string TodayChallengeScreen = "today_challenge_screen";
				public const string LeaderboardScreen = "leaderboard_screen";
				public const string WinScreen = "win_screen";
				public const string Unknown = "unknown";
				public static string DeepLink = "deepLink";
				public static string Settings = "settings";
			}

			public enum Placements
			{
				Unknown,
				MainScreen,
				GameScreen,
				TodayChallengeScreen,
				LeaderboardScreen,
				WinScreen,
				DeepLink,
				Settings
			}

			public static string GetPlacementByWindow(Placements placement) =>
				placement switch
				{
					Placements.MainScreen => PlacementNames.MainScreen,
					Placements.GameScreen => PlacementNames.GameScreen,
					Placements.TodayChallengeScreen => PlacementNames.TodayChallengeScreen,
					Placements.LeaderboardScreen => PlacementNames.LeaderboardScreen,
					Placements.WinScreen => PlacementNames.WinScreen,
					Placements.DeepLink => PlacementNames.DeepLink,
					Placements.Settings => PlacementNames.Settings,
					_ => PlacementNames.Unknown
				};
		}

		public static class PurchasePlacement
		{
			public const string MainMenu = "main_menu";
			public const string Settings = "settings";
			public const string Shop = "shop";
			public const string SpecialOffer = "special_offer";
			public const string NotEnoughLivesWindow = "not_enough_lives_window";
			public const string RemoveAdsPopup = "remove_ads_popup";
			public const string RemoveAdsMainButton = "main_screen_button";
			public const string RemoveAdsGameButton = "main";
			public const string RemoveAdsChallengeButton = "challenge_screen_button";
			public const string Leaderboard = "leaderboard";
		}

		public static class AdsPlacement
		{
			// Interstitial
			public const string LevelStart = "level_start"; // переход на геймскрин нового уровня с любого экрана
			public const string ContinueGame = "continue_game"; // переход на геймскрин с любого экрана
			public const string ExitGame = "exit_game"; // выход с геймскрина на мейнскрин
			public const string RestartSetting = "restart_setting"; // рестарт уровня из настроек
			public const string WinGame = "win"; // показ попапа факта после завершения уровня
			public const string FinishLevel = "finish_level"; // после попапа факта экран с темами
			public const string Main = "main"; // переход с любого экрана, кроме геймскрина, на главный экран
			public const string SettingsClose = "settings_close"; // закрытие настроек на любом экране

			// Rewarded or Interstitial
			public const string Hint = "hint"; // получение хинта на геймскрине
			public const string ShopHint = "shop_hint"; // получение хинта в магазине
			public const string MistakeRestore = "mistake_restore"; // восстановление ошибки в поповере ошибок
			public const string LifeRestore = "life_restore"; // восстановление жизни в окне нехватки жизней

			// Mistakes popover
			public const string MistakesExit = "mistakes_exit"; // выход в меню из поповера ошибок
			public const string MistakesRestart = "mistakes_restart"; // рестарт из поповера ошибок

			// Gameplay field interstitial
			public const string LevelAdBreak = "level_ad_break"; // показ на игровом поле
		}

		public static class FileName
		{
			public const string SAVES_FOLDER = "saves";
			public const string EMBEDDED_FOLDER = "embedded";
			public const string CACHE_FOLDER = "cache";
			public const string LEVELS_FOLDER = "levels";
			public const string PROGRESS_SAVE_FOLDER = "progress";
			public const string THEMES_FOLDER = "themes";
		}

		public static class Colors
		{
			public static readonly Color BLUE_COLOR = new(0.3098f, 0.5608f, 0.851f);
			public static readonly Color BLUE_INACTIVE_COLOR = new(0.7961f, 0.8667f, 0.9529f);	
			public static readonly Color GREEN_COLOR = new Color32(67, 182, 79, 255);
			public static readonly Color GREEN_INACTIVE_COLOR = new Color32(180, 226, 185, 255);
			public static readonly Color DEFAULT_GRAY_COLOR = new(0.8824f, 0.9373f, 1);

			public static readonly Color GAMEPLAY_ORANGE_BORDER = new Color(1.0f, 0.7294f, 0.349f);
			public static readonly Color GAMEPLAY_ORANGE_BACKGROUND = new Color(1.0f, 0.8471f, 0.4549f);

			public static readonly Color GAMEPLAY_BLUE_BACKGROUND = new Color(0.929f, 0.965f, 1.0f);
			public static readonly Color GAMEPLAY_BLUE_BORDER = new(0.8118f, 0.887f, 0.9608f);
			public static readonly Color GAMEPLAY_BLUE_SHADOW = new Color(0.8314f, 0.902f, 1.0f);

			public static readonly Color INCORRECT_BORDER_COLOR = new(0.9569f, 0.5216f, 0.5216f); // #F48585
			public static readonly Color INCORRECT_CELL_BACKGROUND_COLOR = new(1f, 0.7059f, 0.7059f); // #FFB4B4
			public static readonly Color INCORRECT_SHADOW_COLOR = new(1f, 0.8196f, 0.7804f);

			public static readonly Color GAMEPLAY_GREEN_CIRCLE_COMPLETED = new Color(0.1216f, 0.6510f, 0.7373f);
			public static readonly Color GAMEPLAY_GREEN_BACKGROUND_COMPLETED = new Color(0.8745f, 1.0f, 0.9882f);
			public static readonly Color GAMEPLAY_RED_BACKGROUND = new Color(1.0f, 0.902f, 0.8824f);
			public static readonly Color GAMEPLAY_GRAY_BORDER = new Color(0.9059f, 0.9373f, 0.9765f);
			public static readonly Color GAMEPLAY_GRAY_QUESTION = new Color(0.8980f, 0.9294f, 0.9647f);
			public static readonly Color GAMEPLAY_GRAY_SHADOW = new Color(0.8314f, 0.902f, 1.0f);

			public static readonly Color GAMEPLAY_HINT_INACTIVE = new Color(0.7843f, 0.8353f, 0.8941f);
			public static readonly Color GAMEPLAY_HINT_ACTIVE = new Color(1.0f, 0.8196f, 0.349f);

			public static readonly Color GAMEPLAY_WORD_LETTER_VIEW_BLACK = new Color(0.1412f, 0.2235f, 0.3725f);

			public static readonly Color CALENDAR_IN_PROGRESS_ORANGE = new Color(1, 0.9569f, 0.9098f);

			public static readonly Color32 GRAY_FONT_SET_BUTTON = new(75, 101, 132, 255);
			public static readonly Color GAMEPLAY_ORANGE_PRIMARY = new Color(1f, 0.6f, 0f);
			
			//tutorial 
			// #82A2C880 (R:130, G:162, B:200, A:128)
			public static readonly Color32 TUTORIAL_GREY_ALPHA = new(130, 162, 200, 128);

			// #5991D2 (R:89, G:145, B:210, A:255)
			public static readonly Color32 TUTORIAL_PRIMARY_COLOR = new(89, 145, 210, 255);
		}

		public static class Retries
		{
			public static readonly float[] DEFAULT = { 5, 5, 5, 5 };
			public static readonly float[] IMAGES_DEFAULT = { 10, 10, 10, 10 };
		}

		public static class DeepLinks
		{
			public const string ONBOARDING = "onboarding";
			public const string INFINITY = "infinity";
			public const string SHOP = "notification_free_hint";
			public const string HELPERS = "promt_notification";
		}

		public static class Constants
		{
			public const int PHONE_SPACE = 75;
			public const int TABLET_SPACE = 150;
		}

		public static class Migration
		{
			public const string MigrationPrefsKey = "mpk";
			public const string NegativeThemeIndexHealingCompletedKey = "ntihck";
		}
	}
}
