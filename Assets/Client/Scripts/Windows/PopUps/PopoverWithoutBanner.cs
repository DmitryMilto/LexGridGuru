using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class PopoverWithoutBanner : BaseWindowAnimatedMultiple
	{
		[Header("Button")]
		[SerializeField] private Button _yesButton;
		[SerializeField] private Button _noButton;

		[Header("TMP Texts")]
		[SerializeField] private TextMeshProUGUI _titleText;

		[SerializeField] private TextMeshProUGUI _descriptionText;
		[SerializeField] private TextMeshProUGUI _yesButtonText;
		[SerializeField] private TextMeshProUGUI _noButtonText;

		public void Start()
		{
			_yesButton?.onClick.AddListener(OnCloseButtonClicked);
			_noButton?.onClick.AddListener(OnCloseButtonClicked);
			// _titleText.text = LockitKey.RACING_CHALLENGE_POPUP_TITLE.Translate();
			// _descriptionText.text = string.Format(LockitKey.RACING_CHALLENGE_POPUP_DESC.Translate(), 20);
			// _yesButtonText.text = LockitKey.RACING_CHALLENGE_POPUP_JOIN.Translate();
			// _noButtonText.text = LockitKey.RACING_CHALLENGE_END_POPUP_TITLE.Translate();
		}

		private void OnDestroy()
		{
			_yesButton?.onClick.RemoveAllListeners();
			_noButton?.onClick.RemoveAllListeners();
		}
	}
}
