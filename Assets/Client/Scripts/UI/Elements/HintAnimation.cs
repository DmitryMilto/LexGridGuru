using Cysharp.Threading.Tasks;
using Severex.Spine;
using UnityEngine;

namespace ClientMigration.Scripts.UI.Elements
{
	public class HintAnimation : MonoBehaviour
	{
		private const string HINT_ANIMATION_KEY = "appear_hint_word_FX";

		[SerializeField] private SpineAnimator _skeletonGraphic;
		[SerializeField] private RectTransform _rectTransform;

		public async UniTask PlayAnimation(RectTransform currentLetterHintSpineContainer)
		{
			SetParentAndChangeOffsets(currentLetterHintSpineContainer);
			gameObject.SetActive(true);
			_skeletonGraphic.SpineObject.enabled = true;
			await UniTask.Delay(200, cancellationToken: this.GetCancellationTokenOnDestroy());
			_skeletonGraphic.SetAnimation(0, HINT_ANIMATION_KEY, false);
			await UniTask.Delay(300, cancellationToken: this.GetCancellationTokenOnDestroy());
			CompleteAnimation().Forget();
		}

		private async UniTaskVoid CompleteAnimation()
		{
			await UniTask.Delay(450, cancellationToken: this.GetCancellationTokenOnDestroy());

			_skeletonGraphic.EndAnimations();
			_skeletonGraphic.DisposeAnimator();
			gameObject.SetActive(false);
			_skeletonGraphic.SpineObject.enabled = false;
		}

		private void SetParentAndChangeOffsets(RectTransform currentLetterHintSpineContainer)
		{
			_rectTransform.SetParent(currentLetterHintSpineContainer, false);

			_rectTransform.anchorMin = Vector2.zero;
			_rectTransform.anchorMax = Vector2.one;
			_rectTransform.offsetMin = Vector2.zero;
			_rectTransform.offsetMax = Vector2.zero;
		}
	}
}
