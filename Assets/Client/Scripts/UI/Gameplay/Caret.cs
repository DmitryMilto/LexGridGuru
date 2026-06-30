using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	[RequireComponent(typeof(Image))]
	public class Caret : MonoBehaviour
	{
		[SerializeField] private Image _image;
		private Tween _caretTween;

		public void SetToLetter(WordLetterView letterView)
		{
			if (letterView.IsResolved)
			{
				_image.gameObject.SetActive(false);

				return;
			}

			if (!_image.isActiveAndEnabled) _image.gameObject.SetActive(true);

			if (transform.parent != letterView.transform)
				transform.SetParent(letterView.transform);

			transform.localPosition =
				GetLocalPositionForCaret(letterView.transform as RectTransform, !letterView.IsEmpty);

			gameObject.SetActive(true);
		}

		public void CorrectCaretPosition(RectTransform rectTransform, bool isLetterEmpty)
		{
			SetImageAlpha(1f);

			transform.localPosition =
				GetLocalPositionForCaret(rectTransform, !isLetterEmpty);
		}

		public void StartAnimation()
		{
			_caretTween = _image.DOFade(0, 0.75f).SetLoops(-1, LoopType.Restart);
		}

		public void KillTween()
		{
			_caretTween?.Kill();
			_image?.DOKill();
			_caretTween = null;
		}

		private void OnDestroy()
		{
			KillTween();
		}

		private Vector2 GetLocalPositionForCaret(RectTransform rect, bool isRightSide)
		{
			var localCornersBuf = new Vector3[4];
			rect.GetLocalCorners(localCornersBuf);

			var position = Vector2.zero;

			if (isRightSide)
			{
				var offset = (localCornersBuf[2].x - position.x) * 0.3f;
				position.x = localCornersBuf[2].x - offset;
			}
			else
			{
				var offset = (position.x - localCornersBuf[0].x) / 2.5f;
				position.x = localCornersBuf[0].x + offset;
			}

			return position;
		}

		private void SetImageAlpha(float alpha)
		{
			var color = _image.color;
			color.a = alpha;
			_image.color = color;
		}
	}
}
