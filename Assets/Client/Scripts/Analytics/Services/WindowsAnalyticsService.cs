using System.Collections.Generic;
using Client.Localizations;
using Client.Scripts.Data;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Localizations;
using Severex.Core.Session;

namespace Client.Scripts.Analytics.Services
{
	[UsedImplicitly]
	public class WindowsAnalyticsService : ADefaultAnalyticsService
	{
		public static readonly Dictionary<string, (string, int)> SHOP_WINDOW_ACTIONS_AND_AMOUNTS = new()
		{
			{ GameConstants.Products.HintPacks_20, ("hint", 20) },
			{ GameConstants.Products.HintPacks_50, ("hint", 50) },
			{ GameConstants.Products.RemoveAdsKey, ("remove_ads", 1) },
		};

		private static readonly Dictionary<FontSize, string> FONTS_ANALYTICS_MAPPING = new()
		{
			{ FontSize.Default, "normal" },
			{ FontSize.Middle, "medium" },
			{ FontSize.Large, "large" },
		};

		public void SendShopWindowOpen(string placement)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", placement },
			};

			Send(AnalyticsConstants.SHOP_SHOW, parameters: parameters, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendShopAction(string placement, string action, int? amount = null)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", placement },
				{ "action", action }
			};

			if (amount != null) parameters.Add("amount", amount.Value);

			Send(AnalyticsConstants.SHOP_ACTION, parameters: parameters, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendSubscriptionWindowOpen(string placement)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", placement },
			};

			Send(AnalyticsConstants.SUBSCRIPTION_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendSubscriptionAction(string placement, string action)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", placement },
				{ "action", action }
			};

