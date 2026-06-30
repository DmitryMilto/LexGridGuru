using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ClientMigration.Scripts.UI.Elements.Tutorials
{
	public class TutorialHelpPanel : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private TextMeshProUGUI _helpText;
		public TextMeshProUGUI HelpText => _helpText;

		public RectTransform RectTransform => this.transform as RectTransform;

		public void SetActive(bool isActive)
		{
			if (_canvasGroup == null) return;
			_canvasGroup.alpha = isActive ? 1f : 0f;
			_canvasGroup.interactable = isActive;
			_canvasGroup.blocksRaycasts = isActive;
		}

		public async UniTask ShowAsync(float duration, CancellationToken token)
		{
			await _canvasGroup.DOFade(1f, duration)
							  .SetEase(Ease.InOutQuad)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public async UniTask HideAsync(float duration, CancellationToken token)
		{
			await _canvasGroup.DOFade(0f, duration)
							  .SetEase(Ease.InOutQuad)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public bool IsTextMultiline(int line)
		{
			_helpText.ForceMeshUpdate();
			return _helpText.textInfo.lineCount > line;
		}
	}
}
