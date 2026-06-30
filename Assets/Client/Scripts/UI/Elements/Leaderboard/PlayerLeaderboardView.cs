using System;
using System.Threading;
using Client.Scripts.Data.Leaderboard;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Leaderboard
{
	public class PlayerLeaderboardView : MonoBehaviour
	{
		private const string TAG_KEY = "you";
		[Header("Player Info")]
		[SerializeField] private TMP_Text _playerName;

		[SerializeField] private TMP_Text _playerTag;

		[SerializeField] private Image _editNameImage;
		[SerializeField] private Image _lineImage;

		[Header("Score Info")]
		[SerializeField] private TMP_Text _playerScore;

		[Header("Others")]
		[SerializeField] private Button _editNameButton;

		[SerializeField] private RectTransform _containerText;

		[SerializeField] private CanvasGroup _canvasGroup;
		public Button EditNameButton => _editNameButton;
		public RectTransform RectTransform => this.transform as RectTransform;

		private int _place;
		private string _name;

		public void Init(LeaderboardPlayerData leaderboardPlayerData, Color color)
		{
			_place = leaderboardPlayerData.Place;
			_name = $"{_place}. {leaderboardPlayerData.PlayerName}";

			_playerName.color = color;
			_playerScore.color = color;
			_playerTag.color = color;

			_playerScore.text = leaderboardPlayerData.PlayerScore.ToString();

			_editNameButton.interactable = !leaderboardPlayerData.IsBot;
			_editNameImage.gameObject.SetActive(!leaderboardPlayerData.IsBot);
			_playerTag.gameObject.SetActive(!leaderboardPlayerData.IsBot);
			_playerName.text = _name;

			if (!leaderboardPlayerData.IsBot)
				_playerTag.text = $"({LockitKey.YOU.Translate()})";
		}

		public void SetEnableLine(bool isEnable)
		{
			_lineImage.gameObject.SetActive(!isEnable);
		}

#region Animations

		public Sequence AnimateTextBounce(float duration = 0.4f)
		{
			var seq = DOTween.Sequence();

			seq.Append(transform.DOScale(1.05f, duration).SetEase(Ease.OutBack));
			seq.Append(transform.DOScale(1f, duration).SetEase(Ease.InOutQuad));

			return seq;
		}

		public async UniTask AnimateTextChangeAsync(string newValue, float duration = 0.2f,
													CancellationToken token = default)
		{
			token.ThrowIfCancellationRequested();

			try
			{
				await UniTask.Delay(TimeSpan.FromSeconds(0.3f), cancellationToken: token);

				await DOTween.Sequence()
							 .Append(_canvasGroup.DOFade(0, duration).SetEase(Ease.OutExpo))
							 .Join(transform.DOScale(0.2f, duration).SetEase(Ease.InExpo))
							 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

				_playerName.text = $"{_place}. {newValue}";

				await DOTween.Sequence()
							 .Append(_canvasGroup.DOFade(1, duration).SetEase(Ease.OutExpo))
							 .Join(transform.DOScale(1f, duration).SetEase(Ease.OutExpo))
							 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			}
			catch (OperationCanceledException)
			{
				_playerName.text = newValue;
				_canvasGroup.alpha = 1;
				transform.localScale = Vector3.one;
			}
		}

#endregion
	}
}
