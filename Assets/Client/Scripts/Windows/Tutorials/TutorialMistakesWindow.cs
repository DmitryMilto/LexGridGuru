using Client.Scripts.Tutorials;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Windows.Tutorials
{
	public class TutorialMistakesWindow : BaseWindowAnimatedMultiple
	{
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

			await _continueObject.DOFade(1f, 0.4f).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			_continueButton.interactable = true;
		}
	}
}
