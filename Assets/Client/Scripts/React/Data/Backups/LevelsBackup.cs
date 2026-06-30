using System;
using Client.Scripts.React.Models;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Backups
{
	[Serializable]
	public class LevelsBackup
	{
		[JsonProperty("level")]
		public ReactLevelData Levels { get; set; }

		[JsonProperty("levelDaily")]
		public ReactLevelData LevelsDaily { get; set; }

		[JsonProperty("levelBooks")]
		public ReactLevelData LevelsBooks { get; set; }

		[JsonProperty("levelBundles")]
		public ReactLevelData LevelsBundles { get; set; }
	}
}
