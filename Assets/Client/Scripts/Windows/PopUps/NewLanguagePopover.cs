using System;
using Client.Localizations;
using DG.Tweening;
using Severex.Core.Localizations;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class NewLanguagePopover : BaseWindowAnimatedMultiple
	{
		// @formatter:off
		[Header("Map")]
		[SerializeField] private RawImage _mapImage;
		
		[Header("Texts")]
		[SerializeField] private TextMeshProUGUI _descriptionText;
		[SerializeField] private TextMeshProUGUI _continueButtonText;
		
		[Header("Buttons")]
		[SerializeField] private Button _continueButton;
		[SerializeField] private Button _changeLanguageButton;
		// @formatter:on

		public event Action<SystemLanguageSeverex> OnChangeLanguage;
		private SystemLanguageSeverex _newLanguage;

		private Tween _mapTween;

		public void Initialize(SystemLanguageSeverex newLanguage)
		{
			_newLanguage = newLanguage;

			var langNew = $"lang_{AppLocalization.GetLanguageString(newLanguage)}".Translate();
			var langUser = $"lang_{AppLocalization.GetLanguageString(AppLocalization.CurrentLanguage)}".Translate();
			var descriptionTemplate = LockitKey.NEW_LANG_DESCR_TEMPLATE.Translate();
			var continueTemplate = LockitKey.NEW_LANG_SKIP_TEMPLATE.Translate();

			_descriptionText.text = descriptionTemplate.Contains("{}")
				? descriptionTemplate.Replace("{}", langNew)
				: descriptionTemplate;

			_continueButtonText.text = continueTemplate.Contains("{}")
				? continueTemplate.Replace("{}", langUser)
				: continueTemplate;
		}

		private void Start()
		{
			_continueButton.onClick.AddListener(OnCloseButtonClicked);
			_changeLanguageButton.onClick.AddListener(ChangeLanguage);

			if (_mapImage != null)
			{
				_mapTween = DOTween.To(() => _mapImage.uvRect.x,
					x =>
					{
						if (_mapImage != null) // дополнительная проверка
						{
							var rect = _mapImage.uvRect;
							rect.x = x;
							_mapImage.uvRect = rect;
						}
					},
					1f, 10f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
			}
		}

		private void OnDestroy()
		{
			if (_mapTween != null) _mapTween.Kill();
			_continueButton.onClick.RemoveAllListeners();
			_changeLanguageButton.onClick.RemoveAllListeners();
			OnChangeLanguage = null;
		}

		private void ChangeLanguage()
		{
			OnChangeLanguage?.Invoke(_newLanguage);
			_windowsManager.Close(this);
		}

		private float _scrollSpeed = 0.2f;
		private float _offset = 0f;
	}
}
