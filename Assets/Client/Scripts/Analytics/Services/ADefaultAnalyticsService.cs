using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Tools.Extensions;

namespace Client.Scripts.Analytics.Services
{
	[UsedImplicitly]
	public abstract class ADefaultAnalyticsService
	{
		protected virtual IReadOnlyDictionary<string, Func<object>> DefaultParams => null;

		protected virtual void Send(string key, 
									IReadOnlyDictionary<string,object> parameters = null, 
									AnalyticPlatforms analyticsEnum = AnalyticPlatforms.Firebase | AnalyticPlatforms.Adjust,
									bool ignoreDefaults = false)
		{
			var @params = GetParams();
			@params.AddRange(parameters);

			AnalyticsManager.LogEvent(key, @params, analyticsEnum, ignoreDefaults);
		}

		protected virtual void SendOnce(string key, 
										IReadOnlyDictionary<string,object> parameters = null, 
										AnalyticPlatforms analyticsEnum = AnalyticPlatforms.Firebase | AnalyticPlatforms.Adjust,
										bool ignoreDefaults = false)
		{
			var @params = GetParams();
			@params.AddRange(parameters);

			AnalyticsManager.LogOnce(key, key, @params, analyticsEnum, ignoreDefaults);
		}

		protected virtual Dictionary<string, object> GetParams()
		{
			var res = new Dictionary<string, object>();

			if (DefaultParams == null) return res;

			foreach (var (key, func) in DefaultParams)
			{
				res[key] = func();
			}

			return res;
		}
	}
}
