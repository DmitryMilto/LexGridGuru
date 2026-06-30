using System;
using System.Collections.Generic;

namespace Client.Scripts.React.Data.Themes
{
	[Serializable]
	public class ThemesData
	{
		public long key { get; set; }
		public int prior { get; set; }
		public string name { get; set; }
		public string icon { get; set; }
		public List<ThemesLevel> levels { get; set; }
		public string medium_icon { get; set; }
		public string large_icon { get; set; }
		public long lastupdate { get; set; }
		public bool publish { get; set; }
		public string mobile_illustration { get; set; }
		public string tablet_illustration { get; set; }
		public string icon_mobile_illustration { get; set; }
		public string icon_tablet_illustration { get; set; }
		public string lang { get; set; }
		public string type { get; set; }
		public int themeIndex { get; set; }
	}
	
}
