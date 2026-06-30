using ClientMigration.Scripts.UI.Elements;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Buttons
{
	public class ButtonWithBadge : Button
	{
		[SerializeField] protected BadgeWithText _badgeWithText;
		[SerializeField] protected Image _backgroundImage;
		[SerializeField] protected Image _frameImage;

		private Color _backgroundFinishAnimationColor = GameConstants.Colors.GAMEPLAY_HINT_ACTIVE;
		private Color _badgeFinishAnimationColor = GameConstants.Colors.GAMEPLAY_ORANGE_BORDER;
		public void SetBadgeText(string text) => _badgeWithText.SetBadgeText(text);

		public void SetBackgroundColor(Color color, bool ignoreInteractable = false)
		{
			if (!interactable && !ignoreInteractable) return;
			_backgroundImage.color = color;
		}

		public void SetFrameColor(Color color) => _frameImage.color = color;

		public void SetBadgeFrameColor(Color color, bool ignoreInteractable = false)
		{
			if (!interactable && !ignoreInteractable) return;
			_badgeWithText?.SetFrameColor(color);
		}

		public void EnableBadge()
		{
			if (!interactable) return;
			_badgeWithText?.EnableBadge();
		}

		public void DisableBadge()
		{
			if (!interactable) return;
			_badgeWithText?.DisableBadge();
		}

		public void SetFinishColor(Color badgeFinishColor, Color backgroundFinishColor)
		{
			_backgroundFinishAnimationColor = backgroundFinishColor;
			_badgeFinishAnimationColor = badgeFinishColor;
		}

		public async UniTask AnimateBackgroundScaleAndColorAsync(Color bgInActiveColor, Color badgeInActiveColor)
		{
			interactable = false;
			_backgroundImage.color = bgInActiveColor;
			_badgeWithText?.SetFrameColor(badgeInActiveColor);

			await _backgroundImage.transform
								  .DOScale(1.5f, 0.25f)
								  .SetLoops(2, LoopType.Yoyo)
								  .SetEase(Ease.Linear)
								  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
									  cancellationToken: this.GetCancellationTokenOnDestroy());

			await UniTask.Delay(500, cancellationToken: this.GetCancellationTokenOnDestroy());

			interactable = true;
			_backgroundImage.color = _backgroundFinishAnimationColor;
			_badgeWithText?.SetFrameColor(_badgeFinishAnimationColor);
		}
	}
}
