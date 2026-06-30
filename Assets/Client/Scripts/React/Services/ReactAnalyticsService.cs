using System.Collections.Generic;
using Client.Scripts.Analytics;
using Client.Scripts.Analytics.Services;
using JetBrains.Annotations;
using Severex.Analytics;

namespace Client.Scripts.React.Services
{
	[UsedImplicitly]
	public class ReactAnalyticsService : ADefaultAnalyticsService
	{
		private const string MIGRATION_START = "migration_start";
		private const string MIGRATION_END = "migration_end";
		
		public void StartMigrationProgress()
		{
			Send(MIGRATION_START, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void FinishMigrationProgress()
		{
			Send(MIGRATION_END, analyticsEnum: AnalyticPlatforms.Firebase);
		}
	}
}
