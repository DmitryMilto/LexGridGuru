using System;
using Client.Scripts.React.Models.SpecialClass;
using Client.Scripts.React.Serialization;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.PersistFiles
{
	[Serializable]
	public class PersistGame : PersistData
	{
		/// <summary>Отвечает за количество жизней (тип: int).</summary>
		[JsonProperty("lives")]
		public string LivesRaw { get; set; }

		[JsonIgnore]
		public int Lives {
			get
			{
				try
				{
					return int.TryParse(LivesRaw, out var result) ? result : 0;
				}
				catch
				{
					return 0;
				}
			}
		}

		/// <summary>Отвечает за время восстановления жизней (тип: long?).</summary>
		[JsonProperty("livesRecoveryTimestamp")]
		public string LivesRecoveryTimestampRaw { get; set; }

		[JsonIgnore]
		public long? LivesRecoveryTimestamp
		{
			get
			{
				try
				{
					return long.TryParse(LivesRecoveryTimestampRaw, out var result) ? result : 0;
				}
				catch
				{
					return 0;
				}
			}
		}

		/// <summary>Отвечает за максимальное количество жизней (тип: int).</summary>
		[JsonProperty("livesMaxCount")]
		public string LivesMaxCountRaw { get; set; }
		
		/// <summary>Отвечает за время перехода в фоновый режим (тип: long?).</summary>
		[JsonProperty("backgroundStateTimestamp")]
		public string BackgroundStateTimestampRaw { get; set; }

		/// <summary>Отвечает за механику игры (тип: string).</summary>
		[JsonProperty("gameMechanics")]
		public string GameMechanicsRaw { get; set; }

		/// <summary>Отвечает за максимальное количество ошибок (тип: int).</summary>
		[JsonProperty("mistakesMaxCount")]
		public string MistakesMaxCountRaw { get; set; }

		/// <summary>Отвечает за флаг игры одной рукой (тип: bool).</summary>
		[JsonProperty("oneHandGameplay")]
		public string OneHandGameplayRaw { get; set; }


		public bool OneHandGameplay
		{
			get
			{
				try
				{
					return !bool.TryParse(OneHandGameplayRaw, out var result) || result;
				}
				catch
				{
					return true;
				}
			}
		}

		/// <summary>Отвечает за флаг подсветки ячеек (тип: bool).</summary>
		[JsonProperty("highlightCells")]
		public string HighlightCellsRaw { get; set; }

		[JsonIgnore]
		public bool HighlightCells
		{
			get
			{
				try
				{
					return bool.TryParse(HighlightCellsRaw, out var result) && result;
				}
				catch
				{
					return false;
				}
			}
		}

		/// <summary>Отвечает за пользовательскую подсветку ячеек (тип: bool).</summary>
		[JsonProperty("userHighlightCells")]
		public string UserHighlightCellsRaw { get; set; }
		
		/// <summary>Отвечает за расположение попапа жизней (тип: string).</summary>
		[JsonProperty("livesPopupPlacement")]
		public string LivesPopupPlacementRaw { get; set; }

		/// <summary>Отвечает за количество завершённых уровней (тип: int).</summary>
		[JsonProperty("completedLevelsCount")]
		public string CompletedLevelsCountRaw { get; set; }
	}
}
