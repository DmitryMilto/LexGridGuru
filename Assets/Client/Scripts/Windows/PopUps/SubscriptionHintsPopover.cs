using System;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class SubscriptionHintsPopover : BaseWindowAnimatedMultiple
	{
		[SerializeField] private TextMeshProUGUI _hintsCountText;
		[SerializeField] private TextMeshProUGUI _descriptionText;
		[SerializeField] private TextMeshProUGUI _countHintsText;

		[SerializeField] private Button _claimRewardButton;
		public event Action OnClaimReward;

		public void Initialize(int countHints)
		{
			var format = countHints > 1
							 ? countHints > 2 
								   ? LockitKey.PLUS_HINT_COUNT_2 : LockitKey.PLUS_HINT_COUNT_1
							 : LockitKey.PLUS_HINT_COUNT;

			_hintsCountText.text = string.Format(format.Translate(), countHints);
			_descriptionText.text = string.Format(LockitKey.DAILY_HINTS.Translate(), countHints);

			_countHintsText.text = $"+{countHints}";
		}

		private void Start()
		{
			_claimRewardButton.onClick.AddListener(ClaimReward);
		}

		private void ClaimReward()
		{
			OnClaimReward?.Invoke();
			OnCloseButtonClicked();
		}

		private void OnDestroy()
		{
			OnClaimReward = null;
			_claimRewardButton.onClick.RemoveAllListeners();
		}
	}
}
