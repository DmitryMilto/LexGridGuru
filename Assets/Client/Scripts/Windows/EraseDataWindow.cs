using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class EraseDataWindow : BaseWindowAnimatedPos
    {
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _deleteButton;

        private void Start()
        {
            _deleteButton.onClick.AddListener(OnClickDeleteButton);
            _cancelButton.onClick.AddListener(OnClickCancelButton);
        }

        private void OnClickDeleteButton()
        {
            _windowsManager.Replace<ConfirmEraseWindow>(this);
        }
    
        private void OnClickCancelButton()
        {
            _windowsManager.Replace<SettingsWindow>(this).Initialize();
        }

        protected override void OnCloseButtonClicked()
        {
            OnClickCancelButton();
        }
    }
}
