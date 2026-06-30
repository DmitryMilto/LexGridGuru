using System;
using System.Collections.Generic;
using System.Linq;
using Client.Protobuf;
using Client.Scripts.Animations;
using Client.Scripts.Data;
using Client.Scripts.Gameplay;
using Client.UI.Buttons;
using Client.UI.Elements.TopPanels;
using ClientMigration.Scripts.UI.Elements;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools.Extensions;
using Severex.Core.UI.Windows;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Screen = Severex.Core.Screen.Screen;
using UIExtensions = Client.Tools.Extensions.UIExtensions;

namespace Client.Windows
{
	// todo: think about: maybe move some logic from window to ACommonGameplay?
	public class GameWindow : BaseGameWindow, IScaleCorrectable
	{
		[SerializeField] private Button _howToPlayButton;
		[SerializeField] private ConfettiAnimation _confettiAnimation;

		[SerializeField] private GameTopPanel _topPanel;

		[SerializeField] protected LevelPhraseView _levelPhraseView;
		[SerializeField] protected ScrollRect _scrollRect;
		[SerializeField] protected KeyboardView _keyboardView;

		[SerializeField] private GameplayScrollElement _scrollElementDefaultPresetPrefab;
		[SerializeField] protected GameplayScrollElement _scrollElementBigPresetPrefab;
		[SerializeField] private List<GameplayScrollElement> _scrollElements;
		[SerializeField] private GameWindowSeparator _separatorPrefab;

		[SerializeField] protected RectTransform _scrollContent;
		[SerializeField] private RectTransform _scrollContainer;
		[SerializeField] protected Caret _caret;
		[SerializeField] protected ButtonWithBadge _hintButton;
		[SerializeField] private ButtonWithBadge _noAdsButton;
		[SerializeField] private ButtonWithBadge _shopButton;
		[SerializeField] private OneHandPanel _oneHandPanel;
		[SerializeField] private RectTransform _buttonsOffsetForScroll;
		[SerializeField] private Canvas _phraseCanvas;
		[SerializeField] private HintAnimation _hintAnimation;

#if RT_DEV || UNITY_EDITOR
		[FormerlySerializedAs("_cheatButton")] [SerializeField]
		private Button _debugCompleteButton;
#endif

		private Dictionary<int, List<WordLetterView>> _allLetterViews;
		private Dictionary<int, List<WordLetterView>> _allScrollLetterViews;
		private List<IWordContainer> _allWordContainersViews;

		private List<RectTransform> _scrollElementRects;

		public event Action<IWordContainer> OnWordFilled;
		public event Action<WordLetterView> OnLetterSelected;
		public event Action<IWordContainer> OnWordSelected;
		public event Action<FontSize> OnFontChanged;
		public event Action<GameplayScrollElement> OnScrollSelected;
		public event Action OnPlaySoundLetterClicked;
		public event Action OnPlaySoundForWordSelected;

		private GameplayScrollElement _currentScrollElement;
		private FontSize _fontSize;
		private bool _isNineOrMoreSymbolsInAnswer;

		public Button HowToPlayButton => _howToPlayButton;
		public ButtonWithBadge HintButton => _hintButton;
		public ButtonWithBadge ShopButton => _shopButton;
		public ButtonWithBadge NoAdsButton => _noAdsButton;
		public Button SettingsButton => _topPanel.SettingsButton;
		public GameTopPanel TopPanel => _topPanel;
		public KeyboardView KeyboardView => _keyboardView;
		public List<IWordContainer> AllWordsContainers => _allWordContainersViews;
		public List<GameplayScrollElement> AllScrollElements => _scrollElements;
		public List<PhraseWordViewContainer> AllPhraseWordsContainers => _levelPhraseView.AllWordsViewContainers;
		public Dictionary<int, List<WordLetterView>> AllLetterViews => _allLetterViews;
		public Dictionary<int, List<WordLetterView>> AllScrollLetterViews => _allScrollLetterViews;
		public Dictionary<int, WordLetterView> AllLetterViewsByProgressId { get; private set; }
		public OneHandPanel OneHandPanel => _oneHandPanel;

