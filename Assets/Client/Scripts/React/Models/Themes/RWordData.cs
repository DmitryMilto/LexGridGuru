using System;
using System.Collections.Generic;
using Client.Scripts.React.Serialization;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.Themes
{
	[Serializable]
	public class RWordData
	{
		[JsonProperty("word")]
		public string Word { get; set; }
		
		[JsonProperty("question")]
		public string Question { get; set; }
		
		// [JsonProperty("mask")]
		// public string Mask { get; set; }
		
		[JsonProperty("openSymbols")]
		[JsonConverter(typeof(FlexibleListConverter<string>))]
		public List<string> OpenSymbols { get; set; }
	}
}
