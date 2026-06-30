using System.Threading;
using Client.Localizations;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Tools;
using Client.Scripts.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Windows;
using Severex.Core.Wrappers.StatusBar;
using Severex.Modules.Base;
using UnityEngine;

namespace Client.Loading
{
	public class CheckSupportedLanguageStage : ALoadingStage
	{
		public static bool CHOSEN_ON_THIS_SESSION = false;
		private readonly UserDataService _userDataService;
		private readonly WindowsManager _windowsManager;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;

		private SelectLanguageWindow _window;
		private bool _isClosed = false;

		private SystemLanguageSeverex _currentLanguage;
		private string _deviceLanguage;

		public override int Priority =>
			ClientLoadingPriorities.CHECK_SUPPORTED_LANGUAGE_BEFORE_LOADING_GAME_SCENE; // 1701

		public CheckSupportedLanguageStage(UserDataService userDataService, WindowsManager windowsManager,
										   WindowsAnalyticsService windowsAnalyticsService)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public override async UniTask LoadAsync(CancellationToken token)
		{
			if (PlayerPrefs.HasKey(GameConstants.Localization.LanguageCurrentKey)) return;
			CHOSEN_ON_THIS_SESSION = true;

			_deviceLanguage = LocalizationManager.GetDeviceLanguage();
			var isSupported = AppLocalization.TryGetSupportedLanguage(_deviceLanguage, out var language);

			if (isSupported)
			{
				ChooseLanguage(language);
				DDebug.Log($"[CheckSupportedLanguageStage] Auto choose language: {_deviceLanguage} - {language}");

				if (LocalizationManager.CurrentLanguage == _currentLanguage) return;
			}
			else
			{
				StatusBarWrapper.SetActive(true, StatusBarTheme.Black);

				DDebug.Log($"[CheckSupportedLanguageStage] Need choose language by user, device language: {_deviceLanguage}");

				_window = _windowsManager.GetWindow<SelectLanguageWindow>();

				_window.OnChooseLanguage += ChooseLanguageOnPopup;
				_window.Initialize();
				_windowsManager.Open(_window);
			}

			await UniTask.WaitUntil(() => _isClosed && LocalizationManager.CurrentLanguage == _currentLanguage,
				cancellationToken: token);

			var reinitServices = GlobalReinitService.ReinitableEntities;

			foreach (var item in reinitServices)
			{
				await item.ReInit(AppLocalization.CurrentLanguage);
				DDebug.Log("[CheckSupportedLanguageStage] Reinitialized: " + item.GetType().Name);
			}
		}

		private void ChooseLanguage(SystemLanguageSeverex language)
		{
			_currentLanguage = language;
			AppLocalization.CurrentLanguage = language;
			_isClosed = true;
		}

		private void ChooseLanguageOnPopup(SystemLanguageSeverex language)
		{
			_windowsAnalyticsService.SendLanguageUpdateOnStart(_deviceLanguage, language);
			ChooseLanguage(language);
		}
	}
}
