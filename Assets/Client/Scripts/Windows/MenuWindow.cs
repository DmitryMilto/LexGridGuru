using System;
using Client.Scripts.Routing;
using Client.Scripts.UI.Elements.Themes;
using Client.UI.Elements.TopPanels;
using ClientMigration.Scripts.UI.Elements;
using ClientMigration.Scripts.UI.Elements.Themes;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.UI.Elements.Tooltip;
using Severex.Core.UI.Elements.Tooltip.Data;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Screen = Severex.Core.Screen.Screen;

namespace Client.Windows
{
	public class MenuWindow : BaseWindowAnimatedMultiple
	{
		private const int DELAY_FOR_SHOW_POPUPS = 1000;

        // @formatter:off
        [SerializeField] private CanvasGroup _contentCanvasGroup;
        [SerializeField] private MainTopPanel _mainTopPanel;
		[SerializeField] private ThemeEntryPointView _themeEntryPointView;
		[SerializeField] private CounterAnimation _counterText;
		
		[SerializeField] private AnimatedButton _noAdsButton;
		[SerializeField] private AnimatedButton _freeGiftButton;
		[SerializeField] private AnimatedButton _shopButton;
        [SerializeField] private AnimatedButton _playButton;
		
		[SerializeField] private TMP_Text _playButtonText;
		[SerializeField] private TMP_Text _levelNumberText;
		[SerializeField] private MenuTooltip _menuTooltipPrefab;
		
		[Header("Container")]
		[SerializeField] private LayoutGroup _mainContainer;
		// @formatter:on
		public MainTopPanel MainTopPanel => _mainTopPanel;
		public CanvasGroup ContentCanvasGroup => _contentCanvasGroup;
		public Button PlayButton => _playButton;
		public Button ShopButton => _shopButton;
		public AnimatedButton NoAdsButton => _noAdsButton;
		public AnimatedButton FreeGiftButton => _freeGiftButton;
		
		public event Action OnStartShowing;
		public event Action OnOpened;

		public event Action OnHidden;
		
		public event Action OnPlayClickSound;

		public ThemeEntryPointView ThemeEntryPointView => _themeEntryPointView;

		private MenuTooltip _menuTooltip;

		public void Initialize(MenuWindowViewData currentThemeViewData, long currentLevel, bool wasStarted = false)
		{
			_themeEntryPointView.Initialize(currentThemeViewData.MenuThemeViewData);

			_counterText.SetCounterText(currentThemeViewData.MenuThemeViewData.LastCompletedLevelIndex.ToString(),
				currentThemeViewData.MenuThemeViewData.CountOfLevels);

			_levelNumberText.text = string.Format(LockitKey.LEVEL_N.Translate(), currentLevel);
			_playButtonText.text = (wasStarted ? LockitKey.CONTINUE_BUT : LockitKey.START_BUT).Translate();

			// if(currentThemeViewData.DailyGoalsEnabled) _dailyGoalsView.gameObject.SetActive(true);

			_mainContainer.padding.left = Screen.IsTablet() ? GameConstants.Constants.TABLET_SPACE : GameConstants.Constants.PHONE_SPACE;
			_mainContainer.padding.right = Screen.IsTablet() ? GameConstants.Constants.TABLET_SPACE : GameConstants.Constants.PHONE_SPACE;;
		}
		
		public void ShowTooltip(KitTooltipDynamicData<KitTooltipLocalizedTextContent> data)
		{
			if (_menuTooltip == null) InstantiateKitTooltip();
			_menuTooltip.ShowAsync(data, _canvas.GetCancellationTokenOnDestroy()).Forget();
			_menuTooltip.InitClose();
		}

		public void HideTooltip() => _menuTooltip?.gameObject.SetActive(false);

		private void InstantiateKitTooltip()
		{
			_menuTooltip = Instantiate(_menuTooltipPrefab, transform);

			if (_menuTooltip != null)
				_menuTooltip.OnPlayClickSound += CallOnPlayClickSound;
		}
		
		private void CallOnPlayClickSound() => OnPlayClickSound?.Invoke();

		public override Sequence Show()
		{
			PrepareAnimation();
			var sequence = base.Show();
			OnStartShowing?.Invoke();
			var delay = 0.1f;
			var topPanelSequence = _mainTopPanel.GetAppearTween(0.4f);
			var themeEntryPointSequence = _themeEntryPointView.GetAppearTween(0.5f, delay);

			var noAdsButtonSequence = _noAdsButton.GetAppearTween(0.5f, delay);
			var freeGiftButtonSequence = _freeGiftButton.GetAppearTween(0.5f, delay);
			var shopButtonSequence = _shopButton.GetAppearTween(0.5f, delay);
			var playButtonSequence = _playButton.GetAppearTween(0.5f, delay);

			sequence.Join(topPanelSequence);
			sequence.Join(themeEntryPointSequence);
			sequence.Join(noAdsButtonSequence);
			sequence.Join(freeGiftButtonSequence);
			sequence.Join(shopButtonSequence);
			sequence.Join(playButtonSequence);

			sequence.AppendCallback(() => _mainTopPanel.LeaderboardPanel.ShowAsync().Forget());

			sequence.onComplete += CallOnOpened;

			void CallOnOpened()
			{
				if (sequence != null) sequence.onComplete -= CallOnOpened;
				OnOpened?.Invoke();
			}

			return sequence;
		}

		private void PrepareAnimation()
		{
			_mainTopPanel?.PrepareForAppearAnimation();
			_themeEntryPointView?.PrepareForAppearAnimation();
			_noAdsButton?.PrepareForAppearAnimation();
			_freeGiftButton?.PrepareForAppearAnimation();
			_shopButton?.PrepareForAppearAnimation();
			_playButton?.PrepareForAppearAnimation();
		}

		public override Sequence Hide()
		{
			var sequence = DOTween.Sequence();
			sequence.Join(base.Hide());

			return sequence;
		}

		public override void OnShowed()
		{
			base.OnShowed();
			SubscribeEscapeButton();
		}

		public override void OnStartHide()
		{
			base.OnStartHide();
			UnsubscribeEscapeButton();
		}

		public override void OnHided()
		{
			base.OnHided();
			OnHidden?.Invoke();
		}

		protected override void OnCloseButtonClicked()
		{
			UnsubscribeEscapeButton();

			_windowsManager.Open<ExitWindow>()
						   .Initialize(ExitWindow.ExitType.App, QuitApp, SubscribeEscapeButton);
		}

		private void QuitApp()
		{
			OnceOnScene.EventSystem.enabled = false;
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
		}

		private void SubscribeEscapeButton()
		{
#if UNITY_EDITOR || UNITY_ANDROID
			if (BackButtonEnabled)
			{
				MainTimer.OnTick += EscapeButtonWaiter;
			}
#endif
		}

		private void UnsubscribeEscapeButton()
		{
#if UNITY_EDITOR || UNITY_ANDROID
			if (BackButtonEnabled)
			{
				MainTimer.OnTick -= EscapeButtonWaiter;
			}
#endif
		}

#if UNITY_EDITOR || UNITY_ANDROID

		private void EscapeButtonWaiter()
		{
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				if (_windowsManager.IsOpenedAny(WindowLayersEnum.Popup) ||
					_windowsManager.IsOpenedAny(WindowLayersEnum.Popover)) return;

				OnCloseButtonClicked();
			}
		}

#endif
	}
}
