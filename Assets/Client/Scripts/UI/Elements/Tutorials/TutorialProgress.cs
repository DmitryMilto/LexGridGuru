using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Tutorials
{
	public class TutorialProgress : MonoBehaviour
	{
		private const float STEP_ANIMATION_DURATION = 0.17f;
		private const float CHECK_MARK_ANIMATION_DURATION = 0.3f;
		private const float TEXT_FADE_DURATION = 0.2f;

		[SerializeField, Min(1)] private int _totalSteps = 4;
		[SerializeField] private Image _progressBar;
		[SerializeField] private TextMeshProUGUI _progressText;
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private Image _checkMark;

		private void Awake()
		{
			EnsureProgressBarConfigured();
			SyncStepVisualState();
		}

		private void OnEnable()
		{
			EnsureProgressBarConfigured();
			SyncStepVisualState();
		}

		private void OnValidate()
		{
			EnsureProgressBarConfigured();
		}

		public void ShowFast()
		{
			if (_canvasGroup.alpha == 0f)
				_canvasGroup.alpha = 1f;
		}

		public async UniTask ShowAsync(CancellationToken token)
		{
			await _canvasGroup.DOFade(1f, STEP_ANIMATION_DURATION)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public void HideFast()
		{
			if (Mathf.Approximately(_canvasGroup.alpha, 1f))
				_canvasGroup.alpha = 0f;
		}

		public async UniTask HideAsync(CancellationToken token)
		{
			await _canvasGroup.DOFade(0f, STEP_ANIMATION_DURATION)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public async UniTask SetProgressAsync(int step, CancellationToken token)
		{
			PrepareStepView();

			var clampedStep = ClampStep(step);
			await _progressBar.DOFillAmount(GetFillAmount(clampedStep), STEP_ANIMATION_DURATION)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			_progressText.text = clampedStep.ToString();
		}

		public async UniTask SetCompletedProgress(CancellationToken token)
		{
			PrepareStepView();

			await _progressBar.DOFillAmount(1f, STEP_ANIMATION_DURATION)
							  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			await _progressText.DOFade(0f, TEXT_FADE_DURATION)
							   .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			_progressText.gameObject.SetActive(false);

			_checkMark.transform.localScale = Vector3.zero;
			_checkMark.gameObject.SetActive(true);

			await _checkMark.transform.DOScale(Vector3.one, CHECK_MARK_ANIMATION_DURATION)
							.SetEase(Ease.OutBack)
							.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		public void SetProgress(int step)
		{
			PrepareStepView();

			var clampedStep = ClampStep(step);
			_progressText.text = clampedStep.ToString();
			_progressBar.fillAmount = GetFillAmount(clampedStep);
		}

		private void SyncStepVisualState()
		{
			PrepareStepView();

			var step = ParseCurrentStep();
			_progressBar.fillAmount = GetFillAmount(step);
			_progressText.text = ClampStep(step).ToString();
		}

		private void PrepareStepView()
		{
			if (!_progressText.gameObject.activeSelf)
				_progressText.gameObject.SetActive(true);

			var textColor = _progressText.color;
			textColor.a = 1f;
			_progressText.color = textColor;

			if (_checkMark.gameObject.activeSelf)
				_checkMark.gameObject.SetActive(false);
		}

		private int ParseCurrentStep()
		{
			if (string.IsNullOrWhiteSpace(_progressText.text))
				return 0;

			return int.TryParse(_progressText.text.Trim(), out var step)
					   ? step
					   : 0;
		}

		private int ClampStep(int step) => Mathf.Clamp(step, 0, Mathf.Max(1, _totalSteps));

		private float GetFillAmount(int step)
		{
			var normalizedStep = ClampStep(step);
			var safeTotalSteps = Mathf.Max(1, _totalSteps);

			return normalizedStep / (float)safeTotalSteps;
		}

		private void EnsureProgressBarConfigured()
		{
			if (_progressBar == null) return;
			if (_progressBar.type == Image.Type.Filled) return;

			_progressBar.type = Image.Type.Filled;
		}
	}
}
