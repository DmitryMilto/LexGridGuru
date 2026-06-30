using System;

namespace Client.Scripts.React.Extensions
{
	public static class EnumExtensions
	{
		public static FontSize ToUnityFontSize(this string fontSize)
		{
			return fontSize switch
			{
				"medium" => FontSize.Middle,
				"large" => FontSize.Large,
				_ => FontSize.Default
			};
		}
		
		public static KeyboardType ToUnityKeyboardType(this string keyboardType)
		{
			return keyboardType switch
			{
				"1" => KeyboardType.Azerty,
				"2" => KeyboardType.Qwerty,
				"3" => KeyboardType.Qwertz,
				_ => KeyboardType.Qwerty
			};
		}
	}
}
