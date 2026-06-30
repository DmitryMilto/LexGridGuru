using Client.Scripts.Data;
using Severex.Core.Screen;

namespace Client.Scripts.Tools
{
	public static class ThemesIconNamesHelper
	{
		public static string GetBigIconName(long key)
		{
			var partOfName = Screen.IsTablet()
								 ? nameof(IconType.tablet_illustration)
								 : nameof(IconType.mobile_illustration);

			return $"{key}_{partOfName}";
		}

		public static string GetSmallIconName(long key)
		{
			var partOfName = Screen.IsTablet()
								 ? nameof(IconType.icon_tablet_illustration)
								 : nameof(IconType.icon_mobile_illustration);

			return $"{key}_{partOfName}";
		}

		public static string GetIconName(long key, IconType iconType)
		{
			return $"{key}_{iconType.ToString()}";
		}
	}
}
