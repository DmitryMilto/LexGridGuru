using Client.Windows;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class DeleteAccountBottomPopup : ConfirmEraseWindow
	{
		[SerializeField] private TMP_Text _titleText;
		[SerializeField] private TMP_Text _descriptionText;

		[SerializeField] private Button _confirmDeleteButton;

		public Button CancelButton => _cancelButton;
		public Button ConfirmDeleteButton => _confirmDeleteButton;

		protected override void Start()
		{
			_deleteButton.onClick.AddListener(ChangePopupTexts);
		}

		private void ChangePopupTexts()
		{
			_titleText.text = LockitKey.DELETE_DATA_CONFIRM_TITLE.Translate();
			_descriptionText.text = LockitKey.DELETE_DATA_CONFIRM_TEXT.Translate();
			_deleteButton.gameObject.SetActive(false);
			_confirmDeleteButton.gameObject.SetActive(true);
		}

		private void OnDestroy()
		{
			_cancelButton.onClick.RemoveAllListeners();
			_deleteButton.onClick.RemoveAllListeners();
		}
	}
}
