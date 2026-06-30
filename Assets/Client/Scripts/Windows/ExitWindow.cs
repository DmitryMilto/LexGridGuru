using System;
using Client.Scripts.Analytics.Services;
using Client.UI;
using Severex.Localizations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
    public class ExitWindow : BaseWindowAnimatedPosAlpha
	{
		[Inject] private WindowsAnalyticsService _windowsAnalyticsService;
		
        [SerializeField] private TextMeshProUGUI _titleTMP;
        [SerializeField] private TextMeshProUGUI _exitButtonTMP;
        [SerializeField] private Button _exitButton;
        [SerializeField] private Button _cancelButton;

        private Action _onExit;
        private Action _onCancel;
		private ExitType _exitType;

		public enum ExitType
        {
            App,
            Game
        }

        private void Start()
        {
            _exitButton.onClick.AddListener(OnClickExit);
            _cancelButton.onClick.AddListener(CancelButtonClicked);
        }

        public void Initialize(ExitType exitType, Action onExit, Action onCancel)
		{
			_exitType = exitType;
            _onExit = onExit;
            _onCancel = onCancel;

			if (exitType == ExitType.App)
				_windowsAnalyticsService.SendQuitAppWindowOpen();
			else
				_windowsAnalyticsService.SendExitGameWindowOpen();
            
            switch (exitType)
            {
                case ExitType.App:
					ExitApp();
                    break;
                case ExitType.Game:
					ExitGame();
                    break;
            }
        }

		protected virtual void ExitApp()
		{
			_titleTMP.text = LockitKey.EXIT_APP_TITLE.Translate();
			_exitButtonTMP.text = LockitKey.EXIT_YES_APP.Translate();
		}

		protected virtual void ExitGame()
		{
			_titleTMP.text = LockitKey.EXIT_GAME_TITLE.Translate();
			_exitButtonTMP.text = LockitKey.EXIT_YES_GAME.Translate();
		}

        protected override void OnCloseButtonClicked()
        {
			if (_exitType == ExitType.App)
				_windowsAnalyticsService.SendQuitAppWindowAction("close");
			else
				_windowsAnalyticsService.SendExitGameWindowAction("close");
            Close(_onCancel);
        }
		
		protected virtual void CancelButtonClicked()
		{
			if (_exitType == ExitType.App)
				_windowsAnalyticsService.SendQuitAppWindowAction("no");
			else
				_windowsAnalyticsService.SendExitGameWindowAction("no");
			Close(_onCancel);
		}
		
        private void OnClickExit()
        {
			if (_exitType == ExitType.App)
				_windowsAnalyticsService.SendQuitAppWindowAction("yes");
			else
				_windowsAnalyticsService.SendExitGameWindowAction("yes");
            Close();
            _onExit?.Invoke();
        }

        public override void OnStartShow()
        {
            base.OnStartShow();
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
        }

        #region EscapeButton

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
            if (!Input.GetKeyUp(KeyCode.Escape)) return;
            if (!_windowsManager.IsTopWindow(this)) return;

            OnCloseButtonClicked();
        }

#endif

        #endregion
    }
}