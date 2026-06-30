using System;
using System.Collections.Generic;
using Client.Scripts.React.Serialization;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Themes
{
	[Serializable]
	public class ThemesWord
	{
		public string Word { get; set; }
		public string Question { get; set; }
		[JsonConverter(typeof(FlexibleListConverter<string>))]
		public List<string> OpenSymbols { get; set; }
	}
}
