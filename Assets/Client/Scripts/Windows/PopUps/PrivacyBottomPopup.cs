using System;
using DG.Tweening;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
    internal class PrivacyBottomPopup : BaseWindowAnimatedPos
    {
        [SerializeField] private Button _privacyPolicyButton;
        [SerializeField] private Button _termsOfUseButton;
        [SerializeField] private Button _privacyPreferencesButton;
        [SerializeField] private Button _deleteAccountButton;
        [SerializeField] private Button _backButton;
        public event Action OnClose;

        public Button PrivacyPolicyButton => _privacyPolicyButton;
        public Button TermsOfUseButton => _termsOfUseButton;
        public Button DeleteAccountButton => _deleteAccountButton;
		public Button PrivacyPreferencesButton => _privacyPreferencesButton;
        public Button CloseButton => _closeButton;
        public Button BackButton => _backButton;

        public override Sequence Close()
        {
            OnClose?.Invoke();
            return base.Close();
        }
    }
}