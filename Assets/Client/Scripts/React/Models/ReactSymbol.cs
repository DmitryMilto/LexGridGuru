using System;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models
{
	[Serializable]
	public class ReactSymbol
	{
		[JsonProperty("id")]
		public string id { get; set; }
		
		[JsonIgnore]
		public int Id => int.TryParse(id, out var result) ? result : 0;

		[JsonProperty("value")]
		public string Value { get; set; }

		[JsonProperty("correct")]
		public string Correct { get; set; }

		[JsonProperty("index")]
		public int Index { get; set; }

		[JsonProperty("isActiveSymbol")]
		public bool IsActiveSymbol { get; set; }

		[JsonProperty("isActiveSymbolIndex")]
		public bool IsActiveSymbolIndex { get; set; }

		[JsonProperty("isCorrectState")]
		public bool IsCorrectState { get; set; }

		[JsonProperty("isHintApplied")]
		public bool IsHintApplied { get; set; }

		[JsonProperty("symbolType")]
		public string SymbolType { get; set; }

		[JsonProperty("lockedStatus")]
		public string LockedStatus { get; set; }

		[JsonProperty("isFirstInWord")]
		public bool IsFirstInWord { get; set; }

		[JsonProperty("isLastInWord")]
		public bool IsLastInWord { get; set; }

		[JsonProperty("isWrongSymbol")]
		public bool IsWrongSymbol { get; set; }

		[JsonProperty("hideIndex")]
		public bool HideIndex { get; set; }
	}
}
