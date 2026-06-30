using System;
using System.Collections.Generic;
using Client.Localizations;
using ClientMigration.Scripts.UI.Elements.Languages;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Audio;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Scripts.Windows
{
	public class SelectLanguageWindow : BaseWindowAnimatedMultiple
	{
		[Inject] private AudioManager _audioManager;
		private const string LANGUAGE_KEY = "lang_new_{0}";
		[SerializeField] private List<LanguageView> _languages;
		[SerializeField] private Button _chooseButton;

		[Header("For Scroll")]
		[SerializeField] private ScrollRect _scrollRect;

		[SerializeField] private Image _topIndicator;
		[SerializeField] private Image _bottomIndicator;
		private const float ANIM_DURATION = 0.3f;

		private SystemLanguageSeverex _selectedLanguage;
		public event Action<SystemLanguageSeverex> OnChooseLanguage;

		private Tween _topTween;
		private Tween _bottomTween;

		private void Start()
		{
			_selectedLanguage = SystemLanguageSeverex.English;
			_chooseButton.onClick.AddListener(ChooseLanguage);

			// it will use for scroll not for static window, keep it for more languages
			// _scrollRect.onValueChanged.AddListener(UpdateIndicators);
		}

		private void OnDestroy()
		{
			OnChooseLanguage = null;
			_chooseButton.onClick.RemoveListener(ChooseLanguage);
		}

		public void Initialize()
		{
			InitializeView();
			SelectLanguage(SystemLanguageSeverex.English);
		}

		private void ChooseLanguage()
		{
			OnChooseLanguage?.Invoke(_selectedLanguage);
			OnCloseButtonClicked();
		}

		public void SelectLanguage(SystemLanguageSeverex language)
		{
			DDebug.Log($"SelectLanguage: {language}");

			foreach (var languageView in _languages)
			{
				languageView.ChooseLanguage(language, _canvas.GetCancellationTokenOnDestroy());
			}

			_selectedLanguage = language;
		}

		private void InitializeView()
		{
			for (var i = 0; i < AppLocalization.SUPPORT_LANGUAGES.Count; i++)
			{
				var language = AppLocalization.SUPPORT_LANGUAGES[i];
				var pref = AppLocalization.GetLanguageString(language);
				var title = string.Format(LANGUAGE_KEY, pref);

				var view = new LanguageView.LanguageViewData()
				{
					Title = title.Translate(),
					Language = language
				};

				_languages[i].Initialize(view);
				_languages[i].OnChooseLanguage += SelectLanguage;
				_languages[i].OnPlaySound += CallPlaySound;
			}
		}
		
		private void CallPlaySound()
		{
			_audioManager.Sfx.Play(AudioKeys.click);
		}

		private void UpdateIndicators(Vector2 value)
		{
			var normalizedPos = _scrollRect.verticalNormalizedPosition;

			if (normalizedPos >= 0.99f)
			{
				DDebug.Log("[SelectLanguageWindow] UpdateIndicators: top");
				HideAsync(_topIndicator, _topTween).Forget();
				ShowAsync(_bottomIndicator, _bottomTween).Forget();
			}
			else if (normalizedPos <= 0.01f)
			{
				DDebug.Log("[SelectLanguageWindow] UpdateIndicators: bottom");
				ShowAsync(_topIndicator, _topTween).Forget();
				HideAsync(_bottomIndicator, _bottomTween).Forget();
			}
			else
			{
				DDebug.Log("[SelectLanguageWindow] UpdateIndicators: middle");
				ShowAsync(_topIndicator, _topTween).Forget();
				ShowAsync(_bottomIndicator, _bottomTween).Forget();
			}
		}

		private async UniTask ShowAsync(Image img, Tween tween)
		{
			if (img.gameObject.activeSelf) return;

			img.gameObject.SetActive(true);

			tween?.Kill(true);

			await img.DOFade(1f, ANIM_DURATION * 0.6f).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				cancellationToken: _canvas.GetCancellationTokenOnDestroy());
		}

		private async UniTask HideAsync(Image img, Tween tween)
		{
			if (!img.gameObject.activeSelf) return;

			tween?.Kill(true);
			var seq = DOTween.Sequence();

			await img.DOFade(0f, ANIM_DURATION * 0.5f).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
				cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			img.gameObject.SetActive(false);
		}

#if UNITY_EDITOR

		private void OnValidate()
		{
			if (_languages.Count != 0) return;
			var views = GetComponentsInChildren<LanguageView>(true);
			_languages = new List<LanguageView>(views);
		}
#endif
	}
}
