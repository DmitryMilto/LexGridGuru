using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Severex.Core.Localizations;
using UnityEngine;
using Application = UnityEngine.Device.Application;
using LockitKey = Severex.Localizations.LockitKey;

namespace Client.Localizations
{
	public static class AppLocalization
	{
		public static readonly Dictionary<KeyboardType, string> KEYBOARD_TYPE_LOCALIZATION_KEYS_MAPPING = new()
		{
			{ KeyboardType.Qwerty, "QWERTY" },
			{ KeyboardType.Azerty, "AZERTY" },
			{ KeyboardType.Qwertz, "QWERTZ" },
		};

		public static readonly Dictionary<FontSize, string> FONT_SIZE_LOCALIZATION_KEYS_MAPPING = new()
		{
			{ FontSize.Default, LockitKey.FONT_SIZE_NORMAL },
			{ FontSize.Middle, LockitKey.FONT_SIZE_MEDIUM },
			{ FontSize.Large, LockitKey.FONT_SIZE_LARGE },
		};

		private static readonly Dictionary<SystemLanguageSeverex, string> STRING_MAPPING = new()
		{
			{ SystemLanguageSeverex.French, "fr" },
			{ SystemLanguageSeverex.Spanish, "es" },
			{ SystemLanguageSeverex.Russian, "ru" },
			{ SystemLanguageSeverex.German, "de" },
			{ SystemLanguageSeverex.Polish, "pl" },
			{ SystemLanguageSeverex.English, "en" },
		};

		private static readonly Dictionary<string, SystemLanguageSeverex> STRING_MAPPING_REVERSE = new()
		{
			{ "fr", SystemLanguageSeverex.French },
			{ "es", SystemLanguageSeverex.Spanish },
			{ "ru", SystemLanguageSeverex.Russian },
			{ "de", SystemLanguageSeverex.German },
			{ "pl", SystemLanguageSeverex.Polish },
			{ "en", SystemLanguageSeverex.English },
		};

#if RT_DEV && CHEATS
		public static Dictionary<SystemLanguageSeverex, string> CheatStringMapping => STRING_MAPPING;
#endif

		// TODO: need to move to SO for different features
		/// <summary>
		/// Список поддерживаемых языков.
		/// DON'T CHANGE ORDER OF LANGUAGES IN THIS LIST
		/// </summary>
		public static readonly List<SystemLanguageSeverex> SUPPORT_LANGUAGES = new()
		{
			SystemLanguageSeverex.German,
			SystemLanguageSeverex.English,
			SystemLanguageSeverex.Spanish,
			SystemLanguageSeverex.French,
			SystemLanguageSeverex.Polish,
			SystemLanguageSeverex.Russian,
		};

		/// <summary>
		/// Текущий язык приложения.
		/// </summary>
		public static SystemLanguageSeverex CurrentLanguage
		{
			get
			{
				var currentLanguage = (SystemLanguageSeverex)PlayerPrefs.GetInt(
					GameConstants.Localization.LanguageCurrentKey,
					(int)Application.systemLanguage);

				return SUPPORT_LANGUAGES.Contains(currentLanguage) ? currentLanguage : SystemLanguageSeverex.English;
			}
			set
			{
				if (!SUPPORT_LANGUAGES.Contains(value)) return;

				PlayerPrefs.SetInt(GameConstants.Localization.LanguageCurrentKey, (int)value);

				LocalizationManager.SetLanguage(value).Forget();
			}
		}

		public static string GetCurrentLanguageString()
		{
			return GetLanguageString(CurrentLanguage);
		}

		public static string GetLanguageString(SystemLanguageSeverex language) =>
			STRING_MAPPING.TryGetValue(language, out var result)
				? result
				: CurrentLanguage.ToString()[..2];

		public static bool TryGetSupportedLanguage(string languageCode, out SystemLanguageSeverex language) =>
			STRING_MAPPING_REVERSE.TryGetValue(languageCode, out language);

		// if need to scale this functionality, must to change all logic, have no time right now for good solution
		public static string GetKeyboardTypeString(KeyboardType keyboardType)
		{
			switch (keyboardType)
			{
				case KeyboardType.Qwerty:
					return "QWERTY";
				case KeyboardType.Qwertz:
					return "QWERTZ";
				case KeyboardType.Azerty:
					return "AZERTY";
				default:
					return "QWERTY";
			}
		}
	}
}