		public HintAnimation HintAnimation => _hintAnimation;
#if RT_DEV
		public Button DebugCompleteButton => _debugCompleteButton;
		public event Action OnCheatUpdate;

		private void Update()
		{
			OnCheatUpdate?.Invoke();

			if (Input.GetKeyUp(KeyCode.A))
			{
				PlayConfettiAnimationAsync().Forget();
			}
		}

		private void Awake()
		{
			_debugCompleteButton?.gameObject.SetActive(true);
		}
#endif

#if RT_DEV && CHEATS
		public void SetDebugCompleteButtonVisible_Cheat(bool isVisible)
		{
			_debugCompleteButton?.gameObject.SetActive(isVisible);
		}
#endif

		public virtual void Initialize(ThemeLevel level, DefaultLevelData levelData, int countOfLetters,
									   FontSize fontSize, bool isWidgetActive)
		{
			_fontSize = fontSize;
			_allLetterViews = new(countOfLetters);
			_allScrollLetterViews = new(countOfLetters);
			AllLetterViewsByProgressId = new Dictionary<int, WordLetterView>(countOfLetters);

			_isNineOrMoreSymbolsInAnswer = levelData.IsNineOrMoreSymbolsInAnswer;
			CreateScrollElements(level.Words.Count, _fontSize, levelData.IsNineOrMoreSymbolsInAnswer);
			InitQuestions(level, levelData.QuestionDataList);
			InitPhraseView(levelData.Solution, levelData.CountOfKeyboardRows);
			FillAllLetters();
			FillAllWords();
			CorrectSizeIfRequired(ElementSizeHelper.ScaleFactor);
			TopPanel?.MistakeWidget?.gameObject.SetActive(isWidgetActive);
		}

		protected virtual async UniTask SetScrollState()
		{
			await UniTask.Yield(this.GetCancellationTokenOnDestroy());
			var contentFits = _scrollRect.content.rect.height <= ((RectTransform)_scrollRect.transform).rect.height;

			_scrollRect.enabled = !contentFits;
			_scrollRect.verticalScrollbar.gameObject.SetActive(!contentFits);
			_scrollRect.content.anchoredPosition = Vector2.zero;
		}

		private void InitPhraseView(List<List<WordData>> solution, int countOfKeyboardRows)
		{
			_levelPhraseView.Init(solution, countOfKeyboardRows);

			void CallOnWordSelected(IWordContainer wordView)
			{
				_currentScrollElement = null;
				UnHighlightAllScrollElements();
				OnWordSelected?.Invoke(wordView);
			}

			_levelPhraseView.OnLetterSelected += CallLetterSelected;
			_levelPhraseView.OnWordFilled += CallOnWordFilled;
			_levelPhraseView.OnWordSelected += CallOnWordSelected;
			_levelPhraseView.OnPlayTapSound += CallOnPlayTapSound;
		}

		private void FillAllLetters()
		{
			foreach (var scrollElement in _scrollElements)
			{
				foreach (var letterView in scrollElement.AnswerLetterViews)
				{
					if (letterView.Index == 0) continue;

					AddLetterToGroup(_allLetterViews, letterView);
					AddLetterToGroup(_allScrollLetterViews, letterView);

					if (letterView.ProgressId >= 0)
						AllLetterViewsByProgressId[letterView.ProgressId] = letterView;
				}
			}

			foreach (var letterView in _levelPhraseView.AllLetters)
			{
				AddLetterToGroup(_allLetterViews, letterView);

				if (letterView.ProgressId >= 0)
					AllLetterViewsByProgressId[letterView.ProgressId] = letterView;
			}
		}

		private static void AddLetterToGroup(Dictionary<int, List<WordLetterView>> groups, WordLetterView letterView)
		{
			if (!groups.TryGetValue(letterView.Index, out var letterViews))
			{
				letterViews = new List<WordLetterView>();
				groups[letterView.Index] = letterViews;
			}

			letterViews.Add(letterView);
		}

