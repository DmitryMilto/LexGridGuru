using System;
using System.Collections.Generic;

namespace Client.Scripts.React.Data.Themes
{
	[Serializable]
	public class ThemesLevel
	{
		public long key { get; set; }
		public int prior { get; set; }
		public string phrase { get; set; }
		public string solution { get; set; }
		public List<ThemesWord> words { get; set; }
		public string wordstype { get; set; }
		public long? lastupdate { get; set; }
		public bool? hasFact_img { get; set; }
		public bool? hasFact_tab_img { get; set; }
		public bool? publish { get; set; }
		// public List<ThemesWord> internetwords { get; set; }
	}
}
