#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Routing;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Routing;
using Client.Scripts.Windows;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Windows;
using UnityEngine;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public class CoreDevScreenshotsProvider : IDevScreenshotsProvider
	{
		public string SectionName => "Core";
		public int Priority => 0;
		public Func<IDevScreenshotsExecutor, UniTask> CustomTakeScreenshotsAction => null;
		public IReadOnlyList<ScreenshotSettings> ScreenshotSettings { get; }

		public CoreDevScreenshotsProvider(MenuRouting menuRouting,
										  GameplayRouting gameplayRouting,
										  AppRouting appRouting,
										  WindowsManager windowsManager,
										  ThemesDataService themesDataService,
										  FactImageService factImageService)
		{
			ThemeLevel currentLevel = null;
			Texture2D factImageTexture = null;

			async UniTask<bool> PrepareFactWindowAsync()
			{
				currentLevel = themesDataService.GetCurrentThemeLevel();
				var themeLoading = true;

				void HandleFactImageLoaded(Texture2D tex)
				{
					factImageTexture = tex;
					themeLoading = false;
					factImageService.OnFactImageLoaded -= HandleFactImageLoaded;
				}

				factImageService.OnFactImageLoaded += HandleFactImageLoaded;
				factImageService.GetFactImageAsync(currentLevel.Key).Forget();
				var isCompleted = await DevScreenshotsGuard.WaitWhileOrLogErrorAsync(
					() => themeLoading,
					"WinWindow",
					"fact image load");
				factImageService.OnFactImageLoaded -= HandleFactImageLoaded;

				return isCompleted;
			}

			async UniTask CaptureGameWindowAsync(IDevScreenshotsExecutor executor, string fileName,
				Action<GameWindow> applyState)
			{
				gameplayRouting.StartGame(true);
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(
						() => windowsManager.IsOpened<GameWindow>(),
						fileName,
						"open"))
					return;

				await UniTask.WaitForSeconds(1f);

				var gameWindow = windowsManager.GetWindow<GameWindow>();
				if (gameWindow == null)
				{
					Severex.Core.Tools.DDebug.LogError($"[DevScreenshots] {fileName}: GameWindow instance is null");
					return;
				}

				applyState?.Invoke(gameWindow);
				await UniTask.NextFrame();
				await UniTask.WaitForSeconds(1f);
				await executor.TakeAndSaveScreenshot(fileName);
			}

			async UniTask CaptureWinWindowAsync(IDevScreenshotsExecutor executor, string fileName, bool isTutorial,
				bool isScrolledDown)
			{
				if (!await PrepareFactWindowAsync())
					return;

				windowsManager.Open<WinWindow>().Initialize(new WinArgs
				{
					Level = currentLevel,
					FactImageTexture = factImageTexture,
					IsTutorial = isTutorial,
				});

				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(
						() => windowsManager.IsOpened<WinWindow>(),
						fileName,
						"open"))
					return;

				var winWindow = windowsManager.GetWindow<WinWindow>();
				if (winWindow == null)
				{
					Severex.Core.Tools.DDebug.LogError($"[DevScreenshots] {fileName}: WinWindow instance is null");
					return;
				}

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						winWindow.WaitForReady_CheatAsync,
						fileName,
						"wait for ready"))
					return;

				await UniTask.WaitForSeconds(1f);

				if (isScrolledDown &&
					!await DevScreenshotsGuard.RunOrLogErrorAsync(
						winWindow.ScrollDown_CheatAsync,
						fileName,
						"scroll down"))
					return;

				if (isScrolledDown)
					await UniTask.WaitForSeconds(0.5f);

				if (isTutorial &&
					!await DevScreenshotsGuard.RunOrLogErrorAsync(
						winWindow.WaitForTutorialButtonState_CheatAsync,
						fileName,
						"wait tutorial state"))
					return;

				await executor.TakeAndSaveScreenshot(fileName);
			}

			ScreenshotSettings = new List<ScreenshotSettings>
			{
				new()
				{
					DisplayName = "MenuWindow",
					WindowName = "MenuWindow",
					OpenWindowAction = menuRouting.OpenMenuWindow,
					WaitForReadyCondition = () => windowsManager.IsOpened<MenuWindow>(),
				},
				new()
				{
					DisplayName = "GameWindow All States",
					WindowName = "GameWindow_AllStates",
					CustomScreenshotAction = executor => CaptureGameWindowAsync(
						executor,
						"GameWindow_AllStates",
						window => window.ApplyScreenshotState_Cheat(
							showNoAdsButton: true,
							showOneHandPanel: true,
							visibleLivesCount: 5,
							mistakesCount: 0)),
				},
				new()
				{
					DisplayName = "GameWindow No Ads One Hand",
					WindowName = "GameWindow_NoAds_OneHand",
					CustomScreenshotAction = executor => CaptureGameWindowAsync(
						executor,
						"GameWindow_NoAds_OneHand",
						window => window.ApplyScreenshotState_Cheat(
							showNoAdsButton: false,
							showOneHandPanel: true,
							visibleLivesCount: 5,
							mistakesCount: 0)),
				},
				new()
				{
					DisplayName = "GameWindow 1 Mistake 4 Lives",
					WindowName = "GameWindow_1Mistake_4Lives",
					CustomScreenshotAction = executor => CaptureGameWindowAsync(
						executor,
						"GameWindow_1Mistake_4Lives",
						window => window.ApplyScreenshotState_Cheat(
							showNoAdsButton: true,
							showOneHandPanel: false,
							visibleLivesCount: 4,
							mistakesCount: 1)),
				},
				new()
				{
					DisplayName = "WinWindow Initial",
					WindowName = "WinWindow_Initial",
					CustomScreenshotAction = executor => CaptureWinWindowAsync(
						executor,
						"WinWindow_Initial",
						isTutorial: false,
						isScrolledDown: false),
				},
				new()
				{
					DisplayName = "WinWindow Scrolled",
					WindowName = "WinWindow_Scrolled",
					CustomScreenshotAction = executor => CaptureWinWindowAsync(
						executor,
						"WinWindow_Scrolled",
						isTutorial: false,
						isScrolledDown: true),
				},
				new()
				{
					DisplayName = "DailyCompetitionWindow",
					WindowName = "DailyCompetitionWindow",
					OpenWindowAction = () => appRouting.OpenDailyCompetition(default),
					WaitForReadyCondition = () => windowsManager.IsOpened<DailyCompetitionWindow>(),
				},
			};
		}
	}
}
#endif
