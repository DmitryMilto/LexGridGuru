using System;
using Client.Scripts.React.Models;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Levels
{
	[Serializable]
	public class ReactLevelDailyProgress
	{
		[JsonProperty("level")]
		public ReactLevelData Level { get; set; }

		[JsonProperty("isNewGame")]
		public bool IsNewGame { get; set; }
	}
}