		private void FillAllWords()
		{
			_allWordContainersViews = new List<IWordContainer>(_scrollElements.Count);

			foreach (var scrollElement in _scrollElements)
			{
				_allWordContainersViews.Add(scrollElement);
			}

			foreach (var wordContainer in _levelPhraseView.AllWordsViewContainers)
			{
				_allWordContainersViews.Add(wordContainer);
			}
		}

		private void InitQuestions(ThemeLevel level, List<QuestionData> questions)
		{
			if (questions.Count != _scrollElements.Count)
			{
				Debug.LogError(
					$"Questions count {level.Words.Count} does not match scroll elements count {_scrollElements.Count}");

				return;
			}

			for (int i = 0; i < level.Words.Count; i++)
			{
				var scrollElement = _scrollElements[i];

				void HandleScrollElementSelectedByLetterClick(WordLetterView letterView)
				{
					if (_currentScrollElement == scrollElement) return;
					_levelPhraseView.SetCurrentWordToNull();
					UnHighlightAllScrollElements();
					OnWordSelected?.Invoke(scrollElement);
					scrollElement.Highlight();
					_currentScrollElement = scrollElement;
					OnScrollSelected?.Invoke(scrollElement);
				}

				scrollElement.Init(questions[i], ElementSizeHelper.ScaleFactor);
				scrollElement.OnLetterSelected += CallLetterSelected;
				scrollElement.OnLetterSelected += HandleScrollElementSelectedByLetterClick;
				scrollElement.OnPlayTapSound += CallOnPlayTapSound;
				scrollElement.OnWordFilled += CallOnWordFilled;
			}
		}

		private void UnHighlightAllScrollElements()
		{
			foreach (var wordContainer in _allWordContainersViews)
			{
				wordContainer.UnHighlight();
			}
		}

		private void SelectScrollElement(GameplayScrollElement scrollElement)
		{
			if (_currentScrollElement != scrollElement) OnPlaySoundForWordSelected?.Invoke();

			scrollElement.Highlight();
			var wordView = scrollElement.WordView;

			for (var i = 0; i < wordView.LetterViews.Count; i++)
			{
				var letter = wordView.LetterViews[i];

				if ((wordView.Filled && !letter.IsResolved) || (letter.IsEmpty && !letter.IsResolved))
				{
					wordView.SelectLetter(i);

					return;
				}
			}

			wordView.SelectLetter(0);
		}

		private void CallLetterSelected(WordLetterView wordLetterView)
		{
			OnLetterSelected?.Invoke(wordLetterView);
			_caret.SetToLetter(wordLetterView);
			wordLetterView.DisableQuestionIcon();
		}

		private void CallOnWordFilled(IWordContainer wordView) => OnWordFilled?.Invoke(wordView);
		private void CallOnPlayTapSound() => OnPlaySoundLetterClicked?.Invoke();

		private GameplayScrollElement GetScrollElementPrefab(bool isNineOrMoreSymbolsInAnswer)
		{
			if (_fontSize != FontSize.Default || isNineOrMoreSymbolsInAnswer)
				return _scrollElementBigPresetPrefab;

			return _scrollElementDefaultPresetPrefab;
		}

		private void CreateScrollElements(int count, FontSize fontType, bool isNineOrMoreSymbolsInAnswer = false)
		{
			var prefab = GetScrollElementPrefab(isNineOrMoreSymbolsInAnswer);
			GameWindowSeparator lastSeparator = null;
			GameWindowSeparator separator = null;
			_scrollElementRects = new List<RectTransform>(count);

			for (var i = 0; i < count; i++)
			{
				var element = Instantiate(prefab, _scrollContent);
				element.gameObject.SetActive(true);
				element.ChangeFontSize(ChangeFontHelper.FONT_SIZE_MAPPING[fontType]);
				element.CorrectSizeIfRequired(ElementSizeHelper.ScaleFactor);
				_scrollElements.Add(element);
				_scrollElementRects.Add(element.transform as RectTransform);

				if (i != count - 1)
					separator = Instantiate(_separatorPrefab, _scrollContent);

				element.SetSeparators(lastSeparator, separator);
				lastSeparator = separator;
				separator = null;
			}

			_buttonsOffsetForScroll.SetParent(_scrollContent);
		}

