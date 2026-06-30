using System;
using System.Collections.Generic;
using Client;
using Client.Scripts.Animations;
using Client.Scripts.Data;
using Client.Scripts.Data.Leaderboard;
using Client.UI.Elements.TopPanels;
using ClientMigration.Scripts.UI.Elements.Leaderboard;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Screen = Severex.Core.Screen.Screen;

namespace ClientMigration.Scripts.UI.Windows
{
	public class LeaderboardWindow : BaseWindowAnimatedMultiple
	{
		public struct ViewParams
		{
			public long currentLevel;
			public bool wasStarted;
			public Dictionary<RankType, List<LeaderboardPlayerData>> leaderboardData;
			public RankType userRank;
			public int placeInRank;
			public bool IsSubscription;
		}

		[Header("Container")]
		[SerializeField] private HorizontalOrVerticalLayoutGroup _container;

		[Header("Button Top Panel")]
		[SerializeField] private Button _backButton;

		[SerializeField] private Button _adsButton;

		[SerializeField] private DefaultTopPanel _topPanel;
		[SerializeField] private List<PlaceLeaderboardList> _placeLeaderboardLists;

		[SerializeField] private GameObject _buttonsBackground;

		[SerializeField] private Button _getExpertPassButton;
		[SerializeField] private Button _playButton;

		[Header("text for button")]
		[SerializeField] private TextMeshProUGUI _playButtonText;

		[SerializeField] private TextMeshProUGUI _levelNumberText;

		[Header("Animation")]
		[SerializeField] private LeaderboardWindowAnimation _animation;

		[SerializeField] private ScrollRect _scrollRect;

		public Button BackButton => _backButton;
		public Button AdsButton => _adsButton;
		public Button GetExpertPassButton => _getExpertPassButton;
		public Button PlayButton => _playButton;
		public DefaultTopPanel TopPanel => _topPanel;

		public event Action OnChangeNameButtonClick;
		public event Action OnClosed;
		public event Action OnDestroyed;
		public event Action OnSystemBackButtonClick;

		private PlayerLeaderboardView _playerLeaderboardView;

		private void Awake()
		{
			var space = Screen.IsTablet() ? GameConstants.Constants.TABLET_SPACE : GameConstants.Constants.PHONE_SPACE;
			_container.padding = new RectOffset(space, space, 0, 0);
		}

		public void Initialize(ViewParams param)
		{
			_levelNumberText.text = string.Format(LockitKey.LEVEL_N.Translate(), param.currentLevel);
			_playButtonText.text = (param.wasStarted ? LockitKey.CONTINUE_BUT : LockitKey.START_BUT).Translate();
			_getExpertPassButton.gameObject.SetActive(!param.IsSubscription);

			InitLeaderboardLists(param.leaderboardData);

			var placeRang = GetPlaceRang(param.userRank);

			_playerLeaderboardView = _placeLeaderboardLists[placeRang].PlayerLeaderboardViews[param.placeInRank - 1];
		}

		public void ChangeButtonExpertPassState(bool isBuySubscription)
		{
			DDebug.Log(
				$"[LeaderboardWindow] OnChangeButtonExpertPass is called with isBuySubscription = {isBuySubscription}");

			if (_getExpertPassButton == null)
			{
				DDebug.Log($"[LeaderboardWindow] GetExpertPassButton is not assigned in {gameObject.name}");

				return;
			}

			_getExpertPassButton.gameObject.SetActive(!isBuySubscription);
		}

		public void UpdateView(string userName)
		{
			if (_playerLeaderboardView == null)
			{
				DDebug.Log($"[LeaderboardWindow] PlayerLeaderboardView is null in {gameObject.name}");

				return;
			}

			_playerLeaderboardView?.AnimateTextChangeAsync(userName, token: _canvas.GetCancellationTokenOnDestroy())
								  .Forget();
		}

		private void InitLeaderboardLists(Dictionary<RankType, List<LeaderboardPlayerData>> data)
		{
			foreach (var list in _placeLeaderboardLists)
			{
				if (!data.TryGetValue(list.Rank, out var info)) continue;
				list.OnChangeNameButtonClick += ChangeNameButtonClick;
				list.Initialize(info);
			}
		}

		private void ChangeNameButtonClick() => OnChangeNameButtonClick?.Invoke();

