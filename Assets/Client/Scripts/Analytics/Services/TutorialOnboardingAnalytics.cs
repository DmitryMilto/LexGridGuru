using System;
using System.Collections.Generic;
using Client.Localizations;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Localizations;
using AC = Client.Scripts.Analytics.AnalyticsConstants;

namespace Client.Scripts.Analytics.Services
{
	[UsedImplicitly]
	public class TutorialOnboardingAnalytics : ADefaultAnalyticsService
	{
		protected override IReadOnlyDictionary<string, Func<object>> DefaultParams =>
			AnalyticsManager.OnboardingDefaultParams;

		public void SendOnboardingTutorialStart()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_START, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialStepFinished(int step)
		{
			var analyticsKey = string.Format(AC.ONBOARDING_TUTORIAL_STEP_END_FORMAT, step);

			SendOnce(analyticsKey, parameters: null, AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialEnd()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_END, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialStep6End()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_STEP6_END, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialStep7Show()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_STEP7_SHOW, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialStep7End()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_STEP7_END, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialStep8End()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_STEP8_END, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendOnboardingTutorialStep9End()
		{
			SendOnce(AC.ONBOARDING_TUTORIAL_STEP9_END, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendKeyboardShowOnTutorial(SystemLanguageSeverex language)
		{
			var lang = AppLocalization.GetLanguageString(language);

			var parameters = new Dictionary<string, object>
			{
				{ "language", lang },
			};

			SendOnce(AC.ONBOARDING_TUTORIAL_KEYBOARD_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendKeyboardActionOnTutorial(KeyboardType type, SystemLanguageSeverex language)
		{
			var lang = AppLocalization.GetLanguageString(language);

			var parameters = new Dictionary<string, object>
			{
				{ "type", WindowsAnalyticsService.MapKeyboardTypeToString(type) },
				{ "language", lang },
			};

			SendOnce(AC.ONBOARDING_TUTORIAL_KEYBOARD_ACTION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}
	}
}