		public bool SetLetterSymbol(WordLetterView letterView, string letter)
		{
			if (letterView == null || letterView.IsResolved || letterView.IsInputBlocked ||
				string.IsNullOrEmpty(letter))
				return false;

			letterView.SetLetterSymbol(letter[0]);

			return true;
		}

		public bool RemoveLetterSymbol(WordLetterView letterView)
		{
			if (letterView == null || letterView.IsResolved) return false;

			var symbolWasDeleted = letterView.RemoveSymbol();

			if (symbolWasDeleted)
			{
				DisableRedHighlightIfRequired();
			}

			return symbolWasDeleted;
		}

		public void DisableRedHighlightIfRequired()
		{
			foreach (var scrollElement in _scrollElements)
			{
				if (!scrollElement.RedHighlightIsEnable) continue;
				if (scrollElement.WordView.HasIncorrectLetters) continue;
				scrollElement.DisableRedHighlight();
			}
		}

		public void HighlightAllLetterWithIndex(int index)
		{
			if (_allLetterViews.TryGetValue(index, out var letterViews))
			{
				foreach (var letterView in letterViews)
				{
					letterView.Highlight();
				}
			}
		}

		public void UnHighlightAllLetterWithIndex(int index)
		{
			if (_allLetterViews.TryGetValue(index, out var letterViews))
			{
				foreach (var letterView in letterViews)
				{
					letterView.UnHighlight();
				}
			}
		}

		public void SetLetterViewComplete(WordLetterView letterView) => letterView?.SetComplete();

		public void SetLetterViewCorrect(WordLetterView letterView) => letterView?.SetCorrect();

		public bool TryFinalizeLetterIndex(int index, bool animate = true)
		{
			if (!_allLetterViews.TryGetValue(index, out var letterViews)) return false;
			if (!letterViews.All(x => x.IsResolved)) return false;

			var newlyCompletedLetters = new List<WordLetterView>();

			foreach (var letterView in letterViews)
			{
				if (!letterView.IsComplete)
					newlyCompletedLetters.Add(letterView);

				SetLetterViewComplete(letterView);
			}

			if (!animate) return true;

			foreach (var letterView in newlyCompletedLetters)
			{
				letterView.AnimateCompleteAsync().Forget();
			}

			return true;
		}

		public void FinalizeCompletedLetterGroups()
		{
			foreach (var keyValuePair in _allLetterViews)
			{
				TryFinalizeLetterIndex(keyValuePair.Key, false);
			}
		}

		public bool TryGetLetterViewByProgressId(int progressId, out WordLetterView letterView) =>
			AllLetterViewsByProgressId.TryGetValue(progressId, out letterView);

		public void InitSelectElement(IWordContainer wordContainer, int letterIndex)
		{
			wordContainer.WordView.SelectLetter(letterIndex);
			_caret.StartAnimation();

			if (wordContainer is GameplayScrollElement gameplayScrollElement)
				ScrollToElementIfRequired(gameplayScrollElement);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();

			OnWordFilled = null;
			OnLetterSelected = null;
			OnWordSelected = null;
			OnFontChanged = null;
			OnScrollSelected = null;
			OnPlaySoundForWordSelected = null;
			OnPlaySoundLetterClicked = null;
#if RT_DEV
			OnCheatUpdate = null;
			_debugCompleteButton?.onClick.RemoveAllListeners();
#endif
			HintButton?.onClick.RemoveAllListeners();
			ShopButton?.onClick.RemoveAllListeners();
			NoAdsButton?.onClick.RemoveAllListeners();
			HowToPlayButton?.onClick.RemoveAllListeners();
			_caret.KillTween();
			_scrollElementRects?.Clear();
			_allScrollLetterViews?.Clear();
			AllLetterViewsByProgressId?.Clear();
			_scrollElements = null;
		}

