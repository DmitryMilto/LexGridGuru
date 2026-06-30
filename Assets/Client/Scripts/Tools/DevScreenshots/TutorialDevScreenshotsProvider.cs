#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Localizations;
using Client.Protobuf;
using Client.Routing;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Windows;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Windows;
using UnityEngine;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public class TutorialDevScreenshotsProvider : IDevScreenshotsProvider
	{
		private const float DELAY_BETWEEN_TUTORIAL_SCREENSHOTS = 1f;

		public string SectionName => "Base Tutorial";
		public int Priority => 110;
		public Func<IDevScreenshotsExecutor, UniTask> CustomTakeScreenshotsAction => null;
		public IReadOnlyList<ScreenshotSettings> ScreenshotSettings { get; }

		public TutorialDevScreenshotsProvider(GameplayRouting gameplayRouting,
											  TutorialGameplay tutorialGameplay,
											  TutorialDataService tutorialDataService,
											  CurrentLevelProgressDataService currentLevelProgressDataService,
											  WindowsManager windowsManager,
											  FactImageService factImageService)
		{
			ThemeLevel currentLevel = null;
			Texture2D factImageTexture = null;

			async UniTask<bool> ResetAndReInitTutorialDataAsync(string screenName)
			{
				tutorialDataService.SetCompletedTutorial(false);
				currentLevelProgressDataService.ResetCurrentLevelProgressData();
				await currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync();

				return await DevScreenshotsGuard.RunOrLogErrorAsync(
					() => tutorialDataService.ReInit(AppLocalization.CurrentLanguage),
					screenName,
					"tutorial data reinit");
			}

			async UniTask<bool> PrepareTutorialWinWindowDataAsync()
			{
				currentLevel = tutorialDataService.GetCurrentTutorialLevel();
				if (currentLevel == null)
				{
					Severex.Core.Tools.DDebug.LogError("[DevScreenshots] WinWindow_Tutorial: tutorial level is null");
					return false;
				}

				factImageTexture = null;
				var tutorialFactLoading = true;

				void HandleFactImageLoaded(Texture2D tex)
				{
					factImageTexture = tex;
					tutorialFactLoading = false;
					factImageService.OnFactImageLoaded -= HandleFactImageLoaded;
				}

				factImageService.OnFactImageLoaded += HandleFactImageLoaded;
				factImageService.GetTutorialFactImageAsync().Forget();
				var isCompleted = await DevScreenshotsGuard.WaitWhileOrLogErrorAsync(
					() => tutorialFactLoading,
					"WinWindow_Tutorial",
					"tutorial fact image load");
				factImageService.OnFactImageLoaded -= HandleFactImageLoaded;

				return isCompleted;
			}

			async UniTask TutorialScreenshots(IDevScreenshotsExecutor executor)
			{
				const string tutorialScreenNameTemplate = "TutorialWindow_Step_{0}";

				if (!await ResetAndReInitTutorialDataAsync("TutorialWindow"))
					return;

				gameplayRouting.StartTutorialGame(true);
				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						tutorialGameplay.WaitForStepsReady_CheatAsync,
						"TutorialWindow",
						"wait for steps ready"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);

				await executor.TakeAndSaveScreenshot(string.Format(tutorialScreenNameTemplate, 1));

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						() => tutorialGameplay.CompletedAutoStepAndWait_CheatAsync(1),
						"TutorialWindow",
						"complete step 1"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
				await executor.TakeAndSaveScreenshot(string.Format(tutorialScreenNameTemplate, 2));

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						() => tutorialGameplay.CompletedAutoStepAndWait_CheatAsync(2),
						"TutorialWindow",
						"complete step 2"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
				await executor.TakeAndSaveScreenshot(string.Format(tutorialScreenNameTemplate, 3));

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						() => tutorialGameplay.CompletedAutoStepAndWait_CheatAsync(3),
						"TutorialWindow",
						"complete step 3"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
				await executor.TakeAndSaveScreenshot(string.Format(tutorialScreenNameTemplate, 4));

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						() => tutorialGameplay.CompletedAutoStepAndWait_CheatAsync(4),
						"TutorialWindow",
						"complete step 4"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
				await executor.TakeAndSaveScreenshot(string.Format(tutorialScreenNameTemplate, 5));

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						() => tutorialGameplay.CompletedAutoStepAndWait_CheatAsync(5),
						"TutorialWindow",
						"complete step 5"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
			}

			async UniTask TutorialWinWindowScreenshotAsync(IDevScreenshotsExecutor executor)
			{
				if (!await ResetAndReInitTutorialDataAsync("WinWindow_Tutorial"))
					return;

				gameplayRouting.StartTutorialGame(true);
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(
						() => windowsManager.IsOpened<TutorialWindow>(),
						"WinWindow_Tutorial",
						"open tutorial level"))
					return;

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						tutorialGameplay.WaitForStepsReady_CheatAsync,
						"WinWindow_Tutorial",
						"wait for tutorial steps ready"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);

				if (!await PrepareTutorialWinWindowDataAsync())
					return;

				windowsManager.Open<WinWindow>().Initialize(new WinArgs
				{
					Level = currentLevel,
					FactImageTexture = factImageTexture,
					IsTutorial = true,
				});

				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(
						() => windowsManager.IsOpened<WinWindow>(),
						"WinWindow_Tutorial",
						"open"))
					return;

				var winWindow = windowsManager.GetWindow<WinWindow>();
				if (winWindow == null)
				{
					Severex.Core.Tools.DDebug.LogError("[DevScreenshots] WinWindow_Tutorial: WinWindow instance is null");
					return;
				}

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						winWindow.WaitForReady_CheatAsync,
						"WinWindow_Tutorial",
						"wait for ready"))
					return;

				await UniTask.WaitForSeconds(1f);

				if (!await DevScreenshotsGuard.RunOrLogErrorAsync(
						winWindow.WaitForTutorialButtonState_CheatAsync,
						"WinWindow_Tutorial",
						"wait tutorial state"))
					return;

				await executor.TakeAndSaveScreenshot("WinWindow_Tutorial");
			}

			ScreenshotSettings = new List<ScreenshotSettings>
			{
				new()
				{
					DisplayName = "BaseTutorial",
					WindowName = "TutorialWindow",
					CustomScreenshotAction = TutorialScreenshots,
				},
				new()
				{
					DisplayName = "Tutorial WinWindow",
					WindowName = "WinWindow_Tutorial",
					CustomScreenshotAction = TutorialWinWindowScreenshotAsync,
				},
			};
		}
	}
}
#endif
