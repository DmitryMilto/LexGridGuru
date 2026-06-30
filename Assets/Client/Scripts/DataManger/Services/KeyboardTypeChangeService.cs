using System;
using Client.Localizations;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Game;
using ClientMigration.Scripts;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Windows;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class KeyboardTypeChangeService
	{
		private readonly WindowsManager _windowsManager;
		private readonly UserDataService _userDataService;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;
		private string _placement;

		public event Action<KeyboardType> OnChangeKeyboardTypeButtonClicked;
		public event Action OnCrossButtonClicked;

		public KeyboardTypeChangeService(UserDataService userDataService, 
										 WindowsManager windowsManager, 
										 WindowsAnalyticsService windowsAnalyticsService)
		{
			_userDataService = userDataService;
			_windowsManager = windowsManager;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void OpenChangeKeyboardTypePopup(string placement)
		{
			_placement = placement;
			var popup = _windowsManager.Open<SetKeyboardTypePopup>();

			var data = KeyboardData.LANGUAGES_KEYBOARD_TYPE_MAPPING[AppLocalization.CurrentLanguage];

			KeyboardType? type = null;

			if (_userDataService.UserData.KeyboardTypes.ContainsKey((int)AppLocalization.CurrentLanguage))
				type = _userDataService.UserData.KeyboardTypes[(int)AppLocalization.CurrentLanguage];

			void CrossButtonClicked()
			{
				_windowsManager.CloseAllPopUps();
				OnCrossButtonClicked?.Invoke();
				OnCrossButtonClicked = null;
			}

			popup.Init(data, type);
			popup.OnKeyboardTypeSelected += CallOnChangeKeyboardTypeButtonClicked;
			popup.CloseAllButton.onClick.AddListener(CrossButtonClicked);
			popup.BackButton.onClick.AddListener(RemoveListeners);
		}

		private void CallOnChangeKeyboardTypeButtonClicked(KeyboardType keyboardType)
		{
			var success =
				_userDataService.UserData.KeyboardTypes.TryGetValue((int)AppLocalization.CurrentLanguage,
					out var kType);

			if (kType == keyboardType && success)
				return;

			if (!string.IsNullOrEmpty(_placement))
				_windowsAnalyticsService.SendKeyboardUpdate(kType, keyboardType, _placement,
					AppLocalization.CurrentLanguage);

			_userDataService.UserData.KeyboardTypes[(int)AppLocalization.CurrentLanguage] = keyboardType;
			_userDataService.SaveUserDataAsync().Forget();
			OnChangeKeyboardTypeButtonClicked?.Invoke(keyboardType);
			_windowsManager.CloseAllPopUps();
			_placement = null;
		}

		public void RemoveListeners()
		{
			OnCrossButtonClicked = null;
			OnChangeKeyboardTypeButtonClicked = null;
		}

		public void InitKeyboard(KeyboardView keyboardView, KeyboardType keyboardType)
		{
			keyboardView.Init(KeyboardData.GetKeyboardSymbols(AppLocalization.GetCurrentLanguageString(),
				keyboardType));
		}
	}
}
