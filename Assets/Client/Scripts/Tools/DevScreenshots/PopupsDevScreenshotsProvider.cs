#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using Client.Localizations;
using Client.Routing;
using Client.Scripts.Data;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Game.Loadings;
using Client.Scripts.Routing;
using Client.Scripts.Services;
using Client.Scripts.Windows.Popovers;
using Client.Windows;
using ClientMigration.Scripts;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Core.Localizations;
using Severex.Core.Windows;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public class PopupsDevScreenshotsProvider : IDevScreenshotsProvider
	{
		private const float POPUP_DELAY = 1f;

		public string SectionName => "Popups";
		public int Priority => 130;
		public Func<IDevScreenshotsExecutor, UniTask> CustomTakeScreenshotsAction => null;
		public IReadOnlyList<ScreenshotSettings> ScreenshotSettings { get; }

		public PopupsDevScreenshotsProvider(SettingsService settingsService,
											ShopService shopService,
											SpecialOfferService specialOfferService,
											AppRouting appRouting,
											MenuRouting menuRouting,
											GameplayRouting gameplayRouting,
											WindowsManager windowsManager,
											UserDataService userDataService,
											ProgressDataService progressDataService,
											CurrentLevelProgressDataService currentLevelProgressDataService,
											KeyboardTypeChangeService keyboardTypeChangeService,
											NotEnoughLivesWindowOpenService notEnoughLivesWindowOpenService)
		{
			async UniTask<bool> WaitForWindowAsync<T>(string windowName) where T : BaseWindow =>
				await DevScreenshotsGuard.WaitUntilOrLogErrorAsync(() => windowsManager.IsOpened<T>(), windowName, "open");

			async UniTask ReturnToMainMenuAsync()
			{
				windowsManager.CloseAllPopUpsFast();
				windowsManager.CloseAllWindowsFast();
				windowsManager.CloseAllWindowsByLayerFast(WindowLayersEnum.Splash);
				await UniTask.WaitForSeconds(POPUP_DELAY);
				appRouting.OpenMainMenu();
				await WaitForWindowAsync<MenuWindow>("MenuWindow");
				await UniTask.WaitForSeconds(POPUP_DELAY);
			}

			async UniTask CaptureMenuPopupAsync(IDevScreenshotsExecutor executor, string fileName,
				Func<UniTask<bool>> openPopupAsync)
			{
				menuRouting.OpenMenuWindow();
				if (!await WaitForWindowAsync<MenuWindow>("MenuWindow"))
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);
				if (!await openPopupAsync.Invoke())
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);
				await executor.TakeAndSaveScreenshot(fileName);
			}

			async UniTask CaptureGamePopupAsync(IDevScreenshotsExecutor executor, string fileName,
				Func<UniTask<bool>> openPopupAsync)
			{
				try
				{
					gameplayRouting.StartGame(true);
					if (!await WaitForWindowAsync<GameWindow>("GameWindow"))
						return;

					await UniTask.WaitForSeconds(POPUP_DELAY);
					if (!await openPopupAsync.Invoke())
						return;

					await UniTask.WaitForSeconds(POPUP_DELAY);
					await executor.TakeAndSaveScreenshot(fileName);
				}
				finally
				{
					await ReturnToMainMenuAsync();
				}
			}

			async UniTask CaptureSettingsPopupAsync(IDevScreenshotsExecutor executor, string fileName,
				Func<SettingsWindow, UniTask<bool>> openPopupAsync)
			{
				menuRouting.OpenMenuWindow();
				if (!await WaitForWindowAsync<MenuWindow>("MenuWindow"))
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);

				settingsService.OpenSettingsWindow(Place.MenuWindow);
				if (!await WaitForWindowAsync<SettingsWindow>("SettingsWindow"))
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);

				var settingsWindow = windowsManager.GetWindow<SettingsWindow>();
				if (settingsWindow == null)
				{
					DDebug.LogError("[DevScreenshots] SettingsWindow: window instance is null");
					return;
				}

				if (!await openPopupAsync(settingsWindow))
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);
				await executor.TakeAndSaveScreenshot(fileName);
			}

			async UniTask CaptureGameSettingsWindowAsync(IDevScreenshotsExecutor executor, string fileName)
			{
				try
				{
					gameplayRouting.StartGame(true);
					if (!await WaitForWindowAsync<GameWindow>("GameWindow"))
						return;

					await UniTask.WaitForSeconds(POPUP_DELAY);

					settingsService.OpenSettingsWindow(Place.GameWindow);
					if (!await WaitForWindowAsync<SettingsWindow>("SettingsWindow"))
						return;

					await UniTask.WaitForSeconds(POPUP_DELAY);

					await executor.TakeAndSaveScreenshot(fileName);
				}
				finally
				{
					await ReturnToMainMenuAsync();
				}
			}

			async UniTask<bool> OpenPrivacyPopupAsync(SettingsWindow settingsWindow)
			{
				_ = settingsWindow;
				var privacyPopup = windowsManager.Open<PrivacyBottomPopup>();
				privacyPopup.PrivacyPreferencesButton.gameObject.SetActive(Severex.Legal.SeverexLegal.IsConsentRegion);
				return await WaitForWindowAsync<PrivacyBottomPopup>("PrivacyBottomPopup");
			}

			async UniTask<bool> OpenDeleteAccountPopupAsync(SettingsWindow settingsWindow)
			{
				_ = settingsWindow;
				windowsManager.Open<DeleteAccountBottomPopup>();
				return await WaitForWindowAsync<DeleteAccountBottomPopup>("DeleteAccountBottomPopup");
			}

			async UniTask<bool> OpenFontSizePopupAsync(SettingsWindow settingsWindow)
			{
				_ = settingsWindow;
				var popup = windowsManager.Open<ChangeFontSizePopup>();
				var data = ChangeFontHelper.WORDS_BY_LANGUAGE[AppLocalization.CurrentLanguage];
				popup.Init(data, userDataService.UserData.FontSize);
				return await WaitForWindowAsync<ChangeFontSizePopup>("ChangeFontSizePopup");
			}

			async UniTask<bool> OpenChangeLanguagePopupAsync(SettingsWindow settingsWindow)
			{
				_ = settingsWindow;
				var popup = windowsManager.Open<ChangeLanguageBottomPopup>();
				popup.Init(AppLocalization.CurrentLanguage, AppLocalization.SUPPORT_LANGUAGES);
				return await WaitForWindowAsync<ChangeLanguageBottomPopup>("ChangeLanguageBottomPopup");
			}

			async UniTask<bool> OpenChangeLanguageConfirmationPopupAsync(SettingsWindow settingsWindow)
			{
				if (!await OpenChangeLanguagePopupAsync(settingsWindow))
					return false;

				windowsManager.Open<ChangeLanguageConfirmationPopup>();
				return await WaitForWindowAsync<ChangeLanguageConfirmationPopup>("ChangeLanguageConfirmationPopup");
			}

			async UniTask<bool> OpenTermsWindowAsync(SettingsWindow settingsWindow)
			{
				_ = settingsWindow;
				windowsManager.Open<TermsWindow>().Initialize(_ => { });
				return await WaitForWindowAsync<TermsWindow>("TermsWindow");
			}

			async UniTask<bool> OpenKeyboardTypePopupAsync(SettingsWindow settingsWindow)
			{
				_ = settingsWindow;
				if (!KeyboardData.LanguageHasDifferentKeyboardTypes(AppLocalization.CurrentLanguage))
					return false;

				keyboardTypeChangeService.OpenChangeKeyboardTypePopup("settings");
				return await WaitForWindowAsync<SetKeyboardTypePopup>("SetKeyboardTypePopup");
			}

			async UniTask StartGamePopupAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "StartGamePopup", async () =>
				{
					var popup = windowsManager.GetWindow<StartGamePopup>();
					var currentLevel = progressDataService.ProgressData.TotalCompletedThemesLevels;
					popup.Initialize(currentLevel + 1, currentLevelProgressDataService.WasProgressCurrentLevel());
					windowsManager.Open(popup);
					return await WaitForWindowAsync<StartGamePopup>("StartGamePopup");
				});
			}

			async UniTask ExitAppPopupAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "ExitWindow", async () =>
				{
					windowsManager.Open<ExitWindow>().Initialize(ExitWindow.ExitType.App, () => { }, () => { });
					return await WaitForWindowAsync<ExitWindow>("ExitWindow");
				});
			}

			async UniTask ExitGamePopupAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureGamePopupAsync(executor, "ExitGameWindow", async () =>
				{
					windowsManager.Open<ExitGameWindow>().Initialize(() => { }, () => { });
					return await WaitForWindowAsync<ExitGameWindow>("ExitGameWindow");
				});
			}

			async UniTask TermsWindowAsync(IDevScreenshotsExecutor executor) =>
				await CaptureSettingsPopupAsync(executor, "TermsWindow", OpenTermsWindowAsync);

			async UniTask SettingsWindowGameAsync(IDevScreenshotsExecutor executor) =>
				await CaptureGameSettingsWindowAsync(executor, "SettingsWindow_Game");

			async UniTask ChangeLanguageBottomPopupAsync(IDevScreenshotsExecutor executor) =>
				await CaptureSettingsPopupAsync(executor, "ChangeLanguageBottomPopup", OpenChangeLanguagePopupAsync);

			async UniTask ChangeLanguageConfirmationPopupAsync(IDevScreenshotsExecutor executor) =>
				await CaptureSettingsPopupAsync(executor, "ChangeLanguageConfirmationPopup",
					OpenChangeLanguageConfirmationPopupAsync);

			async UniTask ChangeFontSizePopupAsync(IDevScreenshotsExecutor executor) =>
				await CaptureSettingsPopupAsync(executor, "ChangeFontSizePopup", OpenFontSizePopupAsync);

			async UniTask SetKeyboardTypePopupAsync(IDevScreenshotsExecutor executor)
			{
				if (!KeyboardData.LanguageHasDifferentKeyboardTypes(AppLocalization.CurrentLanguage))
					return;

				await CaptureSettingsPopupAsync(executor, "SetKeyboardTypePopup", OpenKeyboardTypePopupAsync);
			}

			async UniTask PrivacyBottomPopupAsync(IDevScreenshotsExecutor executor) =>
				await CaptureSettingsPopupAsync(executor, "PrivacyBottomPopup", OpenPrivacyPopupAsync);

			async UniTask DeleteAccountBottomPopupAsync(IDevScreenshotsExecutor executor) =>
				await CaptureSettingsPopupAsync(executor, "DeleteAccountBottomPopup", OpenDeleteAccountPopupAsync);

			async UniTask NewLanguagePopoverAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "NewLanguagePopover", async () =>
				{
					var popup = windowsManager.GetWindow<NewLanguagePopover>();
					var targetLanguage = AppLocalization.CurrentLanguage == SystemLanguageSeverex.Spanish
						? SystemLanguageSeverex.English
						: SystemLanguageSeverex.Spanish;
					popup.Initialize(targetLanguage);
					windowsManager.Open(popup);
					return await WaitForWindowAsync<NewLanguagePopover>("NewLanguagePopover");
				});
			}

			async UniTask NoInternetConnectionWindowAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "NoInternetConnectionWindow", async () =>
				{
					var popup = windowsManager.GetWindow<NoInternetConnectionWindow>();
					windowsManager.Open(popup);
					return await WaitForWindowAsync<NoInternetConnectionWindow>("NoInternetConnectionWindow");
				});
			}

			async UniTask NoVideoAvailableWindowAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "NoVideoAvailableWindow", async () =>
				{
					var popup = windowsManager.GetWindow<NoVideoAvailableWindow>();
					windowsManager.Open(popup);
					return await WaitForWindowAsync<NoVideoAvailableWindow>("NoVideoAvailableWindow");
				});
			}

			async UniTask LoadingLevelPopupAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "LoadingLevelPopup", async () =>
				{
					var popup = windowsManager.GetWindow<LoadingLevelPopup>();
					windowsManager.Open(popup);
					return await WaitForWindowAsync<LoadingLevelPopup>("LoadingLevelPopup");
				});
			}

			async UniTask NativeWindowLoadingPopupAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "NativeWindowLoadingPopup", async () =>
				{
					windowsManager.Open<NativeWindowLoadingPopup>();
					return await WaitForWindowAsync<NativeWindowLoadingPopup>("NativeWindowLoadingPopup");
				});
			}

			async UniTask MistakesLimitPopoverAsync(IDevScreenshotsExecutor executor)
			{
				var popup = windowsManager.GetWindow<MistakesLimitPopover>();
				popup.Initialize(() => { }, () => { }, () => { });
				windowsManager.Open(popup);
				if (!await WaitForWindowAsync<MistakesLimitPopover>("MistakesLimitPopover"))
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);
				await executor.TakeAndSaveScreenshot("MistakesLimitPopover");
			}

			async UniTask NotEnoughLivesWindowAsync(IDevScreenshotsExecutor executor)
			{
				notEnoughLivesWindowOpenService.OpenNotEnoughLivesWindow("screenshots");
				if (!await WaitForWindowAsync<NotEnoughLivesWindow>("NotEnoughLivesWindow"))
					return;

				await UniTask.WaitForSeconds(POPUP_DELAY);
				await executor.TakeAndSaveScreenshot("NotEnoughLivesWindow");
			}

			async UniTask SubscriptionHintsPopoverAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "SubscriptionHintsPopover", async () =>
				{
					var popup = windowsManager.GetWindow<SubscriptionHintsPopover>();
					popup.Initialize(3);
					windowsManager.Open(popup);
					return await WaitForWindowAsync<SubscriptionHintsPopover>("SubscriptionHintsPopover");
				});
			}

			async UniTask PopoverWithoutBannerAsync(IDevScreenshotsExecutor executor)
			{
				await CaptureMenuPopupAsync(executor, "PopoverWithoutBanner", async () =>
				{
					windowsManager.Open<PopoverWithoutBanner>();
					return await WaitForWindowAsync<PopoverWithoutBanner>("PopoverWithoutBanner");
				});
			}

			ScreenshotSettings = new List<ScreenshotSettings>
			{
				new()
				{
					DisplayName = "SettingsWindow Menu",
					WindowName = "SettingsWindow_Menu",
					OpenWindowAction = () => settingsService.OpenSettingsWindow(Place.MenuWindow),
					WaitForReadyCondition = () => windowsManager.IsOpened<SettingsWindow>(),
				},
				new()
				{
					DisplayName = "SettingsWindow Game",
					WindowName = "SettingsWindow_Game",
					CustomScreenshotAction = SettingsWindowGameAsync,
				},
				new()
				{
					DisplayName = "ShopWindow",
					WindowName = "ShopWindow",
					OpenWindowAction = () => shopService.OpenShopWindow("debug"),
					WaitForReadyCondition = () => windowsManager.IsOpened<ShopPopover>(),
				},
				new()
				{
					DisplayName = "SpecialOfferWindow",
					WindowName = "SpecialOfferWindow",
					OpenWindowAction = () => specialOfferService.OpenSpecialOffer(default),
					WaitForReadyCondition = () => windowsManager.IsOpened<SpecialOfferPopover>(),
				},
				new()
				{
					DisplayName = "TermsWindow",
					WindowName = "TermsWindow",
					CustomScreenshotAction = TermsWindowAsync,
				},
				new()
				{
					DisplayName = "StartGamePopup",
					WindowName = "StartGamePopup",
					CustomScreenshotAction = StartGamePopupAsync,
				},
				new()
				{
					DisplayName = "ExitGameWindow",
					WindowName = "ExitGameWindow",
					CustomScreenshotAction = ExitGamePopupAsync,
				},
				new()
				{
					DisplayName = "ExitWindow",
					WindowName = "ExitWindow",
					CustomScreenshotAction = ExitAppPopupAsync,
				},
				new()
				{
					DisplayName = "PrivacyBottomPopup",
					WindowName = "PrivacyBottomPopup",
					CustomScreenshotAction = PrivacyBottomPopupAsync,
				},
				new()
				{
					DisplayName = "DeleteAccountBottomPopup",
					WindowName = "DeleteAccountBottomPopup",
					CustomScreenshotAction = DeleteAccountBottomPopupAsync,
				},
				new()
				{
					DisplayName = "ChangeLanguageBottomPopup",
					WindowName = "ChangeLanguageBottomPopup",
					CustomScreenshotAction = ChangeLanguageBottomPopupAsync,
				},
				new()
				{
					DisplayName = "ChangeLanguageConfirmationPopup",
					WindowName = "ChangeLanguageConfirmationPopup",
					CustomScreenshotAction = ChangeLanguageConfirmationPopupAsync,
				},
				new()
				{
					DisplayName = "ChangeFontSizePopup",
					WindowName = "ChangeFontSizePopup",
					CustomScreenshotAction = ChangeFontSizePopupAsync,
				},
				new()
				{
					DisplayName = "SetKeyboardTypePopup",
					WindowName = "SetKeyboardTypePopup",
					CustomScreenshotAction = SetKeyboardTypePopupAsync,
				},
				new()
				{
					DisplayName = "LoadingLevelPopup",
					WindowName = "LoadingLevelPopup",
					CustomScreenshotAction = LoadingLevelPopupAsync,
				},
				new()
				{
					DisplayName = "NoInternetConnectionWindow",
					WindowName = "NoInternetConnectionWindow",
					CustomScreenshotAction = NoInternetConnectionWindowAsync,
				},
				new()
				{
					DisplayName = "NoVideoAvailableWindow",
					WindowName = "NoVideoAvailableWindow",
					CustomScreenshotAction = NoVideoAvailableWindowAsync,
				},
				new()
				{
					DisplayName = "NativeWindowLoadingPopup",
					WindowName = "NativeWindowLoadingPopup",
					CustomScreenshotAction = NativeWindowLoadingPopupAsync,
				},
				new()
				{
					DisplayName = "MistakesLimitPopover",
					WindowName = "MistakesLimitPopover",
					CustomScreenshotAction = MistakesLimitPopoverAsync,
				},
				new()
				{
					DisplayName = "NotEnoughLivesWindow",
					WindowName = "NotEnoughLivesWindow",
					CustomScreenshotAction = NotEnoughLivesWindowAsync,
				},
				new()
				{
					DisplayName = "SubscriptionHintsPopover",
					WindowName = "SubscriptionHintsPopover",
					CustomScreenshotAction = SubscriptionHintsPopoverAsync,
				},
				new()
				{
					DisplayName = "NewLanguagePopover",
					WindowName = "NewLanguagePopover",
					CustomScreenshotAction = NewLanguagePopoverAsync,
				},
				new()
				{
					DisplayName = "PopoverWithoutBanner",
					WindowName = "PopoverWithoutBanner",
					CustomScreenshotAction = PopoverWithoutBannerAsync,
				},
			};
		}
	}
}
#endif
