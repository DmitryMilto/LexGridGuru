using System.Collections.Generic;
using Client.UI.Elements.TopPanels;
using ClientMigration.Scripts.UI.Elements.Leaderboard;
using ClientMigration.Scripts.UI.Windows;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Animations
{
	[RequireComponent(typeof(LeaderboardWindow))]
	public class LeaderboardWindowAnimation : MonoBehaviour
	{
		[SerializeField] private Canvas _canvas;
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private DefaultTopPanel _topPanel;
		[SerializeField] private List<PlaceLeaderboardList> _placeLeaderboardLists;

		[SerializeField] private List<CanvasGroup> _buttons;

		[SerializeField] private VerticalLayoutGroup _layoutGroup;
		[SerializeField] private ContentSizeFitter _fitter;
		[SerializeField] private ScrollRect _scrollRect;

		// private float _panelDuration = 0.35f;
		private float _itemDuration = 0.5f;
		private float _buttonDuration = 0.2f;

		private float _stagger = 0.06f;

		private float _offScreenOffset = 500f;

		private Ease _moveEase = Ease.OutExpo;

		// private Vector2 _topPanelStartPos;
		private List<Vector2> _listTargetPositions = new();

		private void PreparateAnimation()
		{
			SetupStartPositions(false);
		}

		private void SetupStartPositions(bool visible)
		{
			for (var i = 0; i < _placeLeaderboardLists.Count; i++)
			{
				var list = _placeLeaderboardLists[i];
				list.CanvasGroup.DOKill();
				list.RectTransform.DOKill();
				list.CanvasGroup.alpha = visible ? 1 : 0;

				list.RectTransform.anchoredPosition = new Vector2(visible
														  ? 0
														  :  Vector2.right.x * _offScreenOffset, list.RectTransform.anchoredPosition.y);
			}

			foreach (var cg in _buttons)
			{
				cg.DOKill();
				cg.alpha = visible ? 1 : 0;
				cg.transform.localScale = visible ? Vector3.one : Vector3.zero;
			}
		}

		public Sequence Show()
		{
			var seq = DOTween.Sequence();

			seq.AppendCallback(PreparateAnimation);

			seq.AppendInterval(0.1f);

			for (var i = 0; i < _placeLeaderboardLists.Count; i++)
			{
				var item = _placeLeaderboardLists[i];
				item.CanvasGroup.DOKill();
				item.RectTransform.DOKill();

				seq.Insert(i * _stagger,
					item.CanvasGroup.DOFade(1, _itemDuration).SetEase(_moveEase));

				seq.Insert(i * _stagger,
					item.RectTransform.DOAnchorPosX(0, _itemDuration).SetEase(_moveEase));
			}

			for (var i = 0; i < _buttons.Count; i++)
			{
				_buttons[i].DOKill();

				seq.Insert(_stagger * (_placeLeaderboardLists.Count + i),
					AnimateButtonSequence(_buttons[i], true));
			}

			return seq;
		}

		public Sequence Hide()
		{
			var seq = DOTween.Sequence();

			// _topPanel.HideToTop(_panelDuration, _offScreenOffset);

			for (var i = 0; i < _placeLeaderboardLists.Count; i++)
			{
				var item = _placeLeaderboardLists[i];
				item.CanvasGroup.DOKill();
				item.RectTransform.DOKill();

				seq.Insert(i * _stagger,
					item.CanvasGroup.DOFade(0, _itemDuration).SetEase(_moveEase));

				seq.Insert(i * _stagger,
					item.RectTransform.DOAnchorPosX( - Vector2.right.x * _offScreenOffset,
							_itemDuration)
						.SetEase(_moveEase));
			}

			for (var i = 0; i < _buttons.Count; i++)
			{
				_buttons[i].DOKill();

				seq.Insert(_stagger * (_placeLeaderboardLists.Count + i),
					AnimateButtonSequence(_buttons[i], false));
			}

			return seq;
		}

		private Sequence AnimateButtonSequence(CanvasGroup cg, bool show)
		{
			var seq = DOTween.Sequence();
			cg.DOKill();

			if (show)
			{
				cg.transform.localScale = Vector3.zero;
				cg.alpha = 0;
				seq.Join(cg.transform.DOScale(1f, _buttonDuration).SetEase(_moveEase));
				seq.Join(cg.DOFade(1f, 0.1f).SetEase(_moveEase));
			}
			else
			{
				seq.Join(cg.transform.DOScale(0f, _buttonDuration).SetEase(_moveEase));
				seq.Join(cg.DOFade(0f, 0.1f).SetEase(_moveEase));
			}

			return seq;
		}
	}
}
