using System;
using System.Collections.Generic;
using System.Linq;
using Client.Localizations;
using ClientMigration.Scripts.UI.Elements.Settings;
using Severex.Core.Localizations;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class ChangeLanguageBottomPopup : BaseWindowAnimatedPos
	{
		private const string LANGUAGE_KEY = "lang_new_{0}";
		[SerializeField] private List<LanguageView> _languageViews;
		[SerializeField] private LanguageView _languageViewPrefab;
		[SerializeField] private Button _acceptButton;
		[SerializeField] private Transform _content;
		[SerializeField] private Button _closeAllButton;

		public event Action<SystemLanguageSeverex> OnAcceptButtonClicked;
		public event Action OnPlaySound;

		public Button CloseAllButton => _closeAllButton;

		private SystemLanguageSeverex _currentLanguageView;
		private SystemLanguageSeverex _currentAppLanguage;

		public void Init(SystemLanguageSeverex currentLanguage, List<SystemLanguageSeverex> languages)
		{
			_currentAppLanguage = currentLanguage;
			_currentLanguageView = currentLanguage;
			CreateAndInitLanguageViews(languages);
			_acceptButton.onClick.AddListener(CallOnLanguageSelected);
		}

		private void CreateAndInitLanguageViews(List<SystemLanguageSeverex> languages)
		{
			_languageViewPrefab.Init(_currentAppLanguage);
			_languageViewPrefab.SetTitle(GetTitle(_currentAppLanguage));
			_languageViewPrefab.OnSelected += HandleButtonClick;

			for (int i = 0; i < languages.Count; i++)
			{
				if (languages[i] == _currentAppLanguage) continue;
				var language = languages[i];
				var languageView = Instantiate(_languageViewPrefab, _content);
				languageView.Init(language);
				languageView.SetTitle(GetTitle(language));
				languageView.OnSelected += HandleButtonClick;
				_languageViews.Add(languageView);

				if (i == languages.Count - 1)
					languageView.DisableLine();
			}

			_languageViews.FirstOrDefault(x => x.ElementValue == _currentAppLanguage)?.Select();

			string GetTitle(SystemLanguageSeverex language)
			{
				var pref = AppLocalization.GetLanguageString(language);
				var title = string.Format(LANGUAGE_KEY, pref).Translate();

				return title;
			}
		}

		private void HandleButtonClick(SystemLanguageSeverex selectedLanguage)
		{
			if (_currentLanguageView == selectedLanguage) return;
			OnPlaySound?.Invoke();
			_currentLanguageView = selectedLanguage;
			_acceptButton.interactable = selectedLanguage != _currentAppLanguage;

			_acceptButton.image.color =
				selectedLanguage != _currentAppLanguage
					? GameConstants.Colors.GREEN_COLOR
					: GameConstants.Colors.GREEN_INACTIVE_COLOR;

			foreach (var languageView in _languageViews)
			{
				if (selectedLanguage == languageView.ElementValue)
					languageView.Select();
				else
					languageView.Unselect();
			}
		}

		private void CallOnLanguageSelected()
		{
			OnAcceptButtonClicked?.Invoke(_currentLanguageView);
		}

		private void OnDestroy()
		{
			_acceptButton.onClick.RemoveAllListeners();
			_closeAllButton.onClick.RemoveAllListeners();
			OnAcceptButtonClicked = null;
			OnPlaySound = null;
		}
	}
}
