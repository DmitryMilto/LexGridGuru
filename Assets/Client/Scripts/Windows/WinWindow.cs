using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Scripts.Animations;
using Client.Scripts.DataManger;
using Client.Tools.Extensions;
using Client.UI.WinWindow;
using ClientMigration.Scripts.UI.Elements;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Google.Protobuf.Collections;
using Severex.Core.Audio;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Screen = Severex.Core.Screen.Screen;
using Vector2 = UnityEngine.Vector2;

namespace Client.Windows
{
	public class WinWindow : BaseWindow
	{
		public const int Offset = 50;
		private const int ButtonPosY = 144;
		private const float ScrollNormalizedPositionEpsilon = 0.001f;

		private const string ButtonTitleNext = LockitKey.NEXT_LEVEL;
		private const string ButtonTitleContinue = LockitKey.CONTINUE_BUT;
		private Vector2 _vectorOne = new(1, 1);
		private Vector2 _vectorMinusOne = new(1, -1);

		[Header("Client")]
		[SerializeField] private CanvasGroup _contentCanvasGroup;

		[SerializeField] private RectTransform _baseContainer;

		[SerializeField] private RectTransform _switchTrigger;

		[SerializeField] private LayoutElement _factObject;
		[SerializeField] private GameObject _separatorObject;
		[SerializeField] private RawImage _factImage;
		[SerializeField] private TMP_Text _factText;
		[SerializeField] private AnswerAndQuestionView _answerAndQuestionViewPrefab;
		[SerializeField] private AnswerAndQuestionView _answerAndQuestionViewBigPresetPrefab;
		[SerializeField] private List<AnswerAndQuestionView> _answerAndQuestionViews;

		[SerializeField] private Button _scrollSwitchButton;
		[SerializeField] private Button _shareButton;

		[SerializeField] private ScrollRect _scrollRect;
		[SerializeField] private RectTransform _answerBlockContent;

		[SerializeField] private TMP_Text _scrollSwitchButtonText;
		[SerializeField] private Image _triangleImage;
		
		[Header("Animations")]
		[SerializeField] private ScrollBarHideAnimation _scrollBarHideAnimation;
		[SerializeField] private FlagsAnimation _flagsAnimator;

		[Header("Bottom panel:")] [SerializeField]
		private RectTransform _buttonRectTransform;

		[SerializeField] private Button _continueButton;
		[SerializeField] private TextMeshProUGUI _continueButtonTitleTMP;
		[SerializeField] private GameObject _continueButtonImageIcon;
		private bool _isOnTop;
		private Tween _moveTween;
		[Inject] public DefaultHintCurrencyManager DefaultHintCurrencyManager;
		[Inject] protected AudioManager _audioManager;

		[Header("Tutorial Level")]
		[SerializeField] private Image _tutorialShadowButtonImage;

		private bool _isTutorialLevel;
		public Button ShareButton => _shareButton;
		public Button ScrollSwitchButton => _scrollSwitchButton;
		public Button ContinueButton => _continueButton;
		public event Action OnOpenedWindow;

		private void Awake()
		{
			var space = Screen.IsTablet() ? GameConstants.Constants.TABLET_SPACE : GameConstants.Constants.PHONE_SPACE;
			_baseContainer.offsetMin = new Vector2(space, _baseContainer.offsetMin.y);
			_baseContainer.offsetMax = new Vector2((-1) * space, _baseContainer.offsetMax.y);
		}

		private void Start()
		{
			_continueButton.onClick.AddListener(OnClickContinueButton);
			_shareButton.onClick.AddListener(PlayAudioClickButton);
			_scrollSwitchButton.onClick.AddListener(PlayAudioClickButton);
		}

		public void Initialize(WinArgs payload)
		{
			_scrollBarHideAnimation.InitAnimation();
			_scrollRect.onValueChanged.AddListener(HandleScrollValueChanged);
			_factText.text = GetLevelTextWithBoldPhrase(payload.Level.Phrase, payload.Level.Solution);
			_isTutorialLevel = payload.IsTutorial;

			if (payload.FactImageTexture != null)
			{
				_factImage.texture = payload.FactImageTexture;
				_factObject?.gameObject.SetActive(true);
				_separatorObject?.SetActive(true);

				var imageWidth = (float)payload.FactImageTexture.width;
				var imageHeight = (float)payload.FactImageTexture.height;

				if (_factObject != null)
				{
					Canvas.ForceUpdateCanvases();
					var containerWidth = ((RectTransform)_factObject.transform).rect.width;

					var targetHeight = containerWidth * (imageHeight / imageWidth);

					_factObject.minHeight = targetHeight;
				}
			}

			CreateAnswerAndQuestionViews(payload.Level.Words, payload.IsNineOrMoreSymbolsInAnswer);
			SetButtonText();
			_continueButton.gameObject.SetActive(true);
			HandleScrollEnabling().Forget();
		}

		private async UniTask HandleScrollEnabling()
		{
			await UniTask.Yield(cancellationToken: this.GetCancellationTokenOnDestroy());

			var enabledScroll = _scrollRect.viewport.rect.height < _scrollRect.content.rect.height;
			_scrollRect.enabled = enabledScroll;
			_scrollSwitchButton.gameObject.SetActive(enabledScroll);

			if (enabledScroll)
			{
				_scrollSwitchButtonText.text = LockitKey.CLUES_AND_ANSWERS.Translate();
				HandleScrollValueChanged(Vector2.one);
			}
		}

		private string GetLevelTextWithBoldPhrase(string text, string solution)
		{
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(solution))
				return text;

			var escapedSolution = Regex.Escape(solution);

