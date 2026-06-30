using System;
using Client.Scripts.React.Models;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Backups
{
	[Serializable]
	public class BackupLeaderboard
	{
		[JsonProperty("leaderBoard")]
		public ReactLeaderboard LeaderBoard { get; set; }

		[JsonProperty("sessionDate")]
		public string SessionDate { get; set; }
	}
}
