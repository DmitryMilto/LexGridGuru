using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;

namespace Client.Scripts.Analytics
{
	[UsedImplicitly]
	public static class AdditionalParamsProvider
	{
		private static ThemesDataService _themesDataService;

		private static IAdsAnalyticsParamsGetter _currentService;
		public static IAdsAnalyticsParamsGetter AdsAnalyticsParamsGetter => _currentService;

		public static void SetServices(ThemesDataService themesDataService)
		{
			_themesDataService = themesDataService;
		}

		public static void SetData(ModeType modeType)
		{
			_currentService = MapModeTypeToService(modeType);
		}

		private static IAdsAnalyticsParamsGetter MapModeTypeToService(ModeType modeType)
		{
			return modeType switch
			{
				ModeType.Main => _themesDataService,
				_ => null
			};
		}
	}

	public enum ModeType
	{
		Main,
	}
}
