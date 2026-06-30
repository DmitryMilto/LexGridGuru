using System;
using System.Collections.Generic;
using System.Linq;
using Client.Localizations;
using ClientMigration.Scripts.UI.Elements.Settings;
using Severex.Core.Audio;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Scripts.Game
{
	public class SetKeyboardTypePopup : BaseWindowAnimatedPos
	{
		[Inject] public AudioManager AudioManager { get; set; }
		[SerializeField] private KeyboardTypeImageDictionary _keyboardTypeImages;
		[SerializeField] private GameObject _spaceBetweenKeyboardTypes;
		[SerializeField] private List<KeyboardTypeViewElement> _keyboardTypesViews;
		[SerializeField] private KeyboardTypeViewElement _keyboardTypeViewPrefab;
		[SerializeField] private Button _acceptButton;
		[SerializeField] private Transform _content;
		[SerializeField] private Button _closeAllButton;
		[SerializeField] private GameObject _firstShowTextObject;
		[SerializeField] private GameObject _offsetForFirstShow;

		public event Action<KeyboardType> OnKeyboardTypeSelected;
		public event Action OnDestroyed;

		public Button CloseAllButton => _closeAllButton;
		public Button AcceptButton => _acceptButton;
		public Button BackButton => _closeButton;

		private KeyboardType? _currentKeyboardType;
		private KeyboardType? _currentAppKeyboardType;

		public void Init(List<KeyboardType> types, KeyboardType? currentType = null)
		{
			_acceptButton.interactable = currentType != null;

			if (currentType != null)
			{
				_currentKeyboardType = currentType;
				_currentAppKeyboardType = currentType;
			}
			else
			{
				_closeAllButton.gameObject.SetActive(false);
				_closeButton.gameObject.SetActive(false);
				_firstShowTextObject.SetActive(true);
				_offsetForFirstShow.SetActive(true);
			}

			CreateAndInitKeyboardTypeViews(types);
			_acceptButton.onClick.AddListener(CallOnLanguageSelected);
		}

		private void CreateAndInitKeyboardTypeViews(List<KeyboardType> types)
		{
			_keyboardTypeViewPrefab.Init(types[0]);
			_keyboardTypeViewPrefab.SetTitle(AppLocalization.GetKeyboardTypeString(types[0]));
			var sprite = _keyboardTypeImages[types[0]];
			_keyboardTypeViewPrefab.SetKeyboardIcon(sprite);

			_keyboardTypeViewPrefab.OnSelected += HandleButtonClick;

			for (int i = 1; i < types.Count; i++)
			{
				var type = types[i];
				var keyboardTypeView = Instantiate(_keyboardTypeViewPrefab, _content);
				keyboardTypeView.Init(type);
				sprite = _keyboardTypeImages[type];
				keyboardTypeView.SetKeyboardIcon(sprite);
				keyboardTypeView.SetTitle(AppLocalization.GetKeyboardTypeString(type));
				keyboardTypeView.OnSelected += HandleButtonClick;
				_keyboardTypesViews.Add(keyboardTypeView);

				if (i == types.Count - 1) continue;
				Instantiate(_spaceBetweenKeyboardTypes, _content);
			}

			if (_currentAppKeyboardType == null)
				_keyboardTypesViews[0]?.Select();
			else
				_keyboardTypesViews.FirstOrDefault(x => x.ElementValue == _currentAppKeyboardType)?.Select();
			
		}

		private void HandleButtonClick(KeyboardType selectedType)
		{
			if (_currentKeyboardType == selectedType) return;
			AudioManager?.Sfx.Play(AudioKeys.click);
			_currentKeyboardType = selectedType;
			_acceptButton.interactable = selectedType != _currentAppKeyboardType;

			_acceptButton.image.color =
				selectedType != _currentAppKeyboardType
					? GameConstants.Colors.GREEN_COLOR
					: GameConstants.Colors.GREEN_INACTIVE_COLOR;

			foreach (var languageView in _keyboardTypesViews)
			{
				if (selectedType == languageView.ElementValue)
					languageView.Select();
				else
					languageView.Unselect();
			}
		}

		private void CallOnLanguageSelected()
		{
			if (_currentKeyboardType != null)
				OnKeyboardTypeSelected?.Invoke(_currentKeyboardType.Value);
		}

		private void OnDestroy()
		{
			OnDestroyed?.Invoke();
			_acceptButton.onClick.RemoveAllListeners();
			_closeAllButton.onClick.RemoveAllListeners();
			OnKeyboardTypeSelected = null;
			OnDestroyed = null;
		}
	}
}
