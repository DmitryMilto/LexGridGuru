using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Themes
{
	public class ThemeProgressBar : MonoBehaviour
	{
		[SerializeField] private ThemeCheckBox _prafabCheckBox;
		[SerializeField] private List<ThemeCheckBox> _checkBoxes;
		[SerializeField] private Transform _checkBoxesParent;

		[Header("Settings")]
		private const float _maxCheckBoxWidth = 66f;

		private const float _spacing = 10f;
		private const float _lastSpacing = 20f;
		public event Action OnPlaySound;

		public void Initialize(int currentIndex, int countOfLevels)
		{
			if (currentIndex > countOfLevels)
			{
				DDebug.LogError("Current index exceeds count of levels.");

				return;
			}

			if (_checkBoxes.Count == 0)
				CreateCheckBoxes(countOfLevels);

			UpdateCheckBoxStates(currentIndex);
		}

		private void UpdateCheckBoxStates(int currentIndex)
		{
			for (var i = 0; i < _checkBoxes.Count; i++)
			{
				if (i < currentIndex)
				{
					_checkBoxes[i].EnableCompleted();
				}
				else if (i == currentIndex)
				{
					_checkBoxes[i].EnablePlay();
				}
				else
				{
					_checkBoxes[i].EnableLocked();
				}
			}
		}

		private void CreateCheckBoxes(int countOfLevels)
		{
			for (var i = 0; i < countOfLevels; i++)
			{
				var checkBox = Instantiate(_prafabCheckBox, _checkBoxesParent);
				checkBox.gameObject.SetActive(true);
				_checkBoxes.Add(checkBox);
			}
		}

		public Sequence AnimateCompleteLevel(int currentIndex, Sequence animateCounter)
		{
			if (_checkBoxes == null || _checkBoxes.Count == 0) return null;
			if (currentIndex < 0 || currentIndex >= _checkBoxes.Count) return null;

			var target = _checkBoxes[currentIndex];

			var seq = DOTween.Sequence()
							 .AppendInterval(0.5f)
							 .AppendCallback(SwitchCheckBoxes)
							 .Append(target.transform.DOScale(1.2f, 0.25f))
							 .Append(target.transform.DOScale(1f, 0.2f))
							 .AppendCallback(() => OnPlaySound?.Invoke());

			return seq.Play();

			void SwitchCheckBoxes()
			{
				animateCounter.Play();

				if (currentIndex + 1 < _checkBoxes?.Count)
				{
					_checkBoxes?[currentIndex + 1]?.EnablePlay();
				}

				target?.EnableCompleted();
			}
		}

		public void PrepareToScaleUpAnimation()
		{
			foreach (var checkBox in _checkBoxes)
			{
				checkBox.transform.localScale = Vector3.zero;
			}
		}

		public Sequence GetScaleUpAnimation(float duration)
		{
			Sequence sequence = DOTween.Sequence();

			foreach (var checkBox in _checkBoxes)
			{
				sequence.Join(checkBox.transform.DOScale(1, duration));
			}

			return sequence;
		}

		public Sequence GetScaleDownAnimation(float duration)
		{
			Sequence sequence = DOTween.Sequence();

			foreach (var checkBox in _checkBoxes)
			{
				sequence.Join(checkBox.transform.DOScale(0, duration));
			}

			return sequence;
		}

		private void OnDestroy()
		{
			OnPlaySound = null;

			foreach (var checkBox in _checkBoxes)
			{
				Destroy(checkBox.gameObject);
			}

			_checkBoxes.Clear();
		}
	}
}
