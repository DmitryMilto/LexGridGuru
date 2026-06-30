using System;
using Client.UI;
using DG.Tweening;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class LoseWindow : BaseWindowAnimatedPosAlpha
    {
        public enum CallbackType
        {
            Restart,
            Menu
        }

        [SerializeField] private CanvasGroup _contentCanvasGroup;

        [Header("Top Panel:")] [SerializeField]
        protected CurrenciesPanel _currenciesPanel;

        [SerializeField] private Button _menuButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private GameObject _buttonsSpace;
        
        public Button MenuButton => _menuButton;
        public Button RestartButton => _restartButton;
        public Button CloseButton => _closeButton;

        public event Action OnClose;

        public void Initialize(bool canRestart)
        {
            Prepare(canRestart);
        }

        protected virtual void Prepare(bool canRestart)
        {
            _restartButton.gameObject.SetActive(canRestart);
            _buttonsSpace.SetActive(canRestart);
        }

        public void BlockInput() => _contentCanvasGroup.blocksRaycasts = false;

        public void UnblockInput() => _contentCanvasGroup.blocksRaycasts = true;
        
        public override Sequence Close()
        {
            BlockInput();

            return base.Close(() =>
            {
                OnClose?.Invoke();
            });
        }

        public override void OnStartShow()
        {
            base.OnStartShow();
            _currenciesPanel.OnActivate();
        }

        public override void OnShowed()
        {
            base.OnShowed();

            UnblockInput();
        }

        public override void OnHided()
        {
            base.OnHided();
            _currenciesPanel.OnDeactivate();
        }
    }
}