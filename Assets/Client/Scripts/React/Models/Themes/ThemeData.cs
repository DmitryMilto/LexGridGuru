using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.Themes
{
	[Serializable]
	public class ThemeData
	{
		[JsonProperty("key")]
		public long Key { get; set; }

		[JsonProperty("prior")]
		public int Prior { get; set; }

		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("icon")]
		public string Icon { get; set; }
		
		[JsonProperty("levels")]
		public List<LevelData> Levels { get; set; }

		[JsonProperty("medium_icon")]
		public string MediumIcon { get; set; }

		[JsonProperty("large_icon")]
		public string LargeIcon { get; set; }

		[JsonProperty("lastupdate")]
		public long Lastupdate { get; set; }

		[JsonProperty("publish")]
		public bool Publish { get; set; }

		[JsonProperty("mobile_illustration")]
		public string MobileIllustration { get; set; }

		[JsonProperty("tablet_illustration")]
		public string TabletIllustration { get; set; }

		[JsonProperty("icon_mobile_illustration")]
		public string IconMobileIllustration { get; set; }

		[JsonProperty("icon_tablet_illustration")]
		public string IconTabletIllustration { get; set; }

		[JsonProperty("lang")]
		public string Lang { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("themeIndex")]
		public int ThemeIndex { get; set; }

		[JsonProperty("isSpecial")]
		public bool? IsSpecial { get; set; }

		[JsonProperty("hasDifference")]
		public bool? HasDifference { get; set; }
	}
}
