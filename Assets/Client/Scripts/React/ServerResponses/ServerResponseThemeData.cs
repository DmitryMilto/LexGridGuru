using System;
using System.Collections.Generic;
using Client.Scripts.Data.Levels;
using Newtonsoft.Json;

namespace Client.Scripts.React.ServerResponses
{
	[Serializable]
	public class ServerResponseThemeData
	{
		/// <summary>Ключ темы (обычно timestamp).</summary>
		[JsonProperty("key")]
		public long Key { get; set; }

		/// <summary>Название темы.</summary>
		[JsonProperty("name")]
		public string Name { get; set; }

		/// <summary>Приоритет (используется при зацикливании контента).</summary>
		[JsonProperty("prior")]
		public int Prior { get; set; }

		/// <summary>Список уровней.</summary>
		[JsonProperty("levels")]
		public List<ReactThemeLevel> Levels { get; set; }

		/// <summary>Время последнего обновления (Unix-время).</summary>
		[JsonProperty("lastupdate")]
		public long LastUpdate { get; set; }

		/// <summary>Язык темы.</summary>
		[JsonProperty("lang")]
		public string Lang { get; set; }

		/// <summary>Есть ли большая иконка.</summary>
		[JsonProperty("hasLargeIcon")]
		public bool HasLargeIcon { get; set; }

		[JsonProperty("isLooped")] public bool IsLooped { get; set; }
	}
}
