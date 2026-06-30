using System;

namespace Client.Scripts.React.Models.Themes
{
	[Serializable]
	public class ThemesMappingItem
	{
		public int expectedIndex { get; set; }
		public int loopedIndex { get; set; }
		public int themeIndex { get; set; }
	}
}
