using System;
using System.Collections.Generic;
using Client.Scripts.Data.Leaderboard;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Leaderboard
{
	[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
	public class PlaceLeaderboardList : MonoBehaviour
	{
		private readonly Color32 _colorUser = new Color32(72, 101, 132, 255);

		[Header("Settings Ranks")]
		[SerializeField] private RankType _rank;

		[SerializeField] private Color _color;

		[Header("Views")]
		[SerializeField] private List<PlayerLeaderboardView> _playerLeaderboardViews;

		[SerializeField] private NobodyLeaderboardView _emptyStateView;

		[Header("Components")]
		[SerializeField] private CanvasGroup _canvasGroup;

		[SerializeField] private RectTransform _rectTransform;

		[SerializeField] private Image _medalIcon;

		[SerializeField] private RectTransform _content;

		public RankType Rank => _rank;
		public List<PlayerLeaderboardView> PlayerLeaderboardViews => _playerLeaderboardViews;
		public RectTransform RectTransform => _rectTransform;
		public RectTransform Content => _content;
		public CanvasGroup CanvasGroup => _canvasGroup;
		public event Action OnChangeNameButtonClick;

		public void Initialize(List<LeaderboardPlayerData> data)
		{
			ClearPlayerViews();

			if (data == null || data.Count == 0)
			{
				if (_emptyStateView == null)
					return;

				_emptyStateView.gameObject.SetActive(true);
				_emptyStateView.Title.color = _color;

				return;
			}

			var count = Mathf.Min(_playerLeaderboardViews.Count, data.Count);

			for (var i = 0; i < _playerLeaderboardViews.Count; i++)
			{
				var view = _playerLeaderboardViews[i];
				view.EditNameButton.onClick.RemoveListener(HandleChangeNameButtonClick);

				if (i < count)
				{
					view.gameObject.SetActive(true);
					view.EditNameButton.onClick.AddListener(HandleChangeNameButtonClick);
					view.Init(data[i], !data[i].IsBot ? _colorUser : _color);
					view.SetEnableLine(i == count - 1);
				}
				else
				{
					view.gameObject.SetActive(false);
				}
			}
		}
		
		private void ClearPlayerViews()
		{
			foreach (var view in _playerLeaderboardViews)
			{
				view.EditNameButton.onClick.RemoveListener(HandleChangeNameButtonClick);
			}
		}

		public void OnDestroy()
		{
			ClearPlayerViews();
			OnChangeNameButtonClick = null;
		}

		private void HandleChangeNameButtonClick() => OnChangeNameButtonClick?.Invoke();
	}
}
