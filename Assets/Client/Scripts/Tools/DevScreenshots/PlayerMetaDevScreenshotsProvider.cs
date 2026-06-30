#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using Client.Scripts.Data;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game.Statistics;
using Client.Scripts.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Windows;
using ClientMigration.Scripts;
using ClientMigration.Scripts.UI.Windows;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public class PlayerMetaDevScreenshotsProvider : IDevScreenshotsProvider
	{
		public string SectionName => "Player Meta";
		public int Priority => 120;
		public Func<IDevScreenshotsExecutor, UniTask> CustomTakeScreenshotsAction => null;
		public IReadOnlyList<ScreenshotSettings> ScreenshotSettings { get; }

		public PlayerMetaDevScreenshotsProvider(StatisticsDataService statisticsDataService,
												LeaderboardDataService leaderboardDataService,
												WindowsManager windowsManager)
		{
			async UniTask CaptureLeaderboardScreenshotAsync(IDevScreenshotsExecutor executor, string fileName,
				bool showAdsButton, bool showSubscriptionButton)
			{
				leaderboardDataService.OpenLeaderboardWindow(Place.MenuWindow, false);
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(
						() => windowsManager.IsOpened<LeaderboardWindow>(),
						fileName,
						"open"))
					return;

				await UniTask.WaitForSeconds(1f);

				var leaderboardWindow = windowsManager.GetWindow<LeaderboardWindow>();
				if (leaderboardWindow == null)
				{
					Severex.Core.Tools.DDebug.LogError($"[DevScreenshots] {fileName}: LeaderboardWindow instance is null");
					return;
				}

				leaderboardWindow.ApplyButtonsState_Cheat(showAdsButton, showSubscriptionButton);
				await UniTask.NextFrame();
				await UniTask.WaitForSeconds(1f);
				await executor.TakeAndSaveScreenshot(fileName);
			}

			async UniTask SelectLanguageScreenshotAsync(IDevScreenshotsExecutor executor)
			{
				var window = windowsManager.GetWindow<SelectLanguageWindow>();
				window.Initialize();
				windowsManager.Open(window);
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(
						() => windowsManager.IsOpened<SelectLanguageWindow>(),
						"SelectLanguageWindow",
						"open"))
					return;

				await UniTask.WaitForSeconds(1f);
				await executor.TakeAndSaveScreenshot("SelectLanguageWindow");
			}

			ScreenshotSettings = new List<ScreenshotSettings>
			{
				new()
				{
					DisplayName = "StatisticsWindow",
					WindowName = "StatisticsWindow",
					OpenWindowAction = statisticsDataService.OpenWindowStatistics,
					WaitForReadyCondition = () => windowsManager.IsOpened<StatisticsPopup>(),
				},
				new()
				{
					DisplayName = "Leaderboard All Buttons",
					WindowName = "LeaderboardWindow_AllButtons",
					CustomScreenshotAction = executor => CaptureLeaderboardScreenshotAsync(
						executor,
						"LeaderboardWindow_AllButtons",
						showAdsButton: true,
						showSubscriptionButton: true),
				},
				new()
				{
					DisplayName = "Leaderboard No Subscription",
					WindowName = "LeaderboardWindow_NoSubscription",
					CustomScreenshotAction = executor => CaptureLeaderboardScreenshotAsync(
						executor,
						"LeaderboardWindow_NoSubscription",
						showAdsButton: true,
						showSubscriptionButton: false),
				},
				new()
				{
					DisplayName = "SelectLanguageWindow",
					WindowName = "SelectLanguageWindow",
					CustomScreenshotAction = SelectLanguageScreenshotAsync,
				},
			};
		}
	}
}
#endif
