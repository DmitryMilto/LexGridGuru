using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Severex.Analytics;
using AC = Client.Scripts.Analytics.AnalyticsConstants;

namespace Client.Scripts.Analytics.Services
{
	[UsedImplicitly]
	public class GameOnboardingAnalytics : ADefaultAnalyticsService
	{
		protected override IReadOnlyDictionary<string, Func<object>> DefaultParams =>
			AnalyticsManager.OnboardingDefaultParams;

		public void SendOnboardingGameStart(int levelsCompletedCount)
		{
			if (levelsCompletedCount != 1) return;

			SendOnce(AC.ONBOARDING_FIRST_GAME_START, analyticsEnum: AnalyticPlatforms.Firebase);
		}
	}
}
