#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using Client.Routing;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Gameplay;
using Client.Scripts.Tutorials;
using Client.Scripts.Windows.Tutorials;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Core.Windows;
using Severex.Tutorials;
using UnityEngine;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public class GameplayLevelTutorialsDevScreenshotsProvider : IDevScreenshotsProvider
	{
		private const float DELAY_BETWEEN_TUTORIAL_SCREENSHOTS = 1f;

		public string SectionName => "Mini Tutorials";
		public int Priority => 140;
		public Func<IDevScreenshotsExecutor, UniTask> CustomTakeScreenshotsAction { get; }
		public IReadOnlyList<ScreenshotSettings> ScreenshotSettings { get; }

		public GameplayLevelTutorialsDevScreenshotsProvider(GameplayRouting gameplayRouting,
															WindowsManager windowsManager,
															UserDataService userDataService,
															CurrentLevelProgressDataService currentLevelProgressDataService,
															TutorialDataService tutorialDataService,
															GreenKeyboardLettersTutorial greenKeyboardLettersTutorial,
															TellEnteringLetterIntroPhraseTutorial tellEnteringLetterIntroPhraseTutorial,
															UsedHintTutorial usedHintTutorial,
															ExplanationMistakesTutorial explanationMistakesTutorial)
		{
			async UniTask<bool> PrepareGameWindowAsync()
			{
				userDataService.TutorialCompleted = true;
				currentLevelProgressDataService.ResetCurrentLevelProgressData();
				await currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync();
				gameplayRouting.StartGame(true);
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => windowsManager.IsOpened<GameWindow>(), "GameWindow", "open"))
					return false;

				await UniTask.WaitForSeconds(1f);

				return true;
			}

			async UniTask CloseGameWindowAsync()
			{
				windowsManager.CloseAllWindowsFast();
				windowsManager.CloseAllPopUpsFast();
				await UniTask.WaitForSeconds(0.5f);
			}

			async UniTask CaptureStepWindowAsync(IDevScreenshotsExecutor executor, string fileNamePrefix, ATutorial tutorial)
			{
				if (!tutorial.IsReadyToRun())
				{
					Debug.LogWarning($"[DevScreenshots] Tutorial {fileNamePrefix} is not ready to run");
					return;
				}

				tutorial.RunAsync().Forget();
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => windowsManager.IsOpened<TutorialStepWindow>(),
						"TutorialStepWindow", $"open for {fileNamePrefix}"))
					return;

				await UniTask.WaitForSeconds(0.6f);
				await executor.TakeAndSaveScreenshot(fileNamePrefix);

				var window = windowsManager.GetWindow<TutorialStepWindow>();
				window?.ContinueButton?.onClick.Invoke();
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => !windowsManager.IsOpened<TutorialStepWindow>(),
						"TutorialStepWindow", $"close for {fileNamePrefix}"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
			}

			async UniTask CaptureMistakesWindowAsync(IDevScreenshotsExecutor executor, string fileNamePrefix,
				ATutorial tutorial)
			{
				if (!tutorial.IsReadyToRun())
				{
					Debug.LogWarning($"[DevScreenshots] Tutorial {fileNamePrefix} is not ready to run");
					return;
				}

				tutorial.RunAsync().Forget();
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => windowsManager.IsOpened<TutorialMistakesWindow>(),
						"TutorialMistakesWindow", $"open for {fileNamePrefix}"))
					return;

				await UniTask.WaitForSeconds(0.6f);
				await executor.TakeAndSaveScreenshot(fileNamePrefix);

				var window = windowsManager.GetWindow<TutorialMistakesWindow>();
				window?.ContinueButton?.onClick.Invoke();
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => !windowsManager.IsOpened<TutorialMistakesWindow>(),
						"TutorialMistakesWindow", $"close for {fileNamePrefix}"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
			}

			async UniTask PrepareTellEnteringLetterTutorialAsync()
			{
				tellEnteringLetterIntroPhraseTutorial.IsReadyToRun();

				var gameWindow = windowsManager.GetWindow<GameWindow>();
				if (gameWindow?.AllLetterViews == null) return;

				foreach (var group in gameWindow.AllLetterViews.Values)
				{
					if (group == null || group.Count == 0) continue;

					foreach (var letterView in group)
					{
						if (letterView == null || letterView.IsSpecialSymbol) continue;
						gameWindow.SetLetterViewComplete(letterView);
					}

					break;
				}

				await UniTask.NextFrame();
			}

			async UniTask CaptureGreenKeyboardTutorialAsync(IDevScreenshotsExecutor executor)
			{
				userDataService.GreenKeyboardLettersTutorialCompleted = false;
				greenKeyboardLettersTutorial.SetHasRightLetterOnLevel(true);
				greenKeyboardLettersTutorial.ResetCompletedWordCondition();
				await CaptureStepWindowAsync(executor, "GreenKeyboardLettersTutorial", greenKeyboardLettersTutorial);
			}

			async UniTask CaptureTellEnteringLetterTutorialAsync(IDevScreenshotsExecutor executor)
			{
				userDataService.TellEnteringLetterIntroPhraseTutorialCompleted = false;
				await PrepareTellEnteringLetterTutorialAsync();
				await CaptureStepWindowAsync(executor, "TellEnteringLetterIntroPhraseTutorial",
					tellEnteringLetterIntroPhraseTutorial);
			}

			async UniTask CaptureUsedHintTutorialAsync(IDevScreenshotsExecutor executor)
			{
				userDataService.UsedHintTutorialCompleted = false;
				await CaptureStepWindowAsync(executor, "UsedHintTutorial", usedHintTutorial);
			}

			async UniTask CaptureExplanationMistakesTutorialAsync(IDevScreenshotsExecutor executor)
			{
				userDataService.ExplanationMistakesTutorialCompleted = false;
				await CaptureMistakesWindowAsync(executor, "ExplanationMistakesTutorial", explanationMistakesTutorial);
			}

			async UniTask CaptureHowToPlayTutorialAsync(IDevScreenshotsExecutor executor)
			{
				tutorialDataService.OpenTutorialPopup("level");

				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => windowsManager.IsOpened<HowToPlayPopover>(),
						"HowToPlayPopover", "open"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);

				var popup = windowsManager.GetWindow<HowToPlayPopover>();
				if (popup == null)
				{
					DDebug.LogError("[DevScreenshots] HowToPlayPopover: window instance is null");
					return;
				}

				await executor.TakeAndSaveScreenshot("HowToPlayPopover_Slide_1");

				popup.NextSlide_Cheat();
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => popup.CurrentSlideIndex_Cheat == 2,
						"HowToPlayPopover", "switch to slide 2"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
				await executor.TakeAndSaveScreenshot("HowToPlayPopover_Slide_2");

				popup.NextSlide_Cheat();
				if (!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => popup.CurrentSlideIndex_Cheat == 3,
						"HowToPlayPopover", "switch to slide 3"))
					return;

				await UniTask.WaitForSeconds(DELAY_BETWEEN_TUTORIAL_SCREENSHOTS);
				await executor.TakeAndSaveScreenshot("HowToPlayPopover_Slide_3");
			}

			async UniTask CaptureAllTutorialsAsync(IDevScreenshotsExecutor executor)
			{
				if (!await PrepareGameWindowAsync())
					return;

				try
				{
					await CaptureGreenKeyboardTutorialAsync(executor);
					await CaptureTellEnteringLetterTutorialAsync(executor);
					await CaptureUsedHintTutorialAsync(executor);
					await CaptureExplanationMistakesTutorialAsync(executor);
					await CaptureHowToPlayTutorialAsync(executor);
				}
				finally
				{
					await CloseGameWindowAsync();
				}
			}

			async UniTask CaptureSingleTutorialAsync(IDevScreenshotsExecutor executor,
				Func<IDevScreenshotsExecutor, UniTask> tutorialCapture)
			{
				if (!await PrepareGameWindowAsync())
					return;

				try
				{
					await tutorialCapture(executor);
				}
				finally
				{
					await CloseGameWindowAsync();
				}
			}

			CustomTakeScreenshotsAction = CaptureAllTutorialsAsync;

			ScreenshotSettings = new List<ScreenshotSettings>
			{
				new()
				{
					DisplayName = "GreenKeyboardLettersTutorial",
					WindowName = "GreenKeyboardLettersTutorial",
					CustomScreenshotAction = executor => CaptureSingleTutorialAsync(executor, CaptureGreenKeyboardTutorialAsync),
				},
				new()
				{
					DisplayName = "TellEnteringLetterIntroPhraseTutorial",
					WindowName = "TellEnteringLetterIntroPhraseTutorial",
					CustomScreenshotAction = executor => CaptureSingleTutorialAsync(executor, CaptureTellEnteringLetterTutorialAsync),
				},
				new()
				{
					DisplayName = "UsedHintTutorial",
					WindowName = "UsedHintTutorial",
					CustomScreenshotAction = executor => CaptureSingleTutorialAsync(executor, CaptureUsedHintTutorialAsync),
				},
				new()
				{
					DisplayName = "ExplanationMistakesTutorial",
					WindowName = "ExplanationMistakesTutorial",
					CustomScreenshotAction = executor => CaptureSingleTutorialAsync(executor, CaptureExplanationMistakesTutorialAsync),
				},
				new()
				{
					DisplayName = "HowToPlayPopover",
					WindowName = "HowToPlayPopover",
					CustomScreenshotAction = executor => CaptureSingleTutorialAsync(executor, CaptureHowToPlayTutorialAsync),
				},
			};
		}
	}
}
#endif
