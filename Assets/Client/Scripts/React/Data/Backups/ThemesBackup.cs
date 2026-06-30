using System;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Models.Themes.Main;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Backups
{
	[Serializable]
	public class ThemesBackup
	{
		[JsonProperty("themes")]
		public ReactThemes Themes { get; set; }

		[JsonProperty("themesDaily")]
		public object ThemesDaily { get; set; }

		[JsonProperty("themesBooks")]
		public object ThemesBooks { get; set; }
	}
}
