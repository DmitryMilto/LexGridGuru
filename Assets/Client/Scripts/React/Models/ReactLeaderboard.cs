using System;
using System.Collections.Generic;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models
{
	[Serializable]
	public class ReactLeaderboard : PersistData
	{
		[JsonProperty("userPoints")]
		public int UserPoints { get; set; }
		
		[JsonProperty("userRank")]
		public string UserRank { get; set; }
		
		[JsonProperty("previosRank")]
		public string PreviosRank { get; set; }
		
		[JsonProperty("previosPoints")]
		public int PreviosPoints { get; set; }
		
		[JsonProperty("userName")]
		public string UserName { get; set; }
		
		[JsonProperty("leaderboardUsers")]
		public List<LeaderboardUser> LeaderboardUsers { get; set; }
		
		[JsonProperty("lastLeaderboardUpdate")]
		public long? LastLeaderboardUpdate { get; set; }
	}
}
