using System.Collections.Generic;
using JetBrains.Annotations;
using Severex.Analytics.Services;
using Severex.Core.GameLifecycle.Gameplay.Data;

namespace Client.GameLifecycle.Data
{
	[UsedImplicitly]
	public class TutorialGameplayContext : IGameplayContext
	{
		public ThemeLevelProgressData Progress;
		public StartArgs StartArgs;

		public LevelProgressionAnalytics.LevelProgressionEventParams LevelProgressionEventParams =>
			new(
				new Dictionary<string, object>()
				{
					{ "levelId", StartArgs.LevelId },
					{ "level", StartArgs.LevelIndex },
					{ "themeName", StartArgs.ThemeName },
					{ "theme_id", StartArgs.ThemeId },
				});

		public ILevelProgressData LevelProgressData => Progress;

		public void Reset()
		{
			StartArgs = default;
			Progress = null;
		}
	}
}
