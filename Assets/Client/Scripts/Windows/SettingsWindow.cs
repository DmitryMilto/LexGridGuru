using System;
using Client.UI;
using ClientMigration.Scripts.UI.Elements.Settings;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.VContainer;
using Severex.Core.Windows;
using Severex.Tabs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
	public class SettingsWindow : BaseWindowAnimatedPos, IAutoInjectable
	{
        // @formatter:off
        [Header("Back butttons panel")] 
        
        [SerializeField] private GameObject _backToPanel;
		[SerializeField] private GameObject _backToPanelSpace;
        [SerializeField] private RestartLevelButtonView _restartLevelButton;
        [SerializeField] private Button _backToMenuButton;

        [Header("Sounds and Vibration")] 
        
        [SerializeField] private GameObject _soundsPanel;
        [SerializeField] private SwitchToggle _soundsToggle;
        [SerializeField] private SwitchToggle _vibrationToggle;

        [Header("Language and Font")]
        
		[SerializeField] private GameObject _oneHandElement;
		[SerializeField] private SwitchToggle _oneHandToggle; 
		[SerializeField] private GameObject _highlightCellsElement;
		[SerializeField] private SwitchToggle _highlightCellsToggle;
        [SerializeField] private GameObject _languagePanel;
        [SerializeField] private Button _fontSizeButton;
		[SerializeField] private TMP_Text _fontSizeText;
		[SerializeField] private Button _changeKeyboardTypeButton;
		[SerializeField] private TMP_Text _changeKeyboardTypeText;
        [SerializeField] private Button _levelsLanguageButton;
		[SerializeField] private Button _howToPlayButton;

        [Header("Common buttons")] 
        
        [SerializeField] private GameObject _commonButtonsPanel;
        [SerializeField] private Button _shopButton;
        [SerializeField] private Button _restoreButton;
        [SerializeField] private Button _privacyButton;
        [SerializeField] private Button _supportButton;
        [SerializeField] private ScrollRect _scrollRect;
		// @formatter:on

		private Action _onClose;
		public event Action Destroyed;
		
		// u can add panel component for each panel if u have time
		public GameObject BackToPanel => _backToPanel;
		public GameObject BackToPanelSpace => _backToPanelSpace;
		public RestartLevelButtonView RestartLevelButton => _restartLevelButton;
		public Button BackToMenuButton => _backToMenuButton;

		public SwitchToggle SoundsToggle => _soundsToggle;
		public SwitchToggle VibrationToggle => _vibrationToggle;

		public GameObject OneHandElement => _oneHandElement;
		public SwitchToggle OneHandToggle => _oneHandToggle;
		public GameObject HighlightCellsElement => _highlightCellsElement;
		public SwitchToggle HighlightCellsToggle => _highlightCellsToggle;
		public Button FontSizeButton => _fontSizeButton;
		public Button LevelsLanguageButton => _levelsLanguageButton;
		public Button HowToPlayButton => _howToPlayButton;

		public Button ShopButton => _shopButton;
		public Button RestoreButton => _restoreButton;
		public Button PrivacyButton => _privacyButton;
		public Button SupportButton => _supportButton;
		public Button ChangeKeyboardTypeButton => _changeKeyboardTypeButton;
		public TMP_Text FontText => _fontSizeText;
		public TMP_Text KeyboardTypeText => _changeKeyboardTypeText;

		private void Start()
		{
#if UNITY_IOS
        _restoreButton.gameObject.SetActive(true);
#endif
		}

		public void Initialize(Action onClose = null)
		{
#if UNITY_IOS
        _restoreButton.gameObject.SetActive(true);
#endif
			_onClose = onClose;
		}

		public override Sequence Close()
		{
			return base.Close(() =>
			{
				_onClose?.Invoke();
				_onClose = null;
			});
		}

		public void SetHideAnimation(Side side) => _hideSide = side;
		public void SetShowSide(Side side) => _showSide = side;

		private void OnDestroy()
		{
			_restartLevelButton?.Button.onClick.RemoveAllListeners();
			_backToMenuButton?.onClick.RemoveAllListeners();
			_highlightCellsToggle?.Toggle?.onValueChanged.RemoveAllListeners();
			_oneHandToggle?.Toggle?.onValueChanged.RemoveAllListeners();
			_fontSizeButton.onClick.RemoveAllListeners();
			_changeKeyboardTypeButton.onClick.RemoveAllListeners();
			_levelsLanguageButton.onClick.RemoveAllListeners();
			_shopButton.onClick.RemoveAllListeners();
			_restoreButton.onClick.RemoveAllListeners();
			_privacyButton.onClick.RemoveAllListeners();
			_supportButton.onClick.RemoveAllListeners();

			Destroyed?.Invoke();
			Destroyed = null;
		}

		public override void OnShowed()
		{
			base.OnShowed();
			SetScrollState().Forget();
		}

		public override void OnStartHide()
		{
			base.OnStartHide();
		}

		private async UniTask SetScrollState()
		{
			await UniTask.NextFrame(this.GetCancellationTokenOnDestroy());
			var contentFits = _scrollRect.content.rect.height <= ((RectTransform)_scrollRect.transform).rect.height;

			if (contentFits)
			{
				_scrollRect.enabled = false;
				_scrollRect.content.anchoredPosition = Vector2.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.transform as RectTransform);
			}
		}
	}
}