			var result = Regex.Replace(text,
				escapedSolution,
				$"<b><color=#1D3A62>{solution}</color></b>",
				RegexOptions.IgnoreCase);

			return result;
		}

		private void HandleScrollValueChanged(Vector2 arg0)
		{
			var switchTriggerNormalizedPosition = _scrollRect.GetNormalizedPositionForBottom(_switchTrigger);

			if (switchTriggerNormalizedPosition > _scrollRect.normalizedPosition.y + ScrollNormalizedPositionEpsilon)
			{
				if (!_isOnTop) return;
				_isOnTop = false;
				_scrollSwitchButtonText.text = LockitKey.INTERESTING_FACT.Translate();
				_triangleImage.rectTransform.localScale = _vectorOne;
				_scrollSwitchButton.onClick.RemoveAllListeners();
				_scrollSwitchButton.onClick.AddListener(MoveToBottom);
			}
			else
			{
				if (_isOnTop) return;
				_isOnTop = true;
				_scrollSwitchButtonText.text = LockitKey.CLUES_AND_ANSWERS.Translate();
				_triangleImage.rectTransform.localScale = _vectorMinusOne;
				_scrollSwitchButton.onClick.RemoveAllListeners();
				_scrollSwitchButton.onClick.AddListener(MoveToTop);
			}
		}

		private void CreateAnswerAndQuestionViews(RepeatedField<ThemeLevelWord> levelWords,
												  bool isNineOrMoreSymbolsInAnswer)
		{
			var prefab = isNineOrMoreSymbolsInAnswer
							 ? _answerAndQuestionViewBigPresetPrefab
							 : _answerAndQuestionViewPrefab;

			foreach (var data in levelWords)
			{
				var view = Instantiate(prefab, _answerBlockContent);
				view.Init(data.Question, data.Word);
				_answerAndQuestionViews.Add(view);
			}

			_scrollRect.verticalNormalizedPosition = 1;
		}

		private void MoveToBottom()
		{
			if (_isOnTop) return;
			_moveTween?.Kill();

			_moveTween = _scrollRect
				.DOVerticalNormalizedPos(1, 0.3f);
		}

		public void MoveToTop()
		{
			if (!_isOnTop) return;
			_moveTween?.Kill();

			_moveTween = _scrollRect
				.DOVerticalNormalizedPos(0, 0.3f);
		}

		private void SetButtonText()
		{
			_continueButtonTitleTMP.text = ButtonTitleNext.Translate();
		}

		private void OnClickContinueButton()
		{
			_audioManager.Sfx.StopAll();
			_audioManager.Sfx.Play(AudioKeys.click);
			_contentCanvasGroup.blocksRaycasts = false;
		}

		public void SetBlockRaycasts(bool value)
		{
			_contentCanvasGroup.blocksRaycasts = value;
		}

		public override void OnStartShow()
		{
			base.OnStartShow();
			_flagsAnimator.ShowAsync(_canvas.GetCancellationTokenOnDestroy()).Forget();
		}

		public override void OnShowed()
		{
			base.OnShowed();
			OnOpenedWindow?.Invoke();

			if (!_isTutorialLevel) return;
			PlayAnimationForButton().Forget();
		}

		private async UniTask PlayAnimationForButton()
		{
			await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			_tutorialShadowButtonImage.gameObject.SetActive(true);

			var scale = _tutorialShadowButtonImage
						.transform.DOScale(new Vector2(1.15f, 1.4f), .8f).SetEase(Ease.InOutQuad)
						.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
							cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			var fade = _tutorialShadowButtonImage.DOFade(0f, .8f).SetEase(Ease.InOutQuad)
												 .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
													 cancellationToken: _canvas.GetCancellationTokenOnDestroy());

			await UniTask.WhenAll(fade, scale);
			_tutorialShadowButtonImage.gameObject.SetActive(false);
		}

		public override void OnStartHide()
		{
			_flagsAnimator.HideAsync(_canvas.GetCancellationTokenOnDestroy(), 0.05f).Forget();
			DefaultHintCurrencyManager.UpdateVisible();
			base.OnStartHide();

			_contentCanvasGroup.blocksRaycasts = false;
		}

		public override void OnHided()
		{
			base.OnHided();

			ResetView();
		}

		private void ResetView()
		{
			_buttonRectTransform.SetAnchorPositionY(ButtonPosY + Offset);

			_continueButtonImageIcon.SetActive(false);
		}

		private void PlayAudioClickButton() => _audioManager?.Sfx.Play(AudioKeys.click);
		
#if RT_DEV && CHEATS
		public async UniTask WaitForReady_CheatAsync()
		{
			await UniTask.DelayFrame(2, cancellationToken: _canvas.GetCancellationTokenOnDestroy());
			Canvas.ForceUpdateCanvases();
		}

		public async UniTask ScrollDown_CheatAsync()
		{
			await WaitForReady_CheatAsync();
			_moveTween?.Kill();
			_scrollRect.verticalNormalizedPosition = 0f;
			HandleScrollValueChanged(_scrollRect.normalizedPosition);
			Canvas.ForceUpdateCanvases();
			await UniTask.NextFrame(cancellationToken: _canvas.GetCancellationTokenOnDestroy());
		}

		public async UniTask WaitForTutorialButtonState_CheatAsync()
		{
			await UniTask.Delay(TimeSpan.FromSeconds(1.2f), cancellationToken: _canvas.GetCancellationTokenOnDestroy());
		}
#endif

		private void OnDestroy()
		{
			OnOpenedWindow = null;
			_continueButton.onClick.RemoveAllListeners();
			_shareButton.onClick.RemoveAllListeners();
			_scrollSwitchButton.onClick.RemoveAllListeners();
		}
	}
}