		public override Sequence Show()
		{
			if (_phraseCanvas) _phraseCanvas.sortingOrder = _canvas.sortingOrder + 1;
			_topPanel?.LivesCurrencyPanel?.OnActivate();

			return base.Show().OnComplete(() => SetScrollState().Forget());
		}

		public override void OnStartShow()
		{
			base.OnStartShow();
#if CHEATS
			// GameScreenCheats.Build();
#endif
		}

		public override Sequence Hide()
		{
			if (_phraseCanvas)
				_phraseCanvas.sortingOrder = _canvas.sortingOrder - 1;

			_topPanel?.LivesCurrencyPanel?.OnDeactivate();

			return base.Hide();
		}

		public override void OnHided()
		{
			base.OnHided();
#if CHEATS
			// GameScreenCheats.Clear();
#endif
		}

		protected override void OpenExitWindow(Action onExitRequested, Action onExitCanceled)
		{
			_windowsManager.Open<ExitGameWindow>().Initialize(onExitRequested, onExitCanceled);
		}

		public void ResetProgress(DefaultLevelData levelData)
		{
			for (int i = 0; i < _scrollElements.Count; i++)
			{
				var scrollElement = _scrollElements[i];
				scrollElement.ResetProgress(levelData.QuestionDataList[i].WordData);
			}

			var solutionWordData = new List<WordData>(_levelPhraseView.CountOfWords);

			foreach (var wordDataList in levelData.Solution)
			{
				foreach (var wordData in wordDataList)
				{
					solutionWordData.Add(wordData);
				}
			}

			for (var i = 0; i < _levelPhraseView.AllWordsViewContainers.Count; i++)
			{
				var wordsViewContainer = _levelPhraseView.AllWordsViewContainers[i];
				wordsViewContainer.ResetProgress(solutionWordData[i]);
			}

			SelectScrollElement(_scrollElements[0]);
		}

		public void ChangeFontOnScrollElements(FontSize fontSize)
		{
			if (_fontSize == fontSize) return;

			bool NeedToChangePreset() =>
				(_fontSize == FontSize.Default && fontSize != FontSize.Default) ||
				(_fontSize != FontSize.Default && fontSize == FontSize.Default);

			var needToChangePreset = NeedToChangePreset() && _isNineOrMoreSymbolsInAnswer == false;

			foreach (var scrollElement in _scrollElements)
			{
				if (needToChangePreset)
					scrollElement.SetPreset(fontSize != FontSize.Default);

				scrollElement.ChangeFontSize(ChangeFontHelper.FONT_SIZE_MAPPING[fontSize]);
			}

			_fontSize = fontSize;
			OnFontChanged?.Invoke(fontSize);
			SetScrollState().Forget();
		}

		public void CorrectCaretPosition(RectTransform letterRectTransform, bool isLetterEmpty) =>
			_caret.CorrectCaretPosition(letterRectTransform, isLetterEmpty);

		public async UniTask PlayConfettiAnimationAsync() =>
			await _confettiAnimation.ShowAsync(this.GetCancellationTokenOnDestroy());

		protected virtual void ScrollToElementIfRequired(GameplayScrollElement scrollElement)
		{
			if (scrollElement == null) return;

			UIExtensions.MoveScrollToElementAsync(_scrollRect, _scrollContent, _scrollElementRects,
				scrollElement.WordView.WordIndex, this.GetCancellationTokenOnDestroy(), true).Forget();
		}

		public void ScrollToSelectedGameplayElementIfRequired(GameplayScrollElement scrollElement) =>
			ScrollToElementIfRequired(scrollElement);

		public void ScrollToSelectedPhraseElementIfRequired(PhraseWordViewContainer phraseWordViewContainer) =>
			_levelPhraseView.ScrollToSelectedPhraseElementIfRequired(phraseWordViewContainer);

		public void SetGraphicsRaycasterEnabled(bool value) => _canvasRaycaster.enabled = value;

