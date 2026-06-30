using System;
using Client.Scripts.Services;
using Client.Scripts.Windows.Popovers;
using Client.Tools.Extensions;
using DG.Tweening;
using Severex.Core.Lives;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using VContainer;

namespace Client.UI
{
	public class LivesCurrencyPanel : CurrencyItemPanel
	{
		[Inject] public LivesController LivesController { get; set; }
		[Inject] public NotEnoughLivesWindowOpenService NotEnoughLivesWindowOpenService { get; set; }

		[Space]
		[SerializeField] private GameConstants.Analytics.Placements _windowPlacement;

		[SerializeField] private TextMeshProUGUI _textOnIcon;

		[SerializeField] private GameObject _unlimitedIconGameObject;
		[SerializeField] private GameObject _addIcon;
		[SerializeField] private ForwardedWidgetsProxy _widgetsForForward;

		private static readonly Vector3 RESTORE_ANIM_SCALE = new(1.1f, 1.1f, 1);

		private Sequence _animation;

		public override void OnActivate()
		{
			LivesController.VisibleValueChanged += UpdateView;

			base.OnActivate();
			LivesController.OnUpdateUnlimitedTimer += UpdateUnlimitedTimer;
			LivesController.OnUpdateRestoreTimer += UpdateRestoreTimer;
			LivesController.OnRestore += RestoreAnimation;
			LivesController.OnUnlimitedActivated += UpdateView;
			LivesController.OnFinishedUnlimitedEvent += UpdateView;
		}

		public override void OnDeactivate()
		{
			LivesController.VisibleValueChanged -= UpdateView;

			base.OnDeactivate();

			LivesController.OnUpdateUnlimitedTimer -= UpdateUnlimitedTimer;
			LivesController.OnUpdateRestoreTimer -= UpdateRestoreTimer;
			LivesController.OnRestore -= RestoreAnimation;
			LivesController.OnUnlimitedActivated -= UpdateView;
			LivesController.OnFinishedUnlimitedEvent -= UpdateView;
		}

		protected override void OnClick()
		{
			base.OnClick();

			if (LivesController.Count == LivesController.MaxLives) return;

			NotEnoughLivesWindowOpenService.OpenNotEnoughLivesWindow(_windowPlacement,
				widgetsForForward: _widgetsForForward);
		}

		private void UpdateView(int value)
		{
			UpdateView();
		}

		public override void UpdateView()
		{
			if (!LivesController.IsActivated)
			{
				gameObject.SetActive(false);

				return;
			}

			gameObject.SetActive(true);

			if (LivesController.IsUnlimited)
			{
				UpdateUnlimitedTimer(LivesController.UnlimitedTimer);
				_textOnIcon.text = LivesController.Count.ToCurrencyStringShort();
				_textOnIcon.gameObject.SetActive(false);
				_unlimitedIconGameObject.SetActive(true);
			}
			else
			{
				_unlimitedIconGameObject.SetActive(false);
				_textOnIcon.gameObject.SetActive(true);
				_textOnIcon.text = LivesController.Count.ToCurrencyStringShort();

				if (LivesController.RestoreTimer is { TotalSeconds: > 0 })
				{
					_addIcon.SetActive(true);
					UpdateRestoreTimer(LivesController.RestoreTimer.Value);
				}
				else
				{
					_text.text = LockitKey.FULL.Translate();
					_addIcon.SetActive(false);
				}
			}
		}

		private void RestoreAnimation()
		{
			if (LivesController.IsUnlimited) return;

			_animation?.Kill(true);
			_animation = DOTween.Sequence();

			_animation.Append(transform.DOScale(RESTORE_ANIM_SCALE, 0.2f));
			_animation.AppendInterval(0.1f);
			_animation.Append(transform.DOScale(Vector3.one, 0.2f));
		}

		private void UpdateUnlimitedTimer(TimeSpan timeSpan)
		{
			_text.text = timeSpan.GetFormattedTime(timeSpan.TotalHours >= 1 ? TimerFormat.HHMM : TimerFormat.MMSS);
		}

		private void UpdateRestoreTimer(TimeSpan timeSpan)
		{
			_text.text = timeSpan.GetFormattedTime(timeSpan.TotalHours >= 1 ? TimerFormat.HHMM : TimerFormat.MMSS);
		}

		private void OnDestroy()
		{
			OnDeactivate();
		}

#if RT_DEV && CHEATS
		public void ApplyScreenshotState_Cheat(int visibleLivesCount)
		{
			var maxLives = LivesController?.MaxLives > 0 ? LivesController.MaxLives : 5;
			var isFullLives = visibleLivesCount >= maxLives;

			gameObject.SetActive(true);
			_unlimitedIconGameObject.SetActive(false);
			_textOnIcon.gameObject.SetActive(true);
			_textOnIcon.text = visibleLivesCount.ToCurrencyStringShort();
			_addIcon.SetActive(!isFullLives);
			_text.text = isFullLives ? LockitKey.FULL.Translate() : "24:59";
		}
#endif
	}
}
