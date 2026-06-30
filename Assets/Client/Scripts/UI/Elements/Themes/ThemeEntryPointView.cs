using Client.Scripts.Animations;
using Client.Scripts.Routing;
using Client.UI;
using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Themes
{
	[RequireComponent(typeof(RectTransform))]
	public class ThemeEntryPointView : MonoBehaviour, IAppearable
	{
		[SerializeField] private RectTransform _rectTransform;
		[SerializeField] private RawImage _icon;
		[SerializeField] private Image _background;
		[SerializeField] private GameObject _titleContainer;
		[SerializeField] private TMP_Text _titleText;
		[SerializeField] private ThemeProgressBar _progressBar;
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private Button _button;
		[SerializeField] private FlowerAnimation _flowerAnimation;

		public RectTransform RectTransform => _rectTransform;
		public Button StartGame => _button;

		public void Initialize(MenuThemeViewData currentThemeViewData)
		{
			if (currentThemeViewData.LastCompletedLevelIndex > currentThemeViewData.CountOfLevels)
			{
				DDebug.LogError("Current index exceeds total count of themes.");

				return;
			}
			
			_titleText.text = currentThemeViewData.ThemeName;
			_titleContainer.gameObject.SetActive(!string.IsNullOrEmpty(currentThemeViewData.ThemeName));
			_progressBar.Initialize(currentThemeViewData.LastCompletedLevelIndex, currentThemeViewData.CountOfLevels);
		}

		public Tween GetAppearTween(float duration, float delay = 0)
		{
			var sequence = DOTween.Sequence();

			sequence.Join(_rectTransform
						  .DOAnchorPosX(0, duration)
						  .SetDelay(delay));

			sequence.Join(_canvasGroup
						  .DOFade(1f, duration)
						  .SetDelay(delay));

			// _icon.material.

			return sequence;
		}

		public void PrepareForAppearAnimation()
		{
			_rectTransform.SetAnchorPositionX(Screen.width);
			_canvasGroup.alpha = 0f;
		}

		public void SetIcon(Texture2D image)
		{
			_icon.gameObject.SetActive(true);
			_icon.texture = image;
		}

		public void SetTitle(string text) => _titleText.text = text;

		public void EnableLoader()
		{
			_icon.gameObject.SetActive(false);
			_flowerAnimation.gameObject.SetActive(true);
		}

		public void DisableLoader() => _flowerAnimation.gameObject.SetActive(false);
	}
}