			Send(AnalyticsConstants.SUBSCRIPTION_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendChangeNamePopupShow(string userName)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "userName", userName },
			};

			Send(AnalyticsConstants.NAME_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendChangeNamePopupAction(string userName, string action)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "userName", userName },
				{ "action", action }
			};

			Send(AnalyticsConstants.NAME_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendStatisticsWindowOpen() =>
			Send(AnalyticsConstants.STATISTICS_SHOW, analyticsEnum: AnalyticPlatforms.Firebase);

		public void SendLanguageUpdate(SystemLanguageSeverex oldLang, SystemLanguageSeverex newLang)
		{
			var oldLangStr = AppLocalization.GetLanguageString(oldLang);
			var newLangStr = AppLocalization.GetLanguageString(newLang);

			var parameters = new Dictionary<string, object>
			{
				{ "old", oldLangStr },
				{ "new", newLangStr },
			};

			Send(AnalyticsConstants.LANGUAGE_UPDATE, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendLanguageUpdateOnStart(string oldLang, SystemLanguageSeverex newLang)
		{
			var newLangStr = AppLocalization.GetLanguageString(newLang);

			var parameters = new Dictionary<string, object>
			{
				{ "old", oldLang },
				{ "new", newLangStr },
				{ "session_id", SessionManager.SessionID }
			};

			Send(AnalyticsConstants.LANGUAGE_UPDATE, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase, ignoreDefaults: true);
		}

		public void SendChangeFontSizePopupOpen() =>
			Send(AnalyticsConstants.FONT_SIZE_SHOW,
				analyticsEnum: AnalyticPlatforms.Firebase);

		public void SendChangeFontSizePopupClosed(FontSize fontSize)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "font_size_old", FONTS_ANALYTICS_MAPPING[fontSize] },
			};

			Send(AnalyticsConstants.FONT_SIZE_CLOSE, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendTutorialStart(string placement)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", placement },
			};

			Send(AnalyticsConstants.TUTORIAL_START, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendTutorialEnd(string placement, int lastStep)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", placement },
				{ "last_step", lastStep },
			};

			Send(AnalyticsConstants.TUTORIAL_END, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendSettingsHighlightCellsAction(bool isEnabled)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "type", isEnabled ? "enable" : "disable" },
			};

			Send(AnalyticsConstants.SETTINGS_HIGHLIGHT_CELLS_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendKeyboardUpdate(KeyboardType oldKeyboardType, KeyboardType newKeyboardType,
									   string placement, SystemLanguageSeverex language)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "old", placement == "game_screen" ? "undefined" : MapKeyboardTypeToString(oldKeyboardType) },
				{ "new", MapKeyboardTypeToString(newKeyboardType) },
				{ "placement", placement },
				{ "language", AppLocalization.GetLanguageString(language) },
			};

			Send(AnalyticsConstants.KEYBOARD_UPDATE, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendExitGameWindowOpen() =>
			Send(AnalyticsConstants.EXIT_GAME_POPUP_SHOW, analyticsEnum: AnalyticPlatforms.Firebase);

		public void SendExitGameWindowAction(string action)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "action", action }
			};

			Send(AnalyticsConstants.EXIT_GAME_POPUP_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendQuitAppWindowOpen() =>
			Send(AnalyticsConstants.QUIT_APP_POPUP_SHOW, analyticsEnum: AnalyticPlatforms.Firebase);

		public void SendQuitAppWindowAction(string action)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "action", action }
			};

			Send(AnalyticsConstants.QUIT_APP_POPUP_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendStartGamePopupOpen(string type)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "type", type }
			};

			Send(AnalyticsConstants.BLOCK_START_POPUP_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendStartGamePopupAction(string type, string action)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "type", type },
				{ "action", action },
			};

			Send(AnalyticsConstants.BLOCK_START_POPUP_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendDailyBonusShow() =>
			Send(AnalyticsConstants.DAILY_BONUS_SHOW, analyticsEnum: AnalyticPlatforms.Firebase);

		public void SendDailyBonusAction() =>
			Send(AnalyticsConstants.DAILY_BONUS_ACTION, analyticsEnum: AnalyticPlatforms.Firebase);

		public void SendSpecialOfferPopupShow(SpecialOfferService.SpecialOfferAnalyticsData specialOfferAnalyticsData)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "themeName", specialOfferAnalyticsData.ThemeName },
				{ "theme_id", specialOfferAnalyticsData.ThemeID },
				{ "level_id", specialOfferAnalyticsData.LevelID },
				{ "level", specialOfferAnalyticsData.Level },
				{ "level_total_mode", specialOfferAnalyticsData.LevelTotalMode },
				{ "type", specialOfferAnalyticsData.Type },
				{ "placement", specialOfferAnalyticsData.Placement },
			};

			Send(AnalyticsConstants.SPECIAL_OFFER_POPUP_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendSpecialOfferPopupAction(SpecialOfferService.SpecialOfferAnalyticsData specialOfferAnalyticsData)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "themeName", specialOfferAnalyticsData.ThemeName },
				{ "theme_id", specialOfferAnalyticsData.ThemeID },
				{ "level_id", specialOfferAnalyticsData.LevelID.ToString() },
				{ "level", specialOfferAnalyticsData.Level },
				{ "level_total_mode", specialOfferAnalyticsData.LevelTotalMode },
				{ "action", specialOfferAnalyticsData.Action },
				{ "type", specialOfferAnalyticsData.Type },
				{ "placement", specialOfferAnalyticsData.Placement },
			};

			Send(AnalyticsConstants.SPECIAL_OFFER_POPUP_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendLeaderboardWindowShowWithThemeParams(LeaderboardAnalyticsParams leaderboardAnalyticsParams,
															 Place placement, RankType rankType,
															 int leaguePosition, int totalPosition)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "themeName", leaderboardAnalyticsParams.ThemeName },
				{ "theme_id", leaderboardAnalyticsParams.ThemeID },
				{ "level_id", leaderboardAnalyticsParams.LevelID },
				{ "level", leaderboardAnalyticsParams.Level },
				{ "level_total_mode", leaderboardAnalyticsParams.LevelTotalMode },
				{ "placement", MapPlaceToString(placement) },
				{ "league_number", MapRankToLeagueNumber(rankType) },
				{ "league_position", leaguePosition },
				{ "total_position", totalPosition },
			};

			Send(AnalyticsConstants.LEADERBOARD_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendLeaderboardWindowShowWithoutThemeParams(Place placement, RankType rankType,
																int leaguePosition, int totalPosition)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "placement", MapPlaceToString(placement) },
				{ "league_number", MapRankToLeagueNumber(rankType) },
				{ "league_position", leaguePosition },
				{ "total_position", totalPosition },
			};

			Send(AnalyticsConstants.LEADERBOARD_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendGameStartTouch(string themeName, long themeID, long levelID, int level,
									   string type, string placement)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "themeName", themeName },
				{ "theme_id", themeID },
				{ "level_id", levelID },
				{ "level", level },
				{ "type", type },
				{ "placement", placement },
			};

			Send(AnalyticsConstants.GAME_START_TOUCH, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendNoConnectionShow(NoInternetPlace place)
		{
			var parameters = new Dictionary<string, object>()
			{
				{ "reason", "no_internet" },
				{ "placement", MapNoInternetPlaceToString(place) }
			};

			Send(AnalyticsConstants.NO_CONNECTION_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendCustomNoConnectionShow(NoInternetPlace place, string reason)
		{
			var parameters = new Dictionary<string, object>()
			{
				{ "reason", reason },
				{ "placement", MapNoInternetPlaceToString(place) }
			};

			Send(AnalyticsConstants.NO_CONNECTION_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendCustomNoConnectionShow(string place, string reason)
		{
			var parameters = new Dictionary<string, object>()
			{
				{ "reason", reason },
				{ "placement", place }
			};

			Send(AnalyticsConstants.NO_CONNECTION_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOpenMenuWindow()
		{
			Send(AnalyticsConstants.MENU_WINDOW_SHOW, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOutOfMistakesPopupShow(Dictionary<string, object> additionalParams = null)
		{
			Send("out_of_mistakes_popup_show", additionalParams, AnalyticPlatforms.Firebase);
		}

		public void SendOutOfMistakesPopupAction(Dictionary<string, object> additionalParams = null)
		{
			Send("out_of_mistakes_popup_action", additionalParams, AnalyticPlatforms.Firebase);
		}

		private int MapRankToLeagueNumber(RankType rank)
		{
			return rank switch
			{
				RankType.RangGold => 1,
				RankType.RangSilver => 2,
				RankType.RangBronze => 3,
				_ => 0,
			};
		}

		private string MapPlaceToString(Place place)
		{
			return place switch
			{
				Place.MenuWindow => "main",
				Place.LeaderboardInGameplayFlow => "challenge_screen",
				Place.DailyChallengeWindow => "challenge_screen_button",
				_ => "unknown"
			};
		}

		private string MapNoInternetPlaceToString(NoInternetPlace place)
		{
			return place switch
			{
				NoInternetPlace.StartLevel => "main",
				NoInternetPlace.Main => "main",
				NoInternetPlace.WinWindow => "fact",
				NoInternetPlace.AfterTutorial => "after_tutor",
				NoInternetPlace.DailyChallenge => "challenge",
				NoInternetPlace.Leaderboard => "leaderboard",
				NoInternetPlace.Hint => "hint",
				NoInternetPlace.Shop => "shop",
				// NoInternetPlace.CantGetReward => "shop",
				NoInternetPlace.ChangeLanguage => "settings",
				NoInternetPlace.DeleteAccount => "settings",
				NoInternetPlace.SpecialOffer => "special_offer",
				NoInternetPlace.ExpertPass => "expert_pass",
				_ => "unknown"
			};
		}

		public static string MapKeyboardTypeToString(KeyboardType type) =>
			type switch
			{
				KeyboardType.Azerty => "AZERTY",
				KeyboardType.Qwertz => "QWERTZ",
				KeyboardType.Qwerty => "QWERTY",
				_ => "unknown"
			};
	}
}
