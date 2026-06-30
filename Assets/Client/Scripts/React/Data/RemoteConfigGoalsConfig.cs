using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data
{
	[Serializable]
	public class RemoteConfigGoalsConfig
	{
		[JsonProperty("goals")]
		public List<List<string>> Goals { get; set; }
		
		[JsonProperty("levels")]
		public Dictionary<string, List<int>> Metrics { get; set; }
		
		[JsonProperty("daysToIncreaseLevel")]
		public int DaysToIncreaseLevel { get; set; }
		
		[JsonProperty("daysToReduceLevel")]
		public int DaysToReduceLevel { get; set; }
		
		[JsonProperty("noSessionDaysToReduceLevel")]
		public int NoSessionDaysToReduceLevel { get; set; }
	}
}
