using System;
using Client.Scripts.Analytics.Services;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Scripts.Game
{
	public class StartGamePopup : BaseWindowAnimatedMultiple
	{
		[Inject] private WindowsAnalyticsService _windowsAnalyticsService;
		private const string KEY_CONTINUE = "continue_but";
		private const string KEY_NEW_GAME = "start_but";
		private const string KEY_LEVEL = "level_n";

		private const string KEY_DESCRIPTION_NEW = "start_game_text";
		private const string KEY_DESCRIPTION_CONTINUE = "continue_game_text";

		[Header("Text")]
		[SerializeField] private TextMeshProUGUI _titleText;

		[SerializeField] private TextMeshProUGUI _levelText;
		[SerializeField] private TextMeshProUGUI _newGameText;
		[SerializeField] private TextMeshProUGUI _descriptionText;

		[SerializeField] private Button _startGameButton;
		[SerializeField] private Button _exitButton;
		private bool _hasProgress;

		public Button StartGameButton => _startGameButton;

		public void Initialize(long level, bool hasProgress)
		{
			_hasProgress = hasProgress;
			_levelText.text = string.Format(KEY_LEVEL.Translate(), level);
			_titleText.text = hasProgress ? KEY_CONTINUE.Translate() : KEY_NEW_GAME.Translate();
			_newGameText.text = hasProgress ? KEY_CONTINUE.Translate() : KEY_NEW_GAME.Translate();

			_descriptionText.text =
				hasProgress ? KEY_DESCRIPTION_CONTINUE.Translate() : KEY_DESCRIPTION_NEW.Translate();

			_windowsAnalyticsService.SendStartGamePopupOpen(hasProgress ? "continue" : "start");
			_startGameButton.onClick.AddListener(SendStartPopupAction);
		}

		private void SendStartPopupAction() =>
			_windowsAnalyticsService.SendStartGamePopupAction(_hasProgress ? "continue" : "start", "start");

		private void CancelButtonClicked()
		{
			_windowsAnalyticsService.SendStartGamePopupAction(_hasProgress ? "continue" : "start", "cancel");
			Close();
		}

		private void Awake()
		{
			_exitButton.onClick.AddListener(CancelButtonClicked);
		}

		protected override void OnCloseButtonClicked()
		{
			_windowsAnalyticsService.SendStartGamePopupAction(_hasProgress ? "continue" : "start", "close");
			base.OnCloseButtonClicked();
		}

		private void OnDestroy()
		{
			_startGameButton.onClick.RemoveAllListeners();
			_exitButton.onClick.RemoveAllListeners();
		}
	}
}
