using System;
using System.Collections.Generic;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
	[Serializable]
	public class PersistLeaderBoard : PersistData
	{
		[JsonProperty("userPoints")]
		public string UserPoints { get; set; }

		[JsonProperty("userRank")]
		private string _userRank;
		
		[JsonIgnore]
		public string UserRank
		{
			get => _userRank.Unwrap();
			set => _userRank = value.ToReactString();
		}
		
		[JsonProperty("previosRank")]
		private string _previosRank;

		[JsonIgnore]
		public string PreviosRank
		{
			get => _previosRank.Unwrap();
			set => _previosRank = value.ToReactString();
		}
		
		[JsonProperty("previosPoints")]
		public string PreviosPoints { get; set; }
		
		[JsonProperty("userName")]
		private string _userName;

		[JsonIgnore]
		public string UserName
		{
			get => _userName.Unwrap();
			set => _userName = value.ToReactString();
		}

		[JsonProperty("leaderboardUsers")]
		private string _leaderboardUsersRaw;
		
		[JsonProperty("lastLeaderboardUpdate")]
		public string LastLeaderboardUpdate { get; set; }

		[JsonIgnore]
		public List<LeaderboardUser> LeaderboardUsers
		{
			get =>
				!string.IsNullOrEmpty(_leaderboardUsersRaw) && _leaderboardUsersRaw != "null"
					? JsonConvert.DeserializeObject<List<LeaderboardUser>>(_leaderboardUsersRaw)
					: new List<LeaderboardUser>();
			set => _leaderboardUsersRaw = JsonConvert.SerializeObject(value);
		}

	}

	[Serializable]
	public class LeaderboardUser
    {
        /// <summary>Имя пользователя.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>Очки пользователя.</summary>
		[JsonProperty("points")]
        public int Points { get; set; }

        /// <summary>Максимальный достигнутый уровень.</summary>
		[JsonProperty("maxLevel")]
        public int MaxLevel { get; set; }

		/// <summary>Данные о классе пользователя.</summary>
		[JsonProperty("classData")]
		public ClassData ClassData { get; set; }
    }

    public class ClassData
    {
        /// <summary>Название класса.</summary>
		[JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>Локализованное название класса.</summary>
		[JsonProperty("localizedName")]
        public string LocalizedName { get; set; }

        /// <summary>Количество квизов для класса.</summary>
		[JsonProperty("quizzes")]
        public int Quizzes { get; set; }

        /// <summary>Буква класса (если есть).</summary>
		[JsonProperty("letter")]
        public string Letter { get; set; }

        /// <summary>Иконка класса.</summary>
		[JsonProperty("icon")]
        public int Icon { get; set; }

        /// <summary>Черно-белая иконка класса.</summary>
		[JsonProperty("iconBW")]
        public int IconBW { get; set; }

        /// <summary>Цвет класса (если есть).</summary>
		[JsonProperty("color")]
        public string Color { get; set; }

        /// <summary>Большая иконка класса (если есть).</summary>
		[JsonProperty("iconLarge")]
        public int IconLarge { get; set; }

        /// <summary>Общее количество квизов.</summary>
		[JsonProperty("totalQuizzes")]
        public int TotalQuizzes { get; set; }

        /// <summary>Состояние класса (например, "locked").</summary>
		[JsonProperty("state")]
        public string State { get; set; }
    }
}