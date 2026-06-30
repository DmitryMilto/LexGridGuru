using System;
using System.Collections.Generic;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class HowToPlayPopover : BaseWindowAnimatedMultiple
	{
		public struct ViewData
		{
			public List<Texture2D> Slides;
			public string Letter;
		}

		private const int SLIDES_COUNT = 3;

		private readonly string SLIDE_TEXT_FORMAT = "{0} = 1";

		// @formatter:off
		[SerializeField] private RawImage _slideImage;
		[SerializeField] private TextMeshProUGUI _descriptionText;
		
		[SerializeField] private Button _nextSlideButton;
		[SerializeField] private TextMeshProUGUI _nextSlideButtonText;
		
		[SerializeField] private Image[] _progressImages;
		// @formatter:on

		public event Action<int> OnClosed;

		private List<Texture2D> _slides;
		private string _letter;
		private int _currentSlideIndex = 1;

		public void Initialize(ViewData data)
		{
			if (data.Slides == null || data.Slides.Count != SLIDES_COUNT) return;

			_slides = data.Slides;
			_letter = data.Letter;
			_currentSlideIndex = 1;
			SetSlide(_currentSlideIndex);
		}

		private void SetSlide(int index)
		{
			_slideImage.texture = _slides[index - 1];

			_descriptionText.text = GetTextDescription(index);

			_nextSlideButtonText.text =
				index != SLIDES_COUNT ? LockitKey.CONTINUE.Translate() : LockitKey.CLOSE.Translate();

			SetColorProgress(index);
		}

		private string GetTextDescription(int index)
		{
			switch (index)
			{
				case 1:
					var text = string.Format(SLIDE_TEXT_FORMAT, _letter);

					return string.Format(LockitKey.GREEN_LETTERS_TUTOR_SLIDE_1.Translate(), text);
				case 2:
					return LockitKey.GREEN_LETTERS_TUTOR_SLIDE_2.Translate();
				case 3:
					return LockitKey.GREEN_LETTERS_TUTOR_SLIDE_3.Translate();
				default:
					return string.Empty;
			}
		}

		private void SetColorProgress(int index)
		{
			for (var i = 0; i < _progressImages.Length; i++)
			{
				_progressImages[i].color = (i == index - 1)
											   ? GameConstants.Colors.TUTORIAL_PRIMARY_COLOR
											   : GameConstants.Colors.TUTORIAL_GREY_ALPHA;
			}
		}

		private void OnNextSlideButtonClick()
		{
			if (_currentSlideIndex == SLIDES_COUNT)
			{
				OnCloseButtonClicked();

				return;
			}

			_currentSlideIndex++;
			SetSlide(_currentSlideIndex);
		}

		private void Start()
		{
			_nextSlideButton.onClick.AddListener(OnNextSlideButtonClick);
		}

		private void OnDestroy()
		{
			_slideImage.texture = null;
			_slides = null;
			OnClosed = null;
			_nextSlideButton.onClick.RemoveListener(OnNextSlideButtonClick);
		}

		public override void OnHided()
		{
			base.OnHided();

			var lastSlideIndex = _currentSlideIndex;

			_slideImage.texture = null;
			_slides = null;
			OnClosed?.Invoke(lastSlideIndex);
			_currentSlideIndex = 1;
		}

#if CHEATS
		public int CurrentSlideIndex_Cheat => _currentSlideIndex;

		public void NextSlide_Cheat()
		{
			_nextSlideButton?.onClick.Invoke();
		}
#endif
	}
}
