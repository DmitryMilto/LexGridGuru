using System;
using System.Collections.Generic;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.Themes.Main
{
	[Serializable]
	public class ReactThemes : PersistData
	{
		[JsonProperty("theme")]
		public ThemeData Theme { get; set; }
		[JsonProperty("themeIndex")]
		public int ThemeIndex { get; set; }
		[JsonProperty("expectedIndex")]
		public int ExpectedIndex { get; set; }
		[JsonProperty("loopedIndex")]
		public int LoopedIndex { get; set; }
		[JsonProperty("nextTheme")]
		public string NextTheme { get; set; }
		[JsonProperty("todayDate")]
		public string TodayDate { get; set; }
		[JsonProperty("todayThemes")]
		public List<ThemeData> TodayThemes { get; set; }
		[JsonProperty("todayCompletedThemesCount")]
		public int TodayCompletedThemesCount { get; set; }
		[JsonProperty("activeTodayThemeIndex")]
		public int? ActiveTodayThemeIndex { get; set; }
		[JsonProperty("isThemesLoading")]
		public bool IsThemesLoading { get; set; }
		[JsonProperty("modeLevels")]
		public int ModeLevels { get; set; }
		[JsonProperty("modeWords")]
		public int ModeWords { get; set; }
		[JsonProperty("isNewGame")]
		public bool IsNewGame { get; set; }
		[JsonProperty("themesMapping")]
		public List<ThemesMappingItem> ThemesMapping { get; set; }
	}
}
