using System;
using System.Collections.Generic;
using Client.Scripts.Data;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class PhraseWordViewContainer : MonoBehaviour, IWordContainer, IScaleCorrectable
	{
		[SerializeField] private Image _background;
		[SerializeField] private WordView _wordView;

		public event Action<WordLetterView> OnLetterSelected;
		public event Action<IWordContainer> OnWordFilled;
		public event Action OnPlayTapSound;

		public List<WordLetterView> AnswerLetterViews => _wordView.LetterViews;
		public WordView WordView => _wordView;

		public UniTask AnimateWordFilledAsync() =>
			_wordView.AnimateWordFilledAsync(this.GetCancellationTokenOnDestroy());

		public void EnableRedHighlight() { }

		public void Init(WordData wordData)
		{
			_wordView.Init(wordData, ElementSizeHelper.ScaleFactor);

			_wordView.OnLetterSelected += CallOnLetterSelected;
			_wordView.OnPlayTapSound += CallOnPlayTapSound;
			_wordView.OnWordFilled += CallOnWordFilled;
		}

		public void Highlight()
		{
			_background.gameObject.SetActive(true);
		}

		public void UnHighlight()
		{
			_background.gameObject.SetActive(false);
		}

		public void ResetProgress(WordData wordData) => WordView.ResetProgress(wordData);

		private void CallOnWordFilled() => OnWordFilled?.Invoke(this);
		private void CallOnLetterSelected(WordLetterView wordLetterView) => OnLetterSelected?.Invoke(wordLetterView);
		private void CallOnPlayTapSound() => OnPlayTapSound?.Invoke();

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;
			((RectTransform)transform).SetHeight(((RectTransform)transform).rect.height * scaleFactor);
			ElementSizeHelper.ScaleOffsets(_background.rectTransform, scaleFactor);
		}

		private void OnDestroy()
		{
			OnPlayTapSound = null;
		}
	}
}
