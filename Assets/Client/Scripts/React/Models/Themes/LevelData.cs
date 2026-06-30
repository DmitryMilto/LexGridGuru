using System;
using System.Collections.Generic;
using Client.Scripts.Data;

namespace Client.Scripts.React.Models.Themes
{
	[Serializable]
	public class LevelData
	{
		public long key { get; set; }
		public int prior { get; set; }
		public string phrase { get; set; }
		public string solution { get; set; }
		public List<string> solutionOpenSymbols { get; set; }
		public List<RWordData> words { get; set; }
		public string wordstype { get; set; }
		public long? lastupdate { get; set; }
		public bool? hasFact_img { get; set; }
		public bool? hasFact_tab_img { get; set; }
		public bool? publish { get; set; }
		// public List<RWordData> internetwords { get; set; }
	}
}
