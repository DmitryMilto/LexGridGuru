using System;
using Client.Scripts.Windows.Popovers;
using ClientMigration.Scripts.UI.Elements.Leaderboard;
using DG.Tweening;
using Severex.Core.Tools.Extensions;
using UnityEngine;
using Button = UnityEngine.UI.Button;

namespace Client.UI.Elements.TopPanels
{
	public class MainTopPanel : MonoBehaviour, IAppearable
	{
		[SerializeField] private Button _noAdsButton;
		[SerializeField] private PlaceLeaderboardPanel _leaderboardPanel;
		[SerializeField] private LivesCurrencyPanel _livesCurrencyPanel;
		[SerializeField] private Button _statisticsButton;
		[SerializeField] private Button _settingsButton;
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private ForwardedWidgetsProxy _widgetForFront;
		
		public PlaceLeaderboardPanel LeaderboardPanel => _leaderboardPanel;

		public Button NoAdsButton => _noAdsButton;
		public Button StatisticsButton => _statisticsButton;
		public Button SettingsButton => _settingsButton;
		public event Action OnClick;

		public RectTransform RectTransform => transform as RectTransform;
		public CanvasGroup CanvasGroup => _canvasGroup;
		public LivesCurrencyPanel LivesCurrencyPanel => _livesCurrencyPanel;
		public ForwardedWidgetsProxy WidgetForFront => _widgetForFront;
		
		
		public Tween GetAppearTween(float duration, float delay = 0)
		{
			var sequence = DOTween.Sequence();

			sequence.Join(_canvasGroup.DOFade(1f, duration)
									  .SetDelay(delay));

			sequence.Join(RectTransform.DOAnchorPosY(0f, duration)
									   .SetDelay(delay));

			return sequence;
		}

		public void PrepareForAppearAnimation()
		{
			RectTransform.SetAnchorPositionY(200f);
			CanvasGroup.alpha = 0f;
		}

		private void Awake()
		{
			_statisticsButton.onClick.AddListener(() => OnClick?.Invoke());
			_settingsButton.onClick.AddListener(() => OnClick?.Invoke());
			_noAdsButton.onClick.AddListener(() => OnClick?.Invoke());
		}

		private void OnDestroy()
		{
			OnClick = null;
			_statisticsButton.onClick.RemoveAllListeners();
			_settingsButton.onClick.RemoveAllListeners();
			_noAdsButton.onClick.RemoveAllListeners();
		}
	}
}
