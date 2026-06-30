using System;
using Client;
using Client.Scripts.Animations;
using Client.Scripts.Services;
using Client.Scripts.UI.Elements.Themes;
using ClientMigration.Scripts.UI.Elements.Themes;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Scripts.UI.Elements.Themes
{
	public class DailyCompetitionTheme : MonoBehaviour
	{
		private readonly Color BLUES_TEXT_COLOR = new Color32(0x82, 0xA2, 0xC8, 0xFF);

		[FormerlySerializedAs("iconImage")] [SerializeField]
		private RawImage _iconImage;

		[SerializeField] private Image _scoreBackgroundImage;
		[SerializeField] private TMP_Text _nameText;
		[SerializeField] private TMP_Text _scoresRankText;
		[SerializeField] private CounterAnimation _counterText;
		[SerializeField] private TMP_Text _scoreText1;
		[SerializeField] private TMP_Text _scoreText2;
		[SerializeField] private GameObject _scoreCompletedSection;
		[SerializeField] private CanvasGroup _scoreSection;
		[SerializeField] private ThemeProgressBar _themeProgressBar;
		[SerializeField] private FlowerAnimation _flowerAnimation;
		[SerializeField] private VerticalLayoutGroup _verticalLayoutGroup;
		private Sequence _completeThemeSequence;
		private Sequence _activateThemeSequence;

		public DailyCompetitionService.ThemeStatus Status { private set; get; }
		public long ThemeKey { private set; get; }

		public event Action OnPlaySound;

		public void Init(DailyCompetitionService.DailyCompetitionThemeData themeData)
		{
			_nameText.text = themeData.ThemeName;
			ThemeKey = themeData.ThemeKey;

			_counterText.SetCounterText(themeData.CurrentLevelInTheme.ToString(), themeData.LevelsCount);

			_scoreText1.text = $"+{themeData.Score}";
			_scoreText2.text = themeData.Score.ToString();

			Status = themeData.Status;

			switch (themeData.Status)
			{
				case DailyCompetitionService.ThemeStatus.Active:
					SetInProgress(themeData);

					break;

				case DailyCompetitionService.ThemeStatus.Completed:
					SetCompleted();

					break;
			}
		}

		private void SetCompleted()
		{
			_scoreCompletedSection.gameObject.SetActive(true);
			_scoreSection.gameObject.SetActive(false);
			_scoreBackgroundImage.color = Color.white;
			_scoreText1.color = BLUES_TEXT_COLOR;
			_scoresRankText.color = BLUES_TEXT_COLOR;
		}

		private void SetInProgress(DailyCompetitionService.DailyCompetitionThemeData themeData)
		{
			_scoreCompletedSection.gameObject.SetActive(false);
			_scoreSection.gameObject.SetActive(true);
			_themeProgressBar.gameObject.SetActive(true);
			_themeProgressBar.Initialize(themeData.CurrentLevelInTheme, themeData.LevelsCount);
			_scoreBackgroundImage.color = GameConstants.Colors.CALENDAR_IN_PROGRESS_ORANGE;
			_scoreText1.color = GameConstants.Colors.GAMEPLAY_ORANGE_PRIMARY;
			_scoresRankText.color = GameConstants.Colors.GAMEPLAY_ORANGE_PRIMARY;
		}

		public void SetClosed()
		{
			_scoreCompletedSection.gameObject.SetActive(false);
			_scoreSection.gameObject.SetActive(true);
			_themeProgressBar.gameObject.SetActive(false);
			_scoreBackgroundImage.color = Color.white;
			_scoreText1.color = BLUES_TEXT_COLOR;
			_scoresRankText.color = BLUES_TEXT_COLOR;
		}

		public void SetIcon(Texture2D image)
		{
			if (!_iconImage || image == null) return;

			_iconImage.gameObject.SetActive(true);
			_iconImage.texture = image;
		}

		public void EnableLoader()
		{
			if (_iconImage) _iconImage.gameObject.SetActive(false);
			if (_flowerAnimation) _flowerAnimation.gameObject.SetActive(true);
		}

		public void DisableLoader()
		{
			if (!_flowerAnimation) return;
			_flowerAnimation.gameObject.SetActive(false);
		}

		public Sequence AnimateCompleteLevelAsync(int currentLevelInTheme)
		{
			void PlaySoundHandler() => OnPlaySound?.Invoke();

			if (_themeProgressBar != null)
				_themeProgressBar.OnPlaySound += PlaySoundHandler;

			var sequence = _themeProgressBar?.AnimateCompleteLevel(currentLevelInTheme, AnimateCounterVoid());

			return sequence;

			Sequence AnimateCounterVoid() => AnimateCounter(currentLevelInTheme + 1);
		}

		private Sequence AnimateCounter(int count)
		{
			return _counterText?.PlayAnimation(count);
		}

		public Sequence AnimateCompleteTheme()
		{
			const float duration = 0.3f;
			_completeThemeSequence = DOTween.Sequence();

			_completeThemeSequence.OnStart(Start);
			_completeThemeSequence.AppendCallback(DisableCounter);
			_completeThemeSequence.Join(_scoreSection?.DOFade(0, duration / 2));

			_completeThemeSequence.Join(_scoreSection?.transform.DOLocalMoveY(
				((RectTransform)_scoreSection.transform).localPosition.y
				- ((RectTransform)_scoreSection.transform).rect.height,
				duration));

			if (_nameText && _verticalLayoutGroup)
			{
				var spacingTargetValue = _nameText.rectTransform.rect.height * 2 +
										 ((RectTransform)_themeProgressBar.transform).rect.height;

				_completeThemeSequence.Join(_verticalLayoutGroup.DOSpacing(-spacingTargetValue, duration));
			}

			_completeThemeSequence.Join(_themeProgressBar?.GetScaleDownAnimation(duration));
			_completeThemeSequence.AppendCallback(SwitchElements);

			return _completeThemeSequence;

			void Start()
			{
				if (_scoreCompletedSection) _scoreCompletedSection.gameObject.SetActive(true);
			}

			void DisableCounter()
			{
				if (_counterText) _counterText.gameObject.SetActive(false);
			}

			void SwitchElements()
			{
				if (_verticalLayoutGroup) _verticalLayoutGroup.spacing = 0;
				if (_themeProgressBar) _themeProgressBar.gameObject.SetActive(false);
			}
		}

		public Sequence AnimateActivateTheme()
		{
			const float duration = 0.3f;
			_activateThemeSequence = DOTween.Sequence();

			if (_nameText && _verticalLayoutGroup && _themeProgressBar)
			{
				var spacingTargetValue = _nameText.rectTransform.rect.height * 2 +
										 ((RectTransform)_themeProgressBar.transform).rect.height;

				if (_verticalLayoutGroup) _verticalLayoutGroup.spacing = -spacingTargetValue;
			}

			_activateThemeSequence.OnStart(Start);

			_activateThemeSequence.Join(_scoreBackgroundImage?.DOColor(GameConstants.Colors.CALENDAR_IN_PROGRESS_ORANGE,
				duration));

			_activateThemeSequence.Join(_verticalLayoutGroup?.DOSpacing(0, duration));
			_activateThemeSequence.Join(_themeProgressBar?.GetScaleUpAnimation(duration));
			_activateThemeSequence.AppendCallback(SwitchElements);

			return _activateThemeSequence;

			void Start()
			{
				if (_themeProgressBar) _themeProgressBar.PrepareToScaleUpAnimation();
				if (_themeProgressBar) _themeProgressBar.gameObject.SetActive(true);
				if (_scoreText1) _scoreText1.color = GameConstants.Colors.GAMEPLAY_ORANGE_PRIMARY;
				if (_scoresRankText) _scoresRankText.color = GameConstants.Colors.GAMEPLAY_ORANGE_PRIMARY;
			}

			void SwitchElements()
			{
				if (_verticalLayoutGroup) _verticalLayoutGroup.spacing = 0;
				if (_scoreCompletedSection) _scoreCompletedSection.gameObject.SetActive(true);
			}
		}

		private void OnDestroy()
		{
			OnPlaySound = null;
			KillSequence();
		}

		private void OnDisable() => KillSequence();

		private void KillSequence()
		{
			_completeThemeSequence?.Kill();
			_activateThemeSequence?.Kill();
			_completeThemeSequence = null;
			_activateThemeSequence = null;
		}
	}
}