		public void ScrollToTopInstantly() => ScrollToElementIfRequired(_scrollElements[0]);

#if RT_DEV && CHEATS
		public void ApplyScreenshotState_Cheat(bool showNoAdsButton, bool showOneHandPanel, int visibleLivesCount,
											   int mistakesCount, bool showMistakeWidget = true)
		{
			NoAdsButton?.gameObject.SetActive(showNoAdsButton);
			OneHandPanel?.gameObject.SetActive(showOneHandPanel);

			if (TopPanel?.LivesCurrencyPanel != null)
			{
				TopPanel.LivesCurrencyPanel.ApplyScreenshotState_Cheat(visibleLivesCount);
			}

			if (TopPanel?.MistakeWidget != null)
			{
				TopPanel.MistakeWidget.gameObject.SetActive(showMistakeWidget);

				if (showMistakeWidget)
				{
					TopPanel.MistakeWidget.SetMistakesCount(mistakesCount);
				}
				else
				{
					TopPanel.MistakeWidget.Reset();
				}
			}
		}
#endif

		public void UnHighlightAfterWin(int wordIndex)
		{
			UnHighlightAllScrollElements();
			UnHighlightAllLetterWithIndex(wordIndex);
			_caret.KillTween();
			_caret.gameObject.SetActive(false);
		}

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;

			if (_hintButton) CorrectSize(_hintButton.transform as RectTransform);
			if (_shopButton) CorrectSize(_shopButton.transform as RectTransform);

			if (_noAdsButton)
				CorrectSizeAndOffset(_noAdsButton.transform as RectTransform, _shopButton.transform as RectTransform);

			if (_oneHandPanel && _oneHandPanel.enabled)
				CorrectSizeAndOffset(_oneHandPanel.transform as RectTransform, _noAdsButton.transform as RectTransform,
					-1);

			void CorrectSizeAndOffset(RectTransform target, RectTransform objectForOffset, int direction = 1)
			{
				var newOffset = objectForOffset.rect.width * scaleFactor - objectForOffset.rect.width;

				CorrectSize(target);
				target.SetAnchorPositionX(target.anchoredPosition.x + newOffset * direction);
			}

			void CorrectSize(RectTransform targetRectTransform)
			{
				targetRectTransform.localScale *= scaleFactor;
			}
		}
	}

	public static class ElementSizeHelper
	{
		private const float DEFAULT_LAYOUT_HEIGHT = 2436;
		private const float DEFAULT_LAYOUT_WIDTH = 1125;

		private const float THRESHOLD_VALUE_FOR_SCALE = 0.25f;

		private static float _scaleIndex = 1f;
		private static bool _needToChangeSize;

		public static float ScaleFactor
		{
			get
			{
				if (Screen.IsTablet() || !_needToChangeSize) return 1f;

				return _scaleIndex;
			}
		}

		public static void Init()
		{
			// if (Severex.Core.Screen.Screen.IsTablet()) return;
			var defaultScaleIndex = DEFAULT_LAYOUT_HEIGHT / DEFAULT_LAYOUT_WIDTH;
			var currentScaleIndex = (float)UnityEngine.Screen.height / UnityEngine.Screen.width;

			_needToChangeSize = defaultScaleIndex - currentScaleIndex >= THRESHOLD_VALUE_FOR_SCALE;
			_scaleIndex = defaultScaleIndex / currentScaleIndex;
		}

		public static float GetNewWidth(float originalWidth)
		{
			if (Screen.IsTablet() || !_needToChangeSize) return originalWidth;
			var newWidth = originalWidth * ScaleFactor;

			return newWidth;
		}

		public static void ScaleOffsets(RectTransform element, float scaleFactor)
		{
			element.offsetMax =
				new Vector2(element.offsetMax.x * scaleFactor,
					element.offsetMax.y * scaleFactor);

			element.offsetMin =
				new Vector2(element.offsetMin.x * scaleFactor,
					element.offsetMin.y * scaleFactor);
		}
	}
}
