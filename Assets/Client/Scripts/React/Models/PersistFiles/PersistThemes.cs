using System;
using System.Collections.Generic;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.SpecialClass;
using Client.Scripts.React.Models.Themes;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
	/// <summary>
	/// Представляет корневую структуру файла persist-themes.
	/// </summary>
	[Serializable]
	public class PersistThemes : PersistData
	{
		[JsonProperty("theme")]
		public string ThemeRaw { get; set; }

		[JsonProperty("themeIndex")]
		public string ThemeIndexRaw { get; set; }

		[JsonProperty("expectedIndex")]
		public string ExpectedIndexRaw { get; set; }

		[JsonProperty("loopedIndex")]
		public string LoopedIndexRaw { get; set; }

		[JsonProperty("nextTheme")]
		public string NextThemeRaw { get; set; }

		[JsonProperty("todayThemes")]
		public string TodayThemesRaw { get; set; }

		[JsonProperty("todayCompletedThemesCount")]
		public string TodayCompletedThemesCountRaw { get; set; }

		[JsonProperty("activeTodayThemeIndex")]
		public string ActiveTodayThemeIndexRaw { get; set; }

		[JsonProperty("isThemesLoading")]
		public string IsThemesLoadingRaw { get; set; }

		[JsonProperty("modeLevels")]
		public string ModeLevelsRaw { get; set; }

		[JsonProperty("modeWords")]
		public string ModeWordsRaw { get; set; }

		[JsonProperty("isNewGame")]
		public string IsNewGameRaw { get; set; }

		[JsonProperty("themesMapping")]
		public string ThemesMappingRaw { get; set; }

		[JsonProperty("todayDate")]
		public string TodayDateRaw { get; set; }

		// Свойства для получения типизированных данных
		[JsonIgnore]
		public ThemeData Theme
		{
			get =>
				!string.IsNullOrEmpty(ThemeRaw) && ThemeRaw != "null"
					? JsonConvert.DeserializeObject<ThemeData>(ThemeRaw)
					: null;
			set => ThemeRaw = JsonConvert.SerializeObject(value);
		}

		[JsonIgnore]
		public int ThemeIndex
		{
			get => int.TryParse(ThemeIndexRaw, out var v) ? v : 0;
			set => ThemeIndexRaw = value.ToString();
		}

		[JsonIgnore]
		public int ExpectedIndex
		{
			get => int.TryParse(ExpectedIndexRaw, out var v) ? v : 0;
			set => ExpectedIndexRaw = value.ToString();
		}

		[JsonIgnore]
		public int LoopedIndex
		{
			get => int.TryParse(LoopedIndexRaw, out var v) ? v : -1;
			set => LoopedIndexRaw = value.ToString();
		}

		[JsonIgnore]
		public string NextTheme
		{
			get
			{
				if (string.IsNullOrWhiteSpace(NextThemeRaw) || NextThemeRaw == "null")
					return null;

				return NextThemeRaw.Unwrap();
			}
			set => NextThemeRaw = value == null ? "null" : value.ToReactString();
		}

		[JsonIgnore]
		public List<ThemeData> TodayThemes
		{
			get =>
				!string.IsNullOrEmpty(TodayThemesRaw) && TodayThemesRaw != "null"
					? JsonConvert.DeserializeObject<List<ThemeData>>(TodayThemesRaw)
					: new List<ThemeData>();
			set => TodayThemesRaw = JsonConvert.SerializeObject(value);
		}

		[JsonIgnore]
		public int TodayCompletedThemesCount
		{
			get => int.TryParse(TodayCompletedThemesCountRaw, out var v) ? v : 0;
			set => TodayCompletedThemesCountRaw = value.ToString();
		}

		[JsonIgnore]
		public int? ActiveTodayThemeIndex
		{
			get => int.TryParse(ActiveTodayThemeIndexRaw, out var v) ? v : (int?)null;
			set => ActiveTodayThemeIndexRaw = value.ToReactString();
		}

		[JsonIgnore]
		public bool IsThemesLoading
		{
			get => bool.TryParse(IsThemesLoadingRaw, out var result) && result;
			set => IsThemesLoadingRaw = value.ToReactString();
		}

		[JsonIgnore]
		public int ModeLevels
		{
			get => int.TryParse(ModeLevelsRaw, out var v) ? v : 0;
			set => ModeLevelsRaw = value.ToString();
		}

		[JsonIgnore]
		public int ModeWords
		{
			get => int.TryParse(ModeWordsRaw, out var v) ? v : 0;
			set => ModeWordsRaw = value.ToString();
		}

		[JsonIgnore]
		public bool IsNewGame
		{
			get => bool.TryParse(IsNewGameRaw, out var result) && result;
			set => IsNewGameRaw = value.ToReactString();
		}

		[JsonIgnore]

		public List<ThemesMappingItem> ThemesMapping
		{
			get =>
				!string.IsNullOrEmpty(ThemesMappingRaw) && ThemesMappingRaw != "null"
					? JsonConvert.DeserializeObject<List<ThemesMappingItem>>(ThemesMappingRaw)
					: new List<ThemesMappingItem>();
			set => ThemesMappingRaw = JsonConvert.SerializeObject(value);
		}

		[JsonIgnore]
		public string TodayDate
		{
			get => TodayDateRaw.Unwrap();
			set => TodayDateRaw = value.ToReactString();
		}
	}
}
