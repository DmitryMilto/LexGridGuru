using System.Collections.Generic;
using JetBrains.Annotations;
using Severex.Analytics;

namespace Severex.RateUs.Analytics
{
	[UsedImplicitly]
	public class RateUsAnalytics
	{
		// TODO: uncomment after remove static access
		/*private readonly AnalyticsManager _analyticsManager;
		
		public RateUsAnalytics(AnalyticsManager analyticsManager)
		{
			_analyticsManager = analyticsManager;
		}*/

		public void SendRateUsShow()
		{
			AnalyticsManager.LogEvent("rate_us_show");
		}

		public void SendRateUsAction(string action)
		{
			var param = new Dictionary<string, object>()
			{
				{ "action", action }
			};
			
			AnalyticsManager.LogEvent("rate_us_action", param);
		}
	}
}
