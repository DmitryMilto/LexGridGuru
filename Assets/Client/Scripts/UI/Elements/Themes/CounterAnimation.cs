using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Client.Scripts.UI.Elements.Themes
{
	public class CounterAnimation : MonoBehaviour
	{
		[SerializeField] private TMP_Text _fakeTextForSize;
		[SerializeField] private TMP_Text _rightCounterText;
		[SerializeField] private TMP_Text _currentCounterText;

		[SerializeField] private TMP_Text _topTextForAnimation;

		private Sequence _sequence;

		public void SetCounterText(string text)
		{
			_currentCounterText.text = text;
		}

		public void SetCounterText(string text, int countOfLevels)
		{
			_fakeTextForSize.text = _currentCounterText.text = text;
			_rightCounterText.text = $"/{countOfLevels}";
		}

		public Sequence PlayAnimation(int newCounterValue)
		{
			const float duration = 0.35f;
			var newCounterValueText = newCounterValue.ToString();
			if (_topTextForAnimation) _topTextForAnimation.text = newCounterValueText;

			_sequence = DOTween.Sequence().Pause();

			_sequence
				.Join(_topTextForAnimation?.transform?
					.DOLocalMoveY(_topTextForAnimation.transform.localPosition.y
								  - _topTextForAnimation.rectTransform.rect.height,
						duration))
				.Join(_currentCounterText?.transform?
					.DOLocalMoveY(_currentCounterText.transform.localPosition.y
								  - _currentCounterText.rectTransform.rect.height,
						duration))
				.Join(_topTextForAnimation?.DOFade(1, duration))
				.Join(_currentCounterText?.DOFade(0, duration))
				.AppendInterval(duration / 2)
				.AppendCallback(() =>
				{
					if (_fakeTextForSize) _fakeTextForSize.text = newCounterValueText;
				});

			return _sequence;
		}

		private void OnDestroy() => KillSequence();
		private void OnDisable() => KillSequence();

		private void KillSequence()
		{
			_sequence?.Kill();
			_sequence = null;
		}
	}
}
