using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.RemoteConfig;
using JetBrains.Annotations;
using Severex.Analytics.Services;
using Severex.Core.Currencies;
using Severex.Core.Purchasing.API;
using Severex.RemoteConfig;

namespace Client.Scripts.DataManger
{
	[UsedImplicitly]
	public class DefaultHintCurrencyManager : ACurrencyManager
	{
		private readonly GameEconomyAnalytics _gameEconomyAnalytics;

		public override int CurrencyId => 0;
		public override int DefaultValue => RemoteConfigManager.GetInt(RemoteKey.freeHints);
		protected override string PlayerPrefsKey => "hhh";

		private const string RESOURCE_TYPE = "hint";

		public DefaultHintCurrencyManager(GameEconomyAnalytics gameEconomyAnalytics)
		{
			_gameEconomyAnalytics = gameEconomyAnalytics;
		}

		public void Set(int count, string placement, string productId, bool changeVisible = true)
		{
			Set(count, changeVisible);

			var source = new BuyProductSource(productId, RESOURCE_TYPE, count, GameConstants.Analytics.Params.UnitKey);
			_gameEconomyAnalytics.SendSSValueGet(placement, source);
		}

		public void Add(int count, string placement, string productId, bool changeVisible = true)
		{
			Add(count, changeVisible);

			var source = new BuyProductSource(productId, RESOURCE_TYPE, count, GameConstants.Analytics.Params.UnitKey);
			if (string.IsNullOrWhiteSpace(placement)) placement = "start";
			_gameEconomyAnalytics.SendSSValueGet(placement, source);
		}

		public bool Use(string placement, string answer, StartArgs startArgsForAnalytics, int count = 1,
						bool changeVisible = true)
		{
			var additionalParams = new Dictionary<string, object>
			{
				{ "answer", answer },
				{ "level", startArgsForAnalytics.LevelIndex },
				{ "themeName", startArgsForAnalytics.ThemeName },
				{ "theme_id", startArgsForAnalytics.ThemeId },
				{ "level_total_mode", startArgsForAnalytics.LevelTotalMode },
				{ "level_id", startArgsForAnalytics.LevelId },
			};

			var sink = new BuyProductSink(RESOURCE_TYPE, RESOURCE_TYPE, count, GameConstants.Analytics.Params.UnitKey);
			_gameEconomyAnalytics.SendSSValueSpend(placement, sink, additionalParams: additionalParams);

			return Use(count, changeVisible);
		}
	}
}
