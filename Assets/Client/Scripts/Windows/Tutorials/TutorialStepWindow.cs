using Client.Scripts.Tutorials;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Windows.Tutorials
{
	public class TutorialStepWindow : BaseWindowAnimatedMultiple
	{
		private const int HEIGHT_POPUP = 86 * 3;
		private const int HEIGHT_BUTTON = 20 * 3;
		private const int POSITION_BUTTON = 80 * 3;

		private static readonly Vector3[] KeyboardWorldCorners = new Vector3[4];

		// @formatter:off
		[SerializeField] private Button _continueButton;
		[SerializeField] private CanvasGroup _continueObject;
		
		[SerializeField] private TextMeshProUGUI _descriptionText;
		[SerializeField] private GameObject _descriptionObject;
		
		[SerializeField] private TutorialBackgroundWithVoid _background;
		// @formatter:on

		public Canvas Canvas => _canvas;
		public Button ContinueButton => _continueButton;
		public TutorialBackgroundWithVoid Background => _background;

		public void Initialize(string description)
		{
			_descriptionText.text = description;
		}

		public override void OnShowed()
		{
			base.OnShowed();
			ShowButton().Forget();
		}

		private async UniTask ShowButton()
		{
			await UniTask.Delay(400, cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			await _continueObject.DOFade(1f, 0.4f).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				_canvas.GetCancellationTokenOnDestroy());

			_continueButton.interactable = true;
		}

		public void SetOneHeightFromKeyboardTop(RectTransform keyboardRectTransform,
												float offsetFromKeyboardTop = HEIGHT_POPUP)
		{
			SetObjectHeightFromKeyboardEdge(_descriptionObject, keyboardRectTransform, offsetFromKeyboardTop);
		}

		public void SetTwoHeightFromKeyboardTop(RectTransform keyboardRectTransform,
												float offsetFromKeyboardTop = HEIGHT_BUTTON)
		{
			SetObjectHeightFromKeyboardEdge(_continueObject.gameObject, keyboardRectTransform, offsetFromKeyboardTop);
		}

		public void SetThreeHeightFromKeyboardBottom(float anchoredY = POSITION_BUTTON)
		{
			if (!TryGetRect(_continueObject.gameObject, out var targetRect))
				return;

			var position = targetRect.anchoredPosition;
			targetRect.anchoredPosition = new Vector2(position.x, anchoredY);
		}

		private void SetObjectHeightFromKeyboardEdge(GameObject targetObject, RectTransform keyboardRectTransform,
													 float offset)
		{
			if (!TryGetRect(targetObject, out var targetRect) || keyboardRectTransform == null)
				return;
			
			var targetBottomToPivotOffset = targetRect.rect.height * targetRect.pivot.y;

			var position = targetRect.anchoredPosition;

			targetRect.anchoredPosition =
				new Vector2(position.x, keyboardRectTransform.rect.height + offset + targetBottomToPivotOffset);
		}

		private bool TryGetRect(GameObject target, out RectTransform rectTransform)
		{
			rectTransform = target != null ? target.transform as RectTransform : null;

			return rectTransform != null;
		}
	}
}
