using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Languages
{
	public class LanguageView : MonoBehaviour
	{
		public struct LanguageViewData
		{
			public string Title;
			public SystemLanguageSeverex Language;
		}

		[SerializeField] private TextMeshProUGUI _title;
		[SerializeField] private Image _chooseImage;
		[SerializeField] private Button _chooseButton;

		public event Action<SystemLanguageSeverex> OnChooseLanguage;
		public event Action OnPlaySound;

		private Tween _currentTween;
		private SystemLanguageSeverex _language;
		private bool _isChoose = false;

		private const float _duration = 0.5f;
		private const float _overshoot = 1.2f; // чуть больше 1 для "пружинки"
		private const float _rotationAngle = 15f; // угол дергания

		public void Initialize(LanguageViewData data)
		{
			_title.text = data.Title;
			_language = data.Language;
			_chooseButton.onClick.AddListener(OnClickView);
		}

		private void OnClickView()
		{
			OnPlaySound?.Invoke();
			OnChooseLanguage?.Invoke(_language);
		}

		public void ChooseLanguage(SystemLanguageSeverex language, CancellationToken token)
		{
			if (_language != language)
			{
				if (_isChoose) HideViewAsync(token).Forget();
			}
			else
			{
				if (!_isChoose) ShowViewAsync(token).Forget();
			}
		}

		// Анимация показа
		private async UniTask ShowViewAsync(CancellationToken token)
		{
			_isChoose = true;
			_currentTween?.Kill(true);

			_chooseImage.gameObject.SetActive(true);

			// Последовательность анимаций
			var seq = DOTween.Sequence();

			seq.Join(_chooseImage.DOFade(1f, _duration * 0.4f)); 
			seq.Join(_chooseImage.transform.DOScale(_overshoot, _duration * 0.6f).SetEase(Ease.OutBack));

			seq.Join(_chooseImage.transform.DORotate(new Vector3(0, 0, _rotationAngle), _duration * 0.3f)
								 .SetLoops(2, LoopType.Yoyo));

			seq.Append(_chooseImage.transform.DOScale(1f, _duration * 0.2f)); 
			seq.Join(_chooseImage.transform.DORotate(Vector3.zero, _duration * 0.2f));

			_currentTween = seq;

			await seq.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: token);
		}

		// Анимация скрытия
		private async UniTask HideViewAsync(CancellationToken token)
		{
			_isChoose = false;
			_currentTween?.Kill(true);

			var seq = DOTween.Sequence();

			seq.Join(_chooseImage.DOFade(0f, _duration * 0.4f));
			seq.Join(_chooseImage.transform.DOScale(0f, _duration * 0.4f).SetEase(Ease.InBack));
			seq.Join(_chooseImage.transform.DORotate(new Vector3(0, 0, -_rotationAngle), _duration * 0.4f));

			_currentTween = seq;

			await seq.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: token);

			_chooseImage.gameObject.SetActive(false);
		}

		private void OnDestroy()
		{
			_chooseButton.onClick.RemoveListener(OnClickView);
			OnChooseLanguage = null;
			OnPlaySound = null;
		}
	}
}
