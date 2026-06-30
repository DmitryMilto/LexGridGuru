using System;
using System.Collections.Generic;
using System.Reflection;
using Client.Localizations;
using Client.RemoteConfig;
using Client.Scripts.DataManager.Services;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Severex.Cheats;
using Severex.Core.Tools;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;

#if CHEATS
namespace Client.Scripts.Cheats
{
	[UsedImplicitly]
	public class RemoteConfigCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly FeaturesStateService _featuresStateService;

		private const string NAME_TAB = "RemoteConfigCheats";

		public RemoteConfigCheats(CheatsWindowController cheatsWindowController,
								  FeaturesStateService featuresStateService)
		{
			_cheatsWindowController = cheatsWindowController;
			_featuresStateService = featuresStateService;
		}

		public void Build()
		{
			InitCommonParams();
			InitConfigs();
			InitSubUrlSection();
		}

		private void InitCommonParams()
		{
			string GetParam<TKey, T>(string paramName, TKey key)
				where TKey : System.Enum
			{
				if (typeof(T) == typeof(int)) return $"{paramName}: {RemoteConfigManager.GetInt(key)}";

				if (typeof(T) == typeof(string))
				{
					var value = RemoteConfigManager.GetString(key);
					value = string.IsNullOrEmpty(value) ? "-" : value;

					return $"{paramName}: {value}";
				}

				if (typeof(T) == typeof(float)) return $"{paramName}: {RemoteConfigManager.GetFloat(key)}";
				if (typeof(T) == typeof(bool)) return $"{paramName}: {RemoteConfigManager.GetBool(key)}";

				return "something went wrong";
			}

			var s = _cheatsWindowController.GetSection("CommonParams", NAME_TAB);
			s.AddDynamicLabel(() => GetParam<RemoteKey, int>("gamesWithoutInters", RemoteKey.gamesWithoutInters));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<CoreModuleRemoteKey, string>("ads_interstitial_potential",
				CoreModuleRemoteKey.ad_inter_placements_off));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<RemoteKey, int>("freeHintInterval", RemoteKey.freeHintInterval));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<RemoteKey, string>("ab_group_name", RemoteKey.ab_group_name));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<CoreModuleRemoteKey, string>("ab_test_name", CoreModuleRemoteKey.ab_test_name));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<RemoteKey, string>("cpaConditionMet", RemoteKey.cpaConditionMet));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<CoreModuleRemoteKey, int>("cpeEventLevelsCount", CoreModuleRemoteKey.cpe_n_all));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<RemoteKey, int>("freeHints", RemoteKey.freeHints));
			s.AddLineBreaker();
			s.AddDynamicLabel(() => GetParam<RemoteKey, bool>("keyboardWithExtraSymbols", RemoteKey.keyboardWithExtraSymbols));
			s.AddLineBreaker();
		}

		private void InitConfigs()
		{
			void LogUrlsConfig<TKey>(string key, TKey remoteKey)
				where TKey : System.Enum =>
				DDebug.Log($"[{key}]: {RemoteConfigManager.GetString(remoteKey)}");

			var s = _cheatsWindowController.GetSection("Configs", NAME_TAB);

			s.AddButton("onboardingGameEndEvents",
				() => LogUrlsConfig("onboardingGameEndEvents", CoreModuleRemoteKey.onboarding_game_end_events));
			s.AddButton("logRemoteConfigJson", LogRemoteConfigJson);
		}

		private static void LogRemoteConfigJson()
		{
			if (!RemoteConfigManager.IsInitialized)
			{
				DDebug.LogWarning("[RemoteConfigCheats] RemoteConfigManager is not initialized.");
				return;
			}

			var defaults = GetAllRegisteredDefaults();
			if (defaults == null || defaults.Count == 0)
			{
				DDebug.LogWarning("[RemoteConfigCheats] No registered remote config defaults were found.");
				return;
			}

			var result = new SortedDictionary<string, object>(StringComparer.Ordinal);
			foreach (var pair in defaults)
			{
				var key = pair.Key;
				var remoteValue = pair.Value;
				result[key] = GetValueByRemoteType(key, remoteValue);
			}

			var json = JsonConvert.SerializeObject(result, Formatting.Indented);
			DDebug.Log($"[RemoteConfigCheats] Dump remote config as JSON:\n{json}");
		}

		private static Dictionary<string, RemoteConfigValue> GetAllRegisteredDefaults()
		{
			var platformField = typeof(RemoteConfigManager).GetField("_platform",
				BindingFlags.Static | BindingFlags.NonPublic);
			var platform = platformField?.GetValue(null);
			if (platform == null) return null;

			var defaultsField = typeof(ARemoteConfigPlatform).GetField("_defaults",
				BindingFlags.Instance | BindingFlags.NonPublic);
			return defaultsField?.GetValue(platform) as Dictionary<string, RemoteConfigValue>;
		}

		private static object GetValueByRemoteType(string key, RemoteConfigValue remoteValue)
		{
			var defaultValue = remoteValue.DefaultValue;
			try
			{
				if (defaultValue is int) return RemoteConfigManager.GetInt(key);
				if (defaultValue is float) return RemoteConfigManager.GetFloat(key);
				if (defaultValue is bool) return RemoteConfigManager.GetBool(key);
				if (defaultValue is string) return RemoteConfigManager.GetString(key);
			}
			catch (Exception e)
			{
				DDebug.LogWarning($"[RemoteConfigCheats] Failed to read key {key}: {e.Message}");
			}

			return defaultValue;
		}

		private void InitSubUrlSection()
		{
			const string partOfKey = "themesSuburl";

			string GetUrlForLanguage(string lang, string key) =>
				$"{lang}: {RemoteConfigManager.GetString(partOfKey + key)}";

			var s = _cheatsWindowController.GetSection("SubUrls", NAME_TAB);

			foreach (var lang in AppLocalization.SUPPORT_LANGUAGES)
			{
				var key = AppLocalization.CheatStringMapping[lang].ToUpper();
				s.AddDynamicLabel(() => GetUrlForLanguage(lang.ToString(), key));
			}
		}

	}
}
#endif
