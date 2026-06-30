using System;
using System.Collections.Generic;

namespace Client.Scripts.Analytics
{
	public static class AnalyticsConstants // TODO: Remove modules events if not used
	{
		// Consent & ATT
		public const string CONSENT_DOWNLOAD = "consent_download";

		// Onboarding tutorial & games
		// Onboarding games (templated)

		public const string ONBOARDING_FIRST_GAME_START = "onboarding_game_1_start";

		public const int MAX_TUTORIAL_STEP = 5;
		public static readonly HashSet<int> ONBOARDING_TUTORIAL_STEPS = new HashSet<int> { 1, 2, 3, 4, 5 };
		public const string ONBOARDING_TUTORIAL_STEP_END_FORMAT = "onboarding_tutorial_step{0}_end";

		public const string ONBOARDING_TUTORIAL_START = "onboarding_tutorial_start";
		public const string ONBOARDING_TUTORIAL_END = "onboarding_tutorial_end";
		public const string ONBOARDING_TUTORIAL_STEP6_END = "onboarding_tutorial_step6_end";
		public const string ONBOARDING_TUTORIAL_STEP7_SHOW = "onboarding_tutorial_step7_show";
		public const string ONBOARDING_TUTORIAL_STEP7_END = "onboarding_tutorial_step7_end";
		public const string ONBOARDING_TUTORIAL_STEP8_END = "onboarding_tutorial_step8_end";
		public const string ONBOARDING_TUTORIAL_STEP9_END = "onboarding_tutorial_step9_end";

		// CPE/CPA
		public const string CPA_CONDITION_MET = "cpa_condition_met";

		// Purchases & subscriptions
		public const string PURCHASE_VALIDATION_ERROR = "purchase_validation_error";

		// Gameplay
		public const string GAME_START = "game_start";
		public const string GAME_START_TOUCH = "game_start_touch";
		public const string GAME_RESTART = "game_restart";
		public const string GAME_WIN = "game_win";
		public const string GAME_QUIT = "game_quit";
		public const string GAME_CONTINUE = "game_continue";
		public const string GAME_WORD_END = "game_word_end";
		public const string GAME_LETTER_FAIL = "game_letter_fail";
		public const string GAME_LETTER_WIN = "game_letter_win";

		// Connection
		public const string NO_CONNECTION_SHOW = "no_connection_show";

		// Rate us
		public const string RATE_US_SHOW = "rate_us_show";
		public const string RATE_US_ACTION = "rate_us_action";

		// Shop
		public const string SHOP_SHOW = "shop_show";
		public const string SHOP_ACTION = "shop_action";

		// Subscription UI
		public const string SUBSCRIPTION_SHOW = "subscription_show";
		public const string SUBSCRIPTION_ACTION = "subscription_action";

		// Daily & leaderboard
		public const string DAILY_BONUS_SHOW = "daily_bonus_show";
		public const string DAILY_BONUS_ACTION = "daily_bonus_action";
		public const string LEADERBOARD_SHOW = "leaderboard_show";

		// Name
		public const string NAME_SHOW = "name_show";
		public const string NAME_ACTION = "name_action";

		// Special offer popup
		public const string SPECIAL_OFFER_POPUP_SHOW = "special_offer_popup_show";
		public const string SPECIAL_OFFER_POPUP_ACTION = "special_offer_popup_action";

		// Statistics & daily
		public const string STATISTICS_SHOW = "statistics_show";
		public const string TODAY_CHALLENGE_SHOW = "today_challenge_show";

		// Settings & keyboard
		public const string LANGUAGE_UPDATE = "language_update";
		public const string FONT_SIZE_SHOW = "font_size_show";
		public const string FONT_SIZE_CLOSE = "font_size_close";
		public const string SETTINGS_HIGHLIGHT_CELLS_ACTION = "settings_highlight_cells_action";
		public const string ONBOARDING_TUTORIAL_KEYBOARD_SHOW = "onboarding_tutorial_keyboard_show";
		public const string ONBOARDING_TUTORIAL_KEYBOARD_ACTION = "onboarding_tutorial_keyboard_action";
		public const string KEYBOARD_UPDATE = "keyboard_update";
		public const string TUTORIAL_START = "tutorial_start";
		public const string TUTORIAL_END = "tutorial_end";

		// Shop free hint
		public const string SHOP_FREE_HINT_ACTION = "shop_free_hint_action";

		// Special gift
		public const string SPECIAL_GIFT_SHOW = "special_gift_show";
		public const string SPECIAL_GIFT_ACTION = "special_gift_action";

		// Quit/Exit popups
		public const string QUIT_APP_POPUP_SHOW = "quit_app_popup_show";
		public const string QUIT_APP_POPUP_ACTION = "quit_app_popup_action";
		public const string EXIT_GAME_POPUP_SHOW = "exit_game_popup_show";
		public const string EXIT_GAME_POPUP_ACTION = "exit_game_popup_action";
		public const string BLOCK_START_POPUP_SHOW = "block_start_popup_show";
		public const string BLOCK_START_POPUP_ACTION = "block_start_popup_action";

		// Main content
		public const string MAIN_CONTENT_COMPLETION = "main_content_completion";
		
		//Window
		public const string MENU_WINDOW_SHOW = "main_screen_show";
		
		//7.0.4 fix 
		public const string LOADING_INDEX_RESTORED = "loading_index_restored";
	}
}
