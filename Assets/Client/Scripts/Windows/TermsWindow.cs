using System;
using Severex.Analytics;
using Severex.Core.Tools.TMPro;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class TermsWindow : BaseWindowAnimatedPosAlpha
    {
        [SerializeField] private Button _acceptButton;
        [SerializeField] private TMProLinker _rules;

        private Action<bool> _onClose;

        private void Awake()
        {
            _closeButton?.onClick.AddListener(OnCloseClick);
            _acceptButton?.onClick.AddListener(OnAcceptButtonClick);

            _rules.OnLink += OpenLink;
        }

        private void OnDestroy()
        {
            _acceptButton?.onClick.RemoveListener(OnAcceptButtonClick);
            _closeButton?.onClick.RemoveListener(OnCloseClick);
            
            _rules.OnLink -= OpenLink;
        }

        public void Initialize(Action<bool> onClose)
        {
            _onClose = onClose;
        }



        private void OnAcceptButtonClick()
        {
            _onClose?.Invoke(true);
            Close();
        }

        private void OnCloseClick()
        {
            _onClose?.Invoke(false);
            Close();
        }

        private void OpenLink(string id)
        {
			AnalyticsManager.TermsAndPrivacyAction("read");
            switch (id)
            {
                case "terms":
                    Application.OpenURL(GameConstants.TermsUrl);
                    break;
                case "privacy":
                    Application.OpenURL(GameConstants.PrivacyUrl);
                    break;
            }
        }
    }
}