		public override Sequence Hide()
		{
			RemoveListenersAfterClose();

			var seq = DOTween.Sequence();

			if (_animation != null)
				seq.Append(_animation.Hide());

			seq.Insert(0.3f, base.Hide());

			return seq;
		}

		public override void OnShowed()
		{
			base.OnShowed();
			AfterAnimationAsync().Forget();
		}
		
		protected override void OnCloseButtonClicked()
		{
			if (OnSystemBackButtonClick == null)
			{
				base.OnCloseButtonClicked();
				return;
			}
			
			OnSystemBackButtonClick?.Invoke();
		}

		private async UniTask AfterAnimationAsync()
		{
			await _animation.Show().ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				_canvas.GetCancellationTokenOnDestroy());

			await MoveScrollToElementAsync();
		}

#region Scroll Animation

		private async UniTask MoveScrollToElementAsync()
		{
			await UniTask.NextFrame(cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			if (_playerLeaderboardView == null) return;

			var target = _playerLeaderboardView.RectTransform;

			if (!IsElementVisible(target))
			{
				var targetPos = GetScrollPositionForElement(target);
				targetPos = Mathf.Clamp01(targetPos);

				await _scrollRect.DOVerticalNormalizedPos(targetPos, 0.5f)
								 .SetEase(Ease.OutCubic)
								 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
									 _canvas.GetCancellationTokenOnDestroy());
			}

			await TargetPlayerBounceAsync();
		}

		private async UniTask TargetPlayerBounceAsync()
		{
			if (_playerLeaderboardView != null)
				await _playerLeaderboardView.AnimateTextBounce().ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
					_canvas.GetCancellationTokenOnDestroy());
		}

		private float GetScrollPositionForElement(RectTransform target)
		{
			var content = _scrollRect.content;
			var viewport = _scrollRect.viewport;

			var contentHeight = content.rect.height;
			var viewportHeight = viewport.rect.height;

			if (contentHeight <= viewportHeight)
				return 1f;

			var elementWorldPos = target.position.y;
			var contentTopWorldPos = content.position.y + contentHeight * content.pivot.y;
			var elementFromTop = contentTopWorldPos - elementWorldPos;

			var targetScrollPos = elementFromTop - viewportHeight / 2f + target.rect.height / 2f;

			var maxScroll = contentHeight - viewportHeight;
			var normalized = 1f - Mathf.Clamp01(targetScrollPos / maxScroll);

			return normalized;
		}

		private bool IsElementVisible(RectTransform target)
		{
			var viewport = _scrollRect.viewport;

			var viewportCorners = new Vector3[4];
			viewport.GetWorldCorners(viewportCorners);
			var viewportMin = viewportCorners[0].y;
			var viewportMax = viewportCorners[2].y;

			var targetCorners = new Vector3[4];
			target.GetWorldCorners(targetCorners);
			var targetMin = targetCorners[0].y;
			var targetMax = targetCorners[2].y;

			var isFullyVisible = targetMin >= viewportMin && targetMax <= viewportMax;

			DDebug.Log(
				$"[LeaderboardWindow] Element fully visible: {isFullyVisible}, Target: [{targetMin}, {targetMax}], Viewport: [{viewportMin}, {viewportMax}]");

			return isFullyVisible;
		}

		private int GetPlaceRang(RankType rank)
		{
			switch (rank)
			{
				case RankType.RangBronze:
					return 2;
				case RankType.RangSilver:
					return 1;
				case RankType.RangGold:
					return 0;
				default:
					return -1;
			}
		}

#endregion

#if RT_DEV && CHEATS
		public void ApplyButtonsState_Cheat(bool showAdsButton, bool showSubscriptionButton)
		{
			AdsButton?.gameObject.SetActive(showAdsButton);
			GetExpertPassButton?.gameObject.SetActive(showSubscriptionButton);
			_buttonsBackground?.SetActive(showAdsButton || showSubscriptionButton || PlayButton.gameObject.activeSelf);
		}
#endif

		private void RemoveListenersAfterClose()
		{
			OnClosed?.Invoke();

			foreach (var list in _placeLeaderboardLists)
			{
				list.OnChangeNameButtonClick -= ChangeNameButtonClick;
			}

			OnChangeNameButtonClick = null;
			OnClosed = null;
			OnSystemBackButtonClick = null;
		}

		private void OnDestroy()
		{
			OnDestroyed?.Invoke();
			OnDestroyed = null;
			RemoveListenersAfterClose();
		}
	}
}
