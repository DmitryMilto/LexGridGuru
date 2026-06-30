#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Client.Localizations;
using Client.Routing;
#if RT_DEV
using Client.Scripts.Windows;
using Client.Windows;
#endif
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Cheats;
using Severex.Core.DataManager;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public abstract class DevScreenshots : IGlobalCheatsBuilder, IDevScreenshotsExecutor
	{
		protected const string TAB_NAME = "Screenshots";
		protected const string SCREENS_PATH = "Screenshots";

		protected const float DEFAULT_SCREEN_DELAY = 1f;

		protected readonly List<IDevScreenshotsProvider> _screenshotProviders;

		protected readonly CheatsWindowController _cheatsWindowController;
		protected readonly WindowsManager _windowsManager;
		protected readonly AppRouting _appRouting;

		public static bool IsScreenshotSessionActive { get; private set; }

		private static readonly FieldInfo CheatsWindowFieldInfo =
			typeof(CheatsWindowController).GetField("window", BindingFlags.Instance | BindingFlags.NonPublic);

		private GameObject _cheatsCanvasRoot;
		private int _screenshotSessionDepth;
		protected GraphicRaycaster[] _raycasters;

		protected GraphicRaycaster[] Raycasters
		{
			get
			{
				if (_raycasters == null)
				{
					_raycasters = _windowsManager.GetComponentsInChildren<GraphicRaycaster>();
				}

				return _raycasters;
			}
		}

		protected string CurrentScreensDirectory
		{
			get
			{
				var lang = AppLocalization.CurrentLanguage.ToString();
				var directoryPath = Path.Combine(DM.PersistentPath, SCREENS_PATH, lang);
				FileExtensions.CreateDirectoryIfNull(directoryPath);

				return directoryPath;
			}
		}

		public DevScreenshots(CheatsWindowController cheatsWindowController,
							  WindowsManager windowsManager,
							  AppRouting appRouting,
							  IEnumerable<IDevScreenshotsProvider> screenshotProviders)
		{
			_cheatsWindowController = cheatsWindowController;
			_windowsManager = windowsManager;
			_appRouting = appRouting;
			_screenshotProviders = OrderProviders(screenshotProviders).ToList();
		}

		public void Build()
		{
			InitScreenshotsCheats();
		}

		protected abstract UniTask TakeScreenshotsForAllLanguages(IReadOnlyList<IDevScreenshotsProvider> providers);

		protected virtual void InitScreenshotsCheats()
		{
			var s = _cheatsWindowController.GetSection("DevScreenshots", TAB_NAME);

			s.AddButton("Take Screenshot for current language", () => TakeScreenshotForCurrentLanguage().Forget());
			s.AddButton("Take Screenshot for ALL languages", () => TakeScreenshotsForAllLanguages(_screenshotProviders).Forget());
			s.AddEmptyLine();

			foreach (var provider in _screenshotProviders)
			{
				InitProviderCheats(provider);
			}
		}

		protected virtual void InitProviderCheats(IDevScreenshotsProvider provider)
		{
			var s = _cheatsWindowController.GetSection(provider.SectionName, TAB_NAME);

			s.AddButton($"Take current for {provider.SectionName}",
				() => TakeProviderScreenshotsForCurrentLanguage(provider).Forget());
			s.AddButton($"Take ALL for {provider.SectionName}",
				() => TakeScreenshotsForAllLanguages(new[] { provider }).Forget());
			s.AddEmptyLine();

			foreach (var settings in provider.ScreenshotSettings)
			{
				var buttonName = settings.DisplayName ?? settings.WindowName;
				s.AddButton($"Take Screenshot for {buttonName}", () => TakeScreenshotForWindow(settings.WindowName).Forget());
			}
		}

		protected virtual async UniTask BeforeLanguageChange()
		{
			_windowsManager.CloseAllWindowsFast();
			_windowsManager.CloseAllPopUpsFast();
			_windowsManager.CloseAllWindowsByLayerFast(WindowLayersEnum.Splash);
			DisableRaycasters();
			_cheatsWindowController.Hide();
			await UniTask.DelayFrame(1);
		}

		protected virtual async UniTask AfterLanguageChange()
		{
			EnableRaycasters();
			_appRouting.OpenMainMenu();
			await UniTask.DelayFrame(1);
		}

		protected virtual async UniTask TakeScreenshotForCurrentLanguage()
		{
			await BeginScreenshotSessionAsync();

			try
			{
				await BeforeLanguageChange();
				await TakeScreenshotsForCurrentLanguageInternal(_screenshotProviders);
				await AfterLanguageChange();
			}
			finally
			{
				await EndScreenshotSessionAsync();
			}
		}

		protected virtual async UniTask TakeProviderScreenshotsForCurrentLanguage(IDevScreenshotsProvider provider)
		{
			await BeginScreenshotSessionAsync();

			try
			{
				await BeforeLanguageChange();
				await TakeScreenshotsForCurrentLanguageInternal(new[] { provider });
				await AfterLanguageChange();
			}
			finally
			{
				await EndScreenshotSessionAsync();
			}
		}

		protected virtual async UniTask TakeScreenshotsForCurrentLanguageInternal(
			IReadOnlyList<IDevScreenshotsProvider> providers)
		{
			foreach (var provider in OrderProviders(providers))
			{
				if (provider.CustomTakeScreenshotsAction != null)
				{
					try
					{
						await provider.CustomTakeScreenshotsAction.Invoke(this);
					}
					catch (Exception e)
					{
						DDebug.LogError($"[DevScreenshots] {provider.SectionName}: provider flow failed with exception {e}");
					}

					continue;
				}

				foreach (var settings in provider.ScreenshotSettings)
				{
					await TakeScreenshotForWindow(settings);
				}
			}
		}

		protected virtual async UniTaskVoid TakeScreenshotForWindow(string windowName)
		{
			await BeginScreenshotSessionAsync();

			try
			{
				await CleanupWindowsAsync();
				DisableRaycasters();
				_cheatsWindowController.Hide();

				var settings = _screenshotProviders
					.SelectMany(provider => provider.ScreenshotSettings)
					.FirstOrDefault(scr => scr.WindowName == windowName);

				if (settings != null)
				{
					await TakeScreenshotForWindow(settings);
				}
				else
				{
					DDebug.LogError($"[DevScreenshots] Screenshot settings not found for window {windowName}");
				}

				EnableRaycasters();
				_appRouting.OpenMainMenu();
			}
			finally
			{
				await EndScreenshotSessionAsync();
			}
		}

		protected virtual async UniTask TakeScreenshotForWindow(ScreenshotSettings settings)
		{
			var targetName = settings.DisplayName ?? settings.WindowName;
			var shouldRunAfterAction = settings.AfterScreenshotAction != null;

			try
			{
				if (settings.CustomScreenshotAction != null)
				{
					await settings.CustomScreenshotAction.Invoke(this);

					return;
				}

				if (settings.PrepareWindowAction != null)
				{
					if (!await DevScreenshotsGuard.RunOrLogErrorAsync(() => settings.PrepareWindowAction.Invoke(this),
							targetName, "prepare"))
						return;
				}

				await UniTask.DelayFrame(1);

				settings.OpenWindowAction?.Invoke();
				if (settings.WaitForReadyCondition != null &&
					!await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(settings.WaitForReadyCondition, targetName,
						settings.WaitActionName))
					return;

				var delay = settings.DelayBeforeScreenshot > 0 ? settings.DelayBeforeScreenshot : DEFAULT_SCREEN_DELAY;
				await UniTask.WaitForSeconds(delay);

				await TakeAndSaveScreenshot(settings.WindowName);
			}
			catch (Exception e)
			{
				DDebug.LogError($"[DevScreenshots] {targetName}: screenshot flow failed with exception {e}");
			}
			finally
			{
				if (shouldRunAfterAction)
				{
					try
					{
						await settings.AfterScreenshotAction.Invoke(this);
					}
					catch (Exception e)
					{
						DDebug.LogError($"[DevScreenshots] {targetName}: after screenshot action failed with exception {e}");
					}
				}

				await UniTask.DelayFrame(1);
				await CleanupWindowsAsync();
			}
		}

		public async UniTask TakeAndSaveScreenshot(string fileNamePrefix)
		{
			ApplyCheatVisualsVisibility(false);
			await UniTask.WaitForEndOfFrame();
			var tex = ScreenCapture.CaptureScreenshotAsTexture(ScreenCapture.StereoScreenCaptureMode.BothEyes);

			var fileName = $"{fileNamePrefix}_{tex.width}x{tex.height}.png";
			var fullPath = Path.Combine(CurrentScreensDirectory, fileName);

			await DM.Files.SaveBytesAsync(fullPath, tex.EncodeToPNG());
			Debug.Log($"[DevScreenshots] Screenshot taken size:{tex.width}x{tex.height}; path:{fullPath}");
			UnityEngine.Object.Destroy(tex);
		}

		protected virtual void DisableRaycasters()
		{
			foreach (var r in Raycasters)
			{
				if (r != null)
					r.enabled = false;
			}
		}

		protected virtual void EnableRaycasters()
		{
			foreach (var r in Raycasters)
			{
				if (r != null)
					r.enabled = true;
			}
		}

		private async UniTask CleanupWindowsAsync()
		{
			_windowsManager.CloseAllWindowsFast();
			_windowsManager.CloseAllPopUpsFast();
			_windowsManager.CloseAllWindowsByLayerFast(WindowLayersEnum.Splash);
			await UniTask.WaitForSeconds(1f);
		}

		protected async UniTask BeginScreenshotSessionAsync()
		{
			_screenshotSessionDepth++;
			if (_screenshotSessionDepth > 1)
				return;

			_cheatsWindowController.Hide();
			IsScreenshotSessionActive = true;
			ApplyCheatVisualsVisibility(false);
			await UniTask.DelayFrame(1);
		}

		protected async UniTask EndScreenshotSessionAsync()
		{
			_screenshotSessionDepth = Mathf.Max(0, _screenshotSessionDepth - 1);
			if (_screenshotSessionDepth > 0)
				return;

			IsScreenshotSessionActive = false;
			ApplyCheatVisualsVisibility(true);
			await UniTask.DelayFrame(1);
		}

		private void ApplyCheatVisualsVisibility(bool isVisible)
		{
			var cheatsCanvas = GetCheatsCanvasRoot();
			if (cheatsCanvas != null)
				cheatsCanvas.SetActive(isVisible);

#if RT_DEV
			var gameWindow = _windowsManager.GetCachedWindowByType<GameWindow>();
			gameWindow?.SetDebugCompleteButtonVisible_Cheat(isVisible);

			var tutorialWindow = _windowsManager.GetCachedWindowByType<TutorialWindow>();
			tutorialWindow?.SetCheatButtonCompletedTutorialVisible_Cheat(isVisible);
#endif
		}

		private GameObject GetCheatsCanvasRoot()
		{
			if (_cheatsCanvasRoot != null)
				return _cheatsCanvasRoot;

			var cheatsWindow = CheatsWindowFieldInfo?.GetValue(_cheatsWindowController) as CheatsWindow;
			_cheatsCanvasRoot = cheatsWindow != null ? cheatsWindow.transform.root.gameObject : null;

			return _cheatsCanvasRoot;
		}

		private static IReadOnlyList<IDevScreenshotsProvider> OrderProviders(IEnumerable<IDevScreenshotsProvider> providers)
		{
			return providers
				.OrderBy(provider => provider.Priority)
				.ThenBy(provider => provider.SectionName)
				.ToArray();
		}
	}

}
#endif
