using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Leaderboard
{
	public class PlaceLeaderboardPanel : MonoBehaviour
	{
		public struct ViewData
		{
			public bool IsAnimated;
			public int TargetScore;
			public int TargetPlace;

			public int LastScore;
			public int LastPlace;
		}

		[SerializeField] private Button _button;
		[SerializeField] private Image _placeIcon;
		[SerializeField] private TextMeshProUGUI _scoreText;

		[SerializeField] private CanvasGroup _placeCanvasGroup;
		[SerializeField] private Sprite[] _placesIcons;

		public Button LeaderboardButton => _button;
		private ViewData _viewData;
		[SerializeField] private float animDuration = 0.6f;
		[SerializeField] private float moveOffset = 30f;

		public void Initialize(ViewData view)
		{
			_viewData = view;

			var place = view.IsAnimated ? view.LastPlace : view.TargetPlace;
			var score = view.IsAnimated ? view.LastScore : view.TargetScore;

			_placeIcon.sprite = _placesIcons[place];

			_scoreText.gameObject.SetActive(score != 0);
			_scoreText.text = score != 0 ? score.ToString() : string.Empty;
		}

		public async UniTask ShowAsync()
		{
			if (!_viewData.IsAnimated)
			{
				DDebug.Log($"[PlaceLeaderboardPanel] ShowAsync: No animation needed");

				return;
			}

			if (!_scoreText.gameObject.activeSelf) _scoreText.gameObject.SetActive(true);
			var textChanged = _viewData.LastScore != _viewData.TargetScore;
			var imageChanged = _viewData.LastPlace != _viewData.TargetPlace;

			var countTask = textChanged && imageChanged ? 2 : 1;
			var tasks = new List<UniTask>(countTask);

			if (textChanged)
			{
				DDebug.Log($"[PlaceLeaderboardPanel] ShowAsync: Text changed");
				tasks.Add(AnimateTextAsync());
			}

			if (imageChanged)
			{
				DDebug.Log($"[PlaceLeaderboardPanel] ShowAsync: Image changed");
				tasks.Add(AnimateImageWithText());
			}

			// Ждём окончания всех анимаций
			await UniTask.WhenAll(tasks);
			_viewData.IsAnimated = false;
		}

		private async UniTask AnimateTextAsync()
		{
			var newValue = _viewData.TargetScore.ToString();

			var seq = DOTween.Sequence();

			seq.Append(_scoreText.rectTransform
								 .DOAnchorPosY(moveOffset, animDuration).SetRelative().SetEase(Ease.InQuad));

			seq.Join(_scoreText.DOFade(0, animDuration));

			await seq.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, this.GetCancellationTokenOnDestroy());

			_scoreText.text = newValue;

			_scoreText.rectTransform.anchoredPosition =
				new Vector2(_scoreText.rectTransform.anchoredPosition.x, -moveOffset);

			var seq2 = DOTween.Sequence();

			seq2.Append(_scoreText.rectTransform
								  .DOAnchorPosY(0, animDuration).SetRelative().SetEase(Ease.OutQuad));

			seq2.Join(_scoreText.DOFade(1, animDuration));

			await seq2.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, this.GetCancellationTokenOnDestroy());
		}

		private async UniTask AnimateImageWithText()
		{
			var newSprite = _placesIcons[_viewData.TargetPlace];
			var imgRect = _placeIcon.rectTransform;

			// Анимация ухода
			var seq = DOTween.Sequence();
			seq.Append(imgRect.DOAnchorPosY(moveOffset, animDuration).SetRelative().SetEase(Ease.InQuad));
			seq.Join(_placeCanvasGroup.DOFade(0, animDuration));

			await seq.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, this.GetCancellationTokenOnDestroy());

			// Замена данных
			_placeIcon.sprite = newSprite;

			// Анимация появления
			var seq2 = DOTween.Sequence();
			seq2.Append(imgRect.DOAnchorPosY(0, animDuration).SetRelative().SetEase(Ease.OutQuad));
			seq2.Join(_placeCanvasGroup.DOFade(1, animDuration));

			await seq2.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, this.GetCancellationTokenOnDestroy());
		}

		private void OnDestroy()
		{
			_button?.onClick.RemoveAllListeners();
		}
	}
}
