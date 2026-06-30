using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Severex.Analytics.Services;
using Severex.Core.Purchasing.API;

namespace Client.Scripts.Analytics.Services
{
	public class LifeSpendAnalyticsService
	{
		private readonly GameEconomyAnalytics _gameEconomyAnalytics;

		public LifeSpendAnalyticsService(GameEconomyAnalytics gameEconomyAnalytics)
		{
			_gameEconomyAnalytics = gameEconomyAnalytics;
		}

		public void SendLevelSpend(StartArgs startArgs)
		{
			var additionalParams = new Dictionary<string, object>
			{
				{ "level", startArgs.LevelIndex },
				{ "themeName", startArgs.ThemeName },
				{ "theme_id", startArgs.ThemeId },
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "level_id", startArgs.LevelId },
			};

			var sink = new BuyProductSink(GameConstants.Analytics.Params.Live,
				GameConstants.Analytics.Params.Live,
				1,
				GameConstants.Analytics.Params.UnitKey);

			_gameEconomyAnalytics.SendSSValueSpend("level", sink, additionalParams: additionalParams);
		}
	}
}
