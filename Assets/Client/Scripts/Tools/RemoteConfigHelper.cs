using System;
using Client.Localizations;
using JetBrains.Annotations;
using Severex.Core.Localizations;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.Scripts.Tools
{
	public static class RemoteConfigHelper
	{
		private const string FIRST_PART_OF_KEY = "themesSuburl";
		private const string FIRST_PART_OF_DAILY_GOALS_KEY = "dailyGoalsGroup";

#if RT_DEV && CHEATS
		[CanBeNull] public static string CHEAT_GROUP;
#endif

		public static string GetThemesGroupKey(SystemLanguageSeverex language)
		{
			var partOfKey = AppLocalization.GetLanguageString(language).ToUpper();

			var serverGroupKey = RemoteConfigManager.GetString(FIRST_PART_OF_KEY + partOfKey);
			var start = serverGroupKey.IndexOf('/') + 1;
			var end = serverGroupKey.LastIndexOf('/');

			try
			{
				return
#if RT_DEV && CHEATS
					CHEAT_GROUP ??
#endif
					serverGroupKey.Substring(start, end - start);
			}
			catch
			{
				var exception = new Exception("Can't parse themes suburl from remote config. " +
											  $"Full key: {serverGroupKey}, start: {start}, end: {end}");

				Debug.LogException(exception);

				return "";
			}
		}

#if RT_DEV && CHEATS
		public static void CheatSetThemesGroup(string groupKey)
		{
			CHEAT_GROUP = groupKey;
		}
#endif
	}
}
