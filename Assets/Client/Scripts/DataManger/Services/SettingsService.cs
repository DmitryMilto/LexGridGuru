using System;
using System.Text;
using Client.Localizations;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game.Loadings;
using Client.UI;
using Client.Windows;
using ClientMigration.Scripts;
using Cysharp.Threading.Tasks;
using Severex.Ads;
using Severex.Analytics;
using Severex.Core.Audio;
using Severex.Core.Lives;
using Severex.Core.Localizations;
using Severex.Core.Session;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Crashlytics;
using Severex.Legal;
using Severex.Purchasing;
using Severex.Vibration;
using UnityEditor;
using UnityEngine;
using VContainer;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Client.Scripts.Game
{
	// [UsedImplicitly]
	public class SettingsService : IDisposable
	{
#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern string get_build_number();
#endif
		private WindowsManager _windowsManager;
		private IVibrationManager _vibrationManager;
		private ABaseIapController _iapController;
		private UserDataService _userDataService;

		private SettingsWindow _settingsWindow;
		private GlobalReinitService _globalReinitService;
		private KeyboardTypeChangeService _keyboardTypeChangeService;

		private AudioManager _audioManager;
		private ShopService _shopService;
		private AlertPopupsBehaviorService _alertPopupsBehaviorService;
		private AppReloadService _appReloadService;
		private WindowsAnalyticsService _windowsAnalyticsService;
		private TutorialDataService _tutorialDataService;
		private LivesController _livesController;
		private IAdsController AdsController;
		private PurchaseRestoreStateService _purchaseRestoreStateService;
		private bool _isOpened;
		private NativeWindowLoadingPopup _restoreLoadingWindow;

		public event Action OnRestartLevelButtonClicked;
		public event Action<FontSize> OnChangeFontSizeButtonClicked;
		public event Action<KeyboardType> OnChangeKeyboardTypeButtonClicked;
		public event Action<bool> OnGameplayOneHandNavigationToggleChangeState;
		public event Action<bool> OnGameplayHighlightCellsChanged;
		public event Action OnBackToMenuButtonClicked;
		public event Action OnAppReInit;

		[Inject]
		public void Construct(WindowsManager windowsManager, ABaseIapController iapController,
							  IVibrationManager vibrationManager, UserDataService userDataService,
							  KeyboardTypeChangeService keyboardTypeChangeService, AudioManager audioManager,
							  ShopService shopService, AlertPopupsBehaviorService alertPopupsBehaviorService,
							  AppReloadService appReloadService, WindowsAnalyticsService windowsAnalyticsService,
							  LivesController livesController,
							  TutorialDataService tutorialDataService, IAdsController adsController,
							  PurchaseRestoreStateService purchaseRestoreStateService)
		{
			_windowsManager = windowsManager;
			_iapController = iapController;
			_vibrationManager = vibrationManager;
			_userDataService = userDataService;
			_keyboardTypeChangeService = keyboardTypeChangeService;
			_audioManager = audioManager;
			_shopService = shopService;
			_alertPopupsBehaviorService = alertPopupsBehaviorService;
			_appReloadService = appReloadService;
			_windowsAnalyticsService = windowsAnalyticsService;
			_livesController = livesController;
			_tutorialDataService = tutorialDataService;
			AdsController = adsController;
			_purchaseRestoreStateService = purchaseRestoreStateService;
		}

		public void OpenSettingsWindow(Place place)
		{
			if (_isOpened) return;

			_isOpened = true;
			_settingsWindow = _windowsManager.Open<SettingsWindow>();
			_settingsWindow.Initialize(OnClosed);
			AddDefaultListenersToSettingsWindow(_settingsWindow);
			InitSoundsSettings(_settingsWindow);

			_settingsWindow.HighlightCellsElement.SetActive(true);

			SetToggleValueWithoutNotify(_settingsWindow.HighlightCellsToggle,
				_userDataService.UserData.HighlightCellsSelectionEnabled);

			_settingsWindow.HighlightCellsToggle.Toggle.onValueChanged.AddListener(ChangeValueForHighlightCellsToggle);

			_settingsWindow.OneHandElement.SetActive(true);
			SetToggleValueWithoutNotify(_settingsWindow.OneHandToggle, _userDataService.UserData.OneHandEnabled);
			_settingsWindow.OneHandToggle.Toggle.onValueChanged.AddListener(ChangeValueForOneHandNavigation);

			_settingsWindow.Destroyed += OnSettingWindowDestroyed;
			_iapController.OnRestoreEnded += HandleRestorePurchasesEnded;

			switch (place)
			{
				case Place.GameWindow:
					InitButtonsForGameWindow(_settingsWindow);

					break;
				case Place.DailyChallengeWindow:
				case Place.LeaderboardInGameplayFlow:
					InitButtonsForDailyChallengeWindow(_settingsWindow);

					break;
			}
		}

		private void OnSettingWindowDestroyed()
		{
			_isOpened = false;
			OnRestartLevelButtonClicked = null;
			OnChangeFontSizeButtonClicked = null;
			OnBackToMenuButtonClicked = null;
			OnChangeKeyboardTypeButtonClicked = null;
			OnGameplayHighlightCellsChanged = null;
			OnGameplayOneHandNavigationToggleChangeState = null;
			_iapController.OnRestoreEnded -= HandleRestorePurchasesEnded;
			_keyboardTypeChangeService.RemoveListeners();
		}

		private void InitButtonsForDailyChallengeWindow(SettingsWindow settingsWindow)
		{
			settingsWindow.BackToPanel.SetActive(true);
			settingsWindow.BackToPanelSpace.SetActive(true);
			settingsWindow.BackToMenuButton.gameObject.SetActive(true);

			settingsWindow.BackToMenuButton.onClick.AddListener(CallBackButtonClicked);
		}

		private void InitButtonsForGameWindow(SettingsWindow settingsWindow)
		{
			settingsWindow.BackToPanel.gameObject.SetActive(true);
			settingsWindow.BackToPanelSpace.gameObject.SetActive(true);

			settingsWindow.RestartLevelButton.gameObject.SetActive(true);
			settingsWindow.RestartLevelButton.SetAdditionalContentEnabled(_livesController.IsActivated);

			// font_size_normal
			// font_size_medium
			// font_size_large
			settingsWindow.FontSizeButton.gameObject.SetActive(true);
			settingsWindow.FontSizeButton.onClick.AddListener(OpenChangeFontSizePopUp);

			settingsWindow.RestartLevelButton.Button.onClick.AddListener(RestartLevel);

			settingsWindow.HowToPlayButton.gameObject.SetActive(true);
			settingsWindow.HowToPlayButton.onClick.AddListener(OpenHowToPlayPopup);

			if (KeyboardData.LanguageHasDifferentKeyboardTypes(AppLocalization.CurrentLanguage))
			{
				settingsWindow.ChangeKeyboardTypeButton.gameObject.SetActive(true);

				settingsWindow.ChangeKeyboardTypeButton.onClick.AddListener(OpenChangeKeyboardTypePopUp);

				settingsWindow.KeyboardTypeText.text =
					AppLocalization.KEYBOARD_TYPE_LOCALIZATION_KEYS_MAPPING[
						_userDataService.UserData.KeyboardTypes[(int)AppLocalization.CurrentLanguage]].Translate();
			}

			settingsWindow.FontText.text =
				AppLocalization.FONT_SIZE_LOCALIZATION_KEYS_MAPPING[_userDataService.UserData.FontSize].Translate();

			void CloseAllPopupsForTypeChangeKeyboardTypeChange(KeyboardType keyboardType) => CloseAllPopups();

			_keyboardTypeChangeService.OnChangeKeyboardTypeButtonClicked +=
				CallOnTypeChangeKeyboardTypeChangeButtonClicked;

			_keyboardTypeChangeService.OnChangeKeyboardTypeButtonClicked +=
				CloseAllPopupsForTypeChangeKeyboardTypeChange;
		}

		private void OpenChangeKeyboardTypePopUp()
		{
			_keyboardTypeChangeService.OpenChangeKeyboardTypePopup("settings");
			_keyboardTypeChangeService.OnCrossButtonClicked += CloseAllPopupsAndShowInter;
		}

		private void CallOnTypeChangeKeyboardTypeChangeButtonClicked(KeyboardType type) =>
			OnChangeKeyboardTypeButtonClicked?.Invoke(type);

		private void CloseAllPopups() => _windowsManager.CloseAllPopUps();

		private void CloseAllPopupsAndShowInter()
		{
			CloseAllPopups();
			ShowInterstitialOnClose();
		}

		private void OpenChangeFontSizePopUp()
		{
			CallPlaySoundClick();
			var popup = _windowsManager.Open<ChangeFontSizePopup>();

			var data = ChangeFontHelper.WORDS_BY_LANGUAGE[AppLocalization.CurrentLanguage];
			popup.Init(data, _userDataService.UserData.FontSize);
			popup.OnFontSizeChanged += CallOnChangeFontSizeButtonClicked;
			popup.AcceptAndCloseButton.onClick.AddListener(CloseAllPopups);
			popup.CloseAllButton.onClick.AddListener(CloseAllPopupsAndShowInter);
			_windowsAnalyticsService.SendChangeFontSizePopupOpen();
		}

		private void CallOnChangeFontSizeButtonClicked(FontSize fontSize)
		{
			var oldFontSize = _userDataService.UserData.FontSize;
			_userDataService.UserData.FontSize = fontSize;
			_userDataService.SaveUserDataAsync().Forget();
			OnChangeFontSizeButtonClicked?.Invoke(fontSize);
			_windowsAnalyticsService.SendChangeFontSizePopupClosed(oldFontSize);
		}

		private void RestartLevel()
		{
			CallPlaySoundClick();

			if (_livesController.Count > 1)
				CloseAllPopups();

			OnRestartLevelButtonClicked?.Invoke();
		}

		private void CallBackButtonClicked()
		{
			CallPlaySoundClick();
			CloseAllPopups();
			OnBackToMenuButtonClicked?.Invoke();
		}

		private void InitSoundsSettings(SettingsWindow s)
		{
			SetToggleValueWithoutNotify(s.VibrationToggle, _vibrationManager.EnabledSettings);
			s.VibrationToggle.Toggle.onValueChanged.AddListener(ChangeValueForVibrationToggle);
			s.VibrationToggle.gameObject.SetActive(_vibrationManager.IsSupport());

			SetToggleValueWithoutNotify(s.SoundsToggle, _audioManager.Sfx.Enabled);
			s.SoundsToggle.Toggle.onValueChanged.AddListener(ChangeValueForSoundsToggle);
		}

		private static void SetToggleValueWithoutNotify(SwitchToggle switchToggle, bool value)
		{
			if (switchToggle?.Toggle == null) return;

			switchToggle.Toggle.SetIsOnWithoutNotify(value);
			switchToggle.OnToggle(value);
		}

		private void ChangeValueForSoundsToggle(bool value)
		{
			_vibrationManager?.VibrateIfSupportAndEnabled(VibrationType.LIGHT_IMPACT);
			_audioManager.Sfx.SetupEnabled(value);
		}

		private void ChangeValueForVibrationToggle(bool value)
		{
			_vibrationManager?.SetEnabledSettings(value);

			if (value)
			{
				_vibrationManager?.VibrateIfSupportAndEnabled(VibrationType.LIGHT_IMPACT);
			}
		}

		private void ChangeValueForHighlightCellsToggle(bool value)
		{
			if (value == _userDataService.UserData.HighlightCellsSelectionEnabled) return;

			_vibrationManager?.VibrateIfSupportAndEnabled(VibrationType.LIGHT_IMPACT);
			_userDataService.UserData.HighlightCellsSelectionEnabled = value;
			_userDataService.SaveUserDataAsync().Forget();
			_windowsAnalyticsService.SendSettingsHighlightCellsAction(value);
			OnGameplayHighlightCellsChanged?.Invoke(value);
		}

		private void ChangeValueForOneHandNavigation(bool value)
		{
			if (value == _userDataService.UserData.OneHandEnabled) return;

			_vibrationManager?.VibrateIfSupportAndEnabled(VibrationType.LIGHT_IMPACT);
			_userDataService.UserData.OneHandEnabled = value;
			_userDataService.SaveUserDataAsync().Forget();
			OnGameplayOneHandNavigationToggleChangeState?.Invoke(value);
		}

		private void AddDefaultListenersToSettingsWindow(SettingsWindow s)
		{
			s.LevelsLanguageButton.onClick.AddListener(OpenChangeLanguagePopUp);

			s.ShopButton.onClick.AddListener(OpenShopWindow);
			s.RestoreButton.onClick.AddListener(RestorePurchases);
			s.PrivacyButton.onClick.AddListener(OpenPrivacyBottomPopUpWindow);
			s.SupportButton.onClick.AddListener(ContactSupport);
		}

		private void OpenHowToPlayPopup()
		{
			CallPlaySoundClick();
			_tutorialDataService.OpenTutorialPopup(GameConstants.Analytics.PlacementNames.Settings);
		}

		private void ContactSupport()
		{
			CallPlaySoundClick();

			var ex = new Exception(".contactSupport");
			Debug.LogException(ex);

			if (!PlayerPrefsExtensions.GetBool(GameConstants.PlayerPrefsKeys.ContactUsTerms))
			{
				AnalyticsManager.TermsAndPrivacyShow();

				_windowsManager.Open<TermsWindow>().Initialize(b =>
				{
					AnalyticsManager.TermsAndPrivacyAction(b ? "accept" : "close");

					if (!b) return;

					PlayerPrefsExtensions.SetBool(GameConstants.PlayerPrefsKeys.ContactUsTerms, true);
					PlayerPrefs.Save();

					SendMail().Forget();
				});

				return;
			}

			SendMail().Forget();

			async UniTaskVoid SendMail()
			{
				var mailUrl = await GetMailUrl();
				Application.OpenURL(mailUrl);
			}

			async UniTask<string> GetMailUrl()
			{
				string email = "support@severex.io";
				string subject = Application.productName.UrlEscape();
				string body = (await MakeBody()).UrlEscape();
				string fullPath = "mailto:" + email + "?subject=" + subject + "&body=" + body;

				return fullPath;
			}

			async UniTask<string> MakeBody()
			{
				StringBuilder sb = new StringBuilder();
				sb.Append("\n\n\n\n\n------DO NOT DELETE------\n");
				sb.Append("UTC Time: " + DateTime.UtcNow.ToString("G") + "\n");
				sb.Append("OS: " + SystemInfo.operatingSystem + "\n");
				sb.Append("Device Type: " + SystemInfo.deviceType + "\n");
				sb.Append("Device Model: " + SystemInfo.deviceModel + "\n");
				sb.Append("Device ID: " + SystemInfo.deviceUniqueIdentifier + "\n");
				sb.Append($"App Version: {Application.version}({GetBuildNumber()})\n");
				sb.Append("Session ID: " + SessionManager.SessionID + "\n");
				sb.Append("Adjust User ID: " + CrashlyticsManager.GetDefaultUserId() + "\n");

				if (PlayerPrefs.HasKey(GameConstants.PlayerPrefsKeys.ABTestName) &&
					PlayerPrefs.HasKey(GameConstants.PlayerPrefsKeys.ABGroupName))
				{
					sb.Append($"User Info: {PlayerPrefs.GetString(GameConstants.PlayerPrefsKeys.ABTestName)} | " +
							  $"{PlayerPrefs.GetString(GameConstants.PlayerPrefsKeys.ABGroupName)}" +
							  "\n");
				}

				sb.Append("-------------------------");

				return sb.ToString();
			}
		}

		private void OpenPrivacyBottomPopUpWindow()
		{
			CallPlaySoundClick();
			_settingsWindow.IsDestroyAfterClose = false;

			var confidentialBottomPopup = _windowsManager.Open<PrivacyBottomPopup>();

			void OpenTerms()
			{
				CallPlaySoundClick();
				Application.OpenURL(GameConstants.TermsUrl);
			}

			void OpenPrivacy()
			{
				CallPlaySoundClick();
				Application.OpenURL(GameConstants.PrivacyUrl);
			}

			void OpenConsent()
			{
				CallPlaySoundClick();
				SeverexLegal.ShowConsentFromSettings(null);
			}

			void CloseAll()
			{
				_settingsWindow.IsDestroyAfterClose = true;
				confidentialBottomPopup.OnClose -= CloseAll;
				CloseAllPopupsAndShowInter();
			}

			void CloseConfidentialBottomPopup()
			{
				_settingsWindow.IsDestroyAfterClose = true;
				confidentialBottomPopup.OnClose -= CloseAll;
				_windowsManager.Close(confidentialBottomPopup);
			}

			confidentialBottomPopup.BackButton.onClick.AddListener(CloseConfidentialBottomPopup);
			confidentialBottomPopup.OnClose += CloseAll;
			confidentialBottomPopup.TermsOfUseButton.onClick.AddListener(OpenTerms);
			confidentialBottomPopup.PrivacyPolicyButton.onClick.AddListener(OpenPrivacy);
			confidentialBottomPopup.DeleteAccountButton.onClick.AddListener(OpenDeleteAccountPopup);
			confidentialBottomPopup.PrivacyPreferencesButton.onClick.AddListener(OpenConsent);
			confidentialBottomPopup.PrivacyPreferencesButton.gameObject.SetActive(SeverexLegal.IsConsentRegion);
		}

		private void OpenDeleteAccountPopup()
		{
			CallPlaySoundClick();
			var popup = _windowsManager.Open<DeleteAccountBottomPopup>();

			void CloseDeleteAccountPopup() => _windowsManager.Close(popup);

			void EraseAll()
			{
				CallBackButtonClicked();

				if (!NetworkConnectionChecker.IsConnected)
				{
					_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.DeleteAccount);

					return;
				}

				popup.EraseAll();
			}

			popup.CancelButton.onClick.AddListener(CloseDeleteAccountPopup);
			popup.ConfirmDeleteButton.onClick.AddListener(EraseAll);
		}

		private void RestorePurchases()
		{
			if (_purchaseRestoreStateService.IsInProgress) return;

			CallPlaySoundClick();
			_restoreLoadingWindow = _windowsManager.Open<NativeWindowLoadingPopup>();
			_purchaseRestoreStateService.IsInProgress = true;
			_iapController.RestorePurchases();
		}
		
		private void HandleRestorePurchasesEnded(bool success)
		{
			if (!_purchaseRestoreStateService.IsInProgress) return;

			if (_restoreLoadingWindow != null)
			{
				_windowsManager.Close(_restoreLoadingWindow);
				_restoreLoadingWindow = null;
			}

			MainTimer.WaitRealtimeAndCall("restore", 1f, PurchaseRestoreExit);

			return;

			void PurchaseRestoreExit()
			{
				DDebug.Log("[SettingService] Restore purchase ended successfully");
				_purchaseRestoreStateService.IsInProgress = false;
			}
		}

		private void OpenShopWindow()
		{
			CallPlaySoundClick();
			_shopService.OpenShopWindow("settings");
		}

		private void OpenChangeLanguagePopUp()
		{
			CallPlaySoundClick();
			var popup = _windowsManager.Open<ChangeLanguageBottomPopup>();

			popup.Init(AppLocalization.CurrentLanguage, AppLocalization.SUPPORT_LANGUAGES);

			popup.CloseAllButton.onClick.AddListener(CloseAllPopupsAndShowInter);
			popup.OnAcceptButtonClicked += CallOnLanguageSelected;
			popup.OnPlaySound += CallPlaySoundClick;
		}

		private void CallOnLanguageSelected(SystemLanguageSeverex lang)
		{
			var popup = _windowsManager.Open<ChangeLanguageConfirmationPopup>();

			void CloseChangeLanguageConfirmationPopup() => _windowsManager.Close(popup);

			popup.CancelButton.onClick.AddListener(CloseChangeLanguageConfirmationPopup);
			popup.AcceptButton.onClick.AddListener(ChangeLanguageCallback);

			void ChangeLanguageCallback() => ChangeLanguage(lang);
		}

		private void ChangeLanguage(SystemLanguageSeverex lang)
		{
			if (!NetworkConnectionChecker.IsConnected)
			{
				_alertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.ChangeLanguage);

				return;
			}

			_windowsAnalyticsService.SendLanguageUpdate(AppLocalization.CurrentLanguage, lang);
			_appReloadService.ReinitAfterChangeLanguage(lang);
		}

		private void CallPlaySoundClick()
		{
			_audioManager?.Sfx.Play(AudioKeys.click);
		}

		private void OnClosed()
		{
			ShowInterstitialOnClose();
		}

		private void ShowInterstitialOnClose()
		{
			AdsController.ShowInterstitial(GameConstants.AdsPlacement.SettingsClose);
		}

		private static string GetBuildNumber()
		{
#if UNITY_IOS && !UNITY_EDITOR
        return get_build_number();
#elif UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass contextCls = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject context = contextCls.GetStatic<AndroidJavaObject>("currentActivity"); 
        AndroidJavaObject packageMngr = context.Call<AndroidJavaObject>("getPackageManager");
        string packageName = context.Call<string>("getPackageName");
        AndroidJavaObject packageInfo = packageMngr.Call<AndroidJavaObject>("getPackageInfo", packageName, 0);
        return packageInfo.Get<int>("versionCode").ToString();
#elif UNITY_EDITOR
			return PlayerSettings.Android.bundleVersionCode.ToString();
#endif
		}

		public void Dispose()
		{
			OnAppReInit = null;
		}
	}
}
