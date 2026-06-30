using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Localizations;
using Client.Protobuf;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Services;
using Client.Windows;
using ClientMigration.Scripts;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Google.Protobuf.Collections;
using Modules.Tutorial;
using Severex.Ads;
using Severex.Analytics.Services;
using Severex.Core.Audio;
using Severex.Core.GameLifecycle.Gameplay;
using Severex.Core.Lives;
using Severex.Core.Tools;
using Severex.Core.Windows;
using Severex.Vibration;
using UnityEngine;
using VContainer;

namespace Client.Scripts.Gameplay
{
	public abstract class ACommonGameplay : AGameplay
	{
		public IAdsController AdsController;
		protected AudioManager _audioManager;
		protected IVibrationManager _vibrationManager;
		protected UserDataService UserDataService;
		protected CurrentLevelProgressDataService CurrentLevelProgressDataService;
		protected CurrentLevelMistakesService CurrentLevelMistakesService;
		private SettingsService _settingsService;
		private DynamicInterstitialDelayService _dynamicInterstitialDelayService;
		private LevelAdBreakService _levelAdBreakService;
		protected CommonGameplayProgressFiller ProgressFiller;
		private DefaultHintCurrencyManager _defaultHintCurrencyManager;
		private KeyboardTypeChangeService _keyboardTypeChangeService;
		private DeepLinkDataService _deepLinkDataService;
		protected GameOnboardingAnalytics _gameOnboardingAnalytics;
		protected OnboardingAnalytics _onboardingAnalytics;
		private GameplayProgressionAnalytics _gameplayProgressionAnalytics;
		private LifeSpendAnalyticsService _lifeSpendAnalyticsService;
		private LivesController _livesController;
		private WindowsManager _windowsManager;
		protected TutorialDataService _tutorialDataService;
		private NotEnoughLivesWindowOpenService _notEnoughLivesWindowOpenService;
		private TutorialModule _tutorialModule;

		protected GameWindow GameWindow;
		protected LettersMapping LettersMapping;
		protected abstract ThemeLevelProgressData LevelProgressData { get; set; }

		protected int CurrentLetterIndex = 0;
		protected WordView CurrentWord;
		protected IWordContainer CurrentWordContainer;

		protected WordsValidator WordsValidator;
		protected IncorrectSoundValidator IncorrectSoundValidator;
		protected KeyboardButtonsStateController KeyboardButtonsStateController;

		private int _fontSize;
		private DefaultLevelData _levelData;
		protected HintNotificationHelper HintNotificationHelper;
		private ShopService _shopService;
		private AlertPopupsBehaviorService _alertPopupBehaviorService;

		protected int CountOfWordsInLevel = 0;
		protected WordLetterView CurrentLetter;
		private bool _completed;
		private int _restartsCountSnapshot;
		protected abstract int CountOfRestartsForLevel { get; }

		protected virtual bool HighlightCellsSelectionEnabled =>
			UserDataService.UserData.HighlightCellsSelectionEnabled;

		private event Action OnWordCompletedInLevel;
		private event Action OnLetterGroupCompletedInLevel;

#if RT_DEV
		public ThemeLevel DebugLevel { get; set; }
#endif

		[Inject]
		public void Construct(UserDataService userDataService,
							  SettingsService settingsService,
							  CurrentLevelProgressDataService currentLevelProgressDataService,
							  CurrentLevelMistakesService currentLevelMistakesService,
							  DynamicInterstitialDelayService dynamicInterstitialDelayService,
							  DefaultHintCurrencyManager defaultHintCurrencyManager,
							  AudioManager audioManager,
							  IVibrationManager vibrationManager,
							  HintNotificationHelper hintNotificationHelper,
							  ShopService shopService,
							  AlertPopupsBehaviorService alertPopupsBehaviorService,
							  DeepLinkDataService deepLinkDataService,
							  WindowsManager windowsManager,
							  GameplayProgressionAnalytics gameplayProgressionAnalytics,
							  GameOnboardingAnalytics gameOnboardingAnalytics,
							  OnboardingAnalytics onboardingAnalytics,
							  LifeSpendAnalyticsService lifeSpendAnalyticsService,
							  LivesController livesController,
							  NotEnoughLivesWindowOpenService notEnoughLivesWindowOpenService,
							  TutorialDataService tutorialDataService,
							  IAdsController adsController,
							  TutorialModule tutorialModule)
		{
			UserDataService = userDataService;
			_settingsService = settingsService;
			CurrentLevelProgressDataService = currentLevelProgressDataService;
			CurrentLevelMistakesService = currentLevelMistakesService;
			_dynamicInterstitialDelayService = dynamicInterstitialDelayService;
			_defaultHintCurrencyManager = defaultHintCurrencyManager;
			_audioManager = audioManager;
			_vibrationManager = vibrationManager;
			HintNotificationHelper = hintNotificationHelper;
			_shopService = shopService;
			_alertPopupBehaviorService = alertPopupsBehaviorService;
			_deepLinkDataService = deepLinkDataService;
			_windowsManager = windowsManager;
			_gameOnboardingAnalytics = gameOnboardingAnalytics;
			_gameplayProgressionAnalytics = gameplayProgressionAnalytics;
			_onboardingAnalytics = onboardingAnalytics;
			_lifeSpendAnalyticsService = lifeSpendAnalyticsService;
			_livesController = livesController;
			_notEnoughLivesWindowOpenService = notEnoughLivesWindowOpenService;
			_tutorialDataService = tutorialDataService;
			AdsController = adsController;
			_tutorialModule = tutorialModule;
		}

		public override void OnLoaded()
		{
			_completed = false;
			_restartsCountSnapshot = CountOfRestartsForLevel;
			GameWindow = GetGameWindow();
			CurrentLevelMistakesService.UpdateActiveState();
			ProgressFiller.Init(GameWindow, LettersMapping);
			KeyboardButtonsStateController.Init(GameWindow);
			FillProgressIfRequired();

			_levelAdBreakService ??=
				new LevelAdBreakService(_dynamicInterstitialDelayService, _windowsManager, AdsController);

			_levelAdBreakService.ResetLevelSession(GameWindow.AllScrollElements, GameWindow.AllPhraseWordsContainers);
			AddListeners();
			ProgressFiller.SetCaretToPosition(LevelProgressData);
			HandlerChangeFreeHint(_shopService.IsFreeHintAvailable);
			ActivateHintButton();
			SetHintForBadgeText(_defaultHintCurrencyManager.Get());

			base.OnLoaded();

			DDebug.Log($"[Loading] Ready to play - {Time.realtimeSinceStartup}");

			_gameOnboardingAnalytics.SendOnboardingGameStart(UserDataService.CompletedLevelsCount);
			HandleGameplayOneHandNavigationChanged(UserDataService.UserData.OneHandEnabled);
		}

		public virtual void Init(GameLoopArgs payload) // Before OnLoaded
		{
			var scrollWords = payload.ScrollWords ?? new List<string>();
			var phraseWords = payload.PhraseWords ?? new List<string>();

			LettersMapping = payload.LettersMapping;
			WordsValidator ??= new WordsValidator();
			KeyboardButtonsStateController ??= new KeyboardButtonsStateController();
			WordsValidator.Init(scrollWords, phraseWords);
			IncorrectSoundValidator ??= new IncorrectSoundValidator();
			var totalWordsCount = scrollWords.Count + phraseWords.Count;
			IncorrectSoundValidator.Init(totalWordsCount);
			CountOfWordsInLevel = payload.Level.Words.Count;
			ProgressFiller ??= new CommonGameplayProgressFiller(WordsValidator, IncorrectSoundValidator);
			_levelData = payload.LevelData;
#if RT_DEV
			DebugLevel = payload.Level;
#endif
		}

		protected abstract GameWindow GetGameWindow();
		protected abstract void CompleteLevelAndSave();
#if RT_DEV
		protected abstract void CheatComplete();
		protected abstract void DebugCompleteLevel();
#endif

		protected virtual void AddListeners()
		{
			GameWindow.KeyboardView.OnClick += CallOnButtonClick;
			GameWindow.KeyboardView.OnButtonUp += SetLetterSymbol;
			GameWindow.KeyboardView.OnButtonUp += CheckTutorialReadiness;
			GameWindow.KeyboardView.OnBackspaceButtonClick += RemoveLetterVoid;

			GameWindow.OnWordFilled += WordFilled;

			GameWindow.OnLetterSelected += SetIndex;
			GameWindow.OnPlaySoundLetterClicked += () => _audioManager?.Sfx.Play(AudioKeys.click);
			GameWindow.OnPlaySoundForWordSelected += CallOnButtonClick;
			GameWindow.OnWordSelected += SetWord;
			GameWindow.OnFontChanged += UpdateFontSize;
			GameWindow.OnScrollSelected += SetQuestionForNotification;
			GameWindow.HowToPlayButton.onClick.AddListener(() => _tutorialDataService.OpenTutorialPopup("level"));

			GameWindow.OneHandPanel.AddListeners(() =>
				{
					CallOnButtonClick();
					MoveTo(1);
				},
				() =>
				{
					CallOnButtonClick();
					MoveTo(-1);
				});

			WordsValidator.OnAllWordsValidated += OnWin;

#if RT_DEV && CHEATS
			GameWindow.OnCheatUpdate += CheatComplete;
			GameWindow.DebugCompleteButton?.onClick.AddListener(DebugCompleteLevel);
#endif
			GameWindow.SettingsButton.onClick.AddListener(OpenSettingsWindow);
			GameWindow.HintButton.onClick.AddListener(SpendHint);
			GameWindow.ShopButton.onClick.AddListener(OpenShopWindow);
			GameWindow.NoAdsButton.onClick.AddListener(BuyNoAds);

			_shopService.OnChangeFreeHint += HandlerChangeFreeHint;
			_shopService.OnChangedNoAds += SetAdsButtonVisible;
			_deepLinkDataService.OnDeepLinkReceived += HandlerDeepLinkOpenSetting;
			_defaultHintCurrencyManager.Data.OnVisibleChanged += ChangedCurrencyValue;
			AddListenersForMistakeAndLifeWidgets();
			AddListenersForLevelAdBreak();
		}

		private void BuyNoAds() => _shopService.BuyNoAds(GameConstants.PurchasePlacement.RemoveAdsGameButton);

		protected virtual void AddListenersForMistakeAndLifeWidgets()
		{
			CurrentLevelMistakesService.OnMistakesChanged += GameWindow.TopPanel.MistakeWidget.SetMistakesCount;
			CurrentLevelMistakesService.OnMistakesLimitReached += OpenMistakeLimitPopover;
		}

		protected virtual void OpenShopWindow()
		{
			_audioManager?.Sfx.Play(AudioKeys.click);
			_shopService.OpenShopWindow("level");
		}

		protected void CallOnButtonClick() => _audioManager?.Sfx.Play(AudioKeys.click);
		private void CheckTutorialReadiness(string letter)
		{
			if (_completed) return;
			_tutorialModule.CheckTutorials();
		}

		protected virtual void ChangedCurrencyValue(int currency)
		{
			SetHintForBadgeText(currency);
		}

		private void HandlerChangeFreeHint(bool isAvailable)
		{
			DDebug.Log($"[Gameplay] Free hint available: {isAvailable}");

			if (isAvailable)
			{
				GameWindow.ShopButton?.EnableBadge();
			}
			else
			{
				GameWindow.ShopButton?.DisableBadge();
			}
		}

		private void UpdateFontSize(FontSize fontSize)
		{
			UserDataService.UpdateFontSize(fontSize);
			UserDataService.SaveUserDataAsync().Forget();
		}

		protected virtual void RemoveListener()
		{
			DDebug.Log($"[Gameplay] Unsubscribe called");
			_shopService.OnChangedNoAds -= SetAdsButtonVisible;
			_shopService.OnChangeFreeHint -= HandlerChangeFreeHint;
			_deepLinkDataService.OnDeepLinkReceived -= HandlerDeepLinkOpenSetting;
			_defaultHintCurrencyManager.Data.OnVisibleChanged -= ChangedCurrencyValue;
			OnWordCompletedInLevel = null;
			OnLetterGroupCompletedInLevel = null;
			CurrentLevelMistakesService.RemoveListeners();
		}

		private void AddListenersForLevelAdBreak()
		{
			if (_levelAdBreakService == null) return;

			OnWordCompletedInLevel += _levelAdBreakService.OnWordCompleted;
			OnLetterGroupCompletedInLevel += _levelAdBreakService.OnLetterGroupCompleted;
		}

		protected override void OnWin()
		{
			CompleteAllNotCompletedWords();
			_completed = true;
			base.OnWin();
			CompleteLevelAndSave();
			GameWindow.UnHighlightAfterWin(CurrentWord.CurrentLetterView.Index);
			RemoveListener();
			GameWindow.SetGraphicsRaycasterEnabled(false);
			HintNotificationHelper.Clear();
			_onboardingAnalytics.SendOnboardingGameNEnd();
			_livesController.OnLevelCompleted();
			CurrentLevelMistakesService.UpdateActiveState();
		}

		private void CompleteAllNotCompletedWords()
		{
			foreach (var wordContainer in GameWindow.AllWordsContainers)
			{
				var wordView = wordContainer.WordView;

				List<WordLetterView> letters;

				if (wordView.Completed)
				{
					letters = wordView.LetterViews;

					foreach (var letterView in letters)
					{
						if (letterView.IsSpecialSymbol || letterView.IsComplete) continue;
						letterView.AnimateCompleteAsync().Forget();
					}

					continue;
				}

				var rightWord = WordsValidator.GetRightWord(wordView.WordIndex);

				if (string.IsNullOrEmpty(rightWord)) continue;

				letters = wordView.LetterViews;
				wordView.SetComplete(rightWord);

				for (var i = 0; i < letters.Count; i++)
				{
					var letterView = letters[i];

					if (letterView.IsSpecialSymbol || letterView.IsComplete)
						continue;

					letterView.AnimateCompleteAsync().Forget();
					GameWindow.SetLetterViewComplete(letterView);
				}

				wordContainer.AnimateWordFilledAsync();
			}

			GameWindow.DisableRedHighlightIfRequired();
		}

		protected override void UpdateDataOnWin()
		{
			base.UpdateDataOnWin();
			SaveProgress(true);
		}

		protected override Sequence CreateWinSequence()
		{
			var s = DOTween.Sequence();
			s.AppendInterval(2F);
			s.InsertCallback(0F, () => { VibrationManager.VibrateIfSupportAndEnabled(VibrationType.HANDHELD); });

			s.InsertCallback(1.2F, () =>
			{
				GameWindow.SetInteractable(true);
				CallWin();
			});

			return s;
		}

		protected virtual void FillProgressIfRequired()
		{
			if (LevelProgressData == null) return;

			if (LevelProgressData.HasProgress)
				ProgressFiller.InitProgress(LevelProgressData);

			GameWindow.FinalizeCompletedLetterGroups();
			KeyboardButtonsStateController.InitFromBoardState();
		}

		private void OpenMistakeLimitPopover()
		{
			CurrentLevelMistakesService.OpenMistakeLimitPopover(HandleMistakesBackToMenu, HandleMistakesRestart,
				GameWindow.TopPanel.LivesWidgets);
		}

		private void HandleMistakesBackToMenu()
		{
			var success = _livesController.TryUse();

			if (success)
			{
				SendLifeSpendAnalytics();
				CurrentLevelMistakesService.ResetMistakes();
				ResetProgress(sendRestartAnalytics: false);
				ExitGameplay(GameConstants.AdsPlacement.MistakesExit);
			}
		}

		private bool HandleMistakesRestart()
		{
			var success = _livesController.TryUse();

			if (!success) return false;

			if (_livesController.Count == 0)
			{
				_notEnoughLivesWindowOpenService.OpenNotEnoughLivesWindow(GameConstants.Analytics.Placements.GameScreen,
					JustClose, RestoreAllLivesCallback,
					CloseAllAndRestart,
					GameWindow.TopPanel.LivesWidgets);

				return false;
			}
			else
			{
				SendLifeSpendAnalytics();
				AdsController.ShowInterstitial(GameConstants.AdsPlacement.MistakesRestart, _ => { RestartLevel(); });

				return true;
			}

			void JustClose()
			{
				_livesController.Add(1);
			}

			void CloseAllAndRestart()
			{
				SendLifeSpendAnalytics();
				_windowsManager.CloseAllPopUps().OnComplete(RestartLevel);
			}

			void RestoreAllLivesCallback()
			{
				_livesController.TryUse();
				CloseAllAndRestart();
			}
		}

		private void HandlerDeepLinkOpenSetting()
		{
			if (_deepLinkDataService.IsAnythingToShow(GameConstants.DeepLinks.SHOP))
			{
				_shopService.OpenShopWindow("notification");
			}
		}

		private void OpenSettingsWindow()
		{
			_settingsService.OpenSettingsWindow(Place.GameWindow);
			_settingsService.OnRestartLevelButtonClicked += RestartLevelButtonClicked;
			_settingsService.OnChangeFontSizeButtonClicked += ChangeScrollElementsSize;
			_settingsService.OnChangeKeyboardTypeButtonClicked += ChangeKeyboardType;
			_settingsService.OnGameplayHighlightCellsChanged += HandleGameplayHighlightCellsChanged;
			_settingsService.OnGameplayOneHandNavigationToggleChangeState += HandleGameplayOneHandNavigationChanged;
		}

		private void ChangeScrollElementsSize(FontSize fontSize)
		{
			GameWindow.ChangeFontOnScrollElements(fontSize);
		}

		private void ChangeKeyboardType(KeyboardType type)
		{
			var keyboardSymbols = KeyboardData.GetKeyboardSymbols(AppLocalization.GetCurrentLanguageString(), type);
			GameWindow.KeyboardView.ChangeKeyboardType(keyboardSymbols);
			RefreshKeyboardStateAfterTypeChange();
		}

		private void RefreshKeyboardStateAfterTypeChange()
		{
			KeyboardButtonsStateController.Reset();
			GameWindow.KeyboardView.ResetAllButtonStates();
			KeyboardButtonsStateController.InitFromBoardState();
		}

		private bool ValidateWordAfterFilling(IWordContainer wordViewContainer)
		{
			var wordView = wordViewContainer.WordView;
			var word = WordsValidator.ValidateWordAndCorrect(wordView.WordIndex, wordView);

			if (word == null) return false;

			wordView.SetComplete(word);
			GameWindow.DisableRedHighlightIfRequired();

			return true;
		}

		protected void WordFilled(IWordContainer wordViewContainer)
		{
			var isComplete = ValidateWordAfterFilling(wordViewContainer);

			_vibrationManager?.VibrateIfSupportAndEnabled(
				isComplete ? VibrationType.SUCCESS : VibrationType.LIGHT_IMPACT);

			switch (isComplete)
			{
				case true when CurrentWord.Completed:

					_audioManager?.Sfx.Play(AudioKeys.correct, allowMultiple: false);

					break;
				case false:
					var isPlaySoundForIncorrect =
						IncorrectSoundValidator.ShouldPlayIncorrectSound(wordViewContainer.WordView.WordIndex);

					if (isPlaySoundForIncorrect)
						_audioManager?.Sfx.Play(AudioKeys.incorrect, allowMultiple: false);

					break;
			}

			if (isComplete)
			{
				wordViewContainer.AnimateWordFilledAsync();
				OnWordCompletedInLevel?.Invoke();
				WordsValidator.ValidateAllWords(GameWindow.AllWordsContainers);
			}
		}

		protected void SetWord(IWordContainer wordViewContainer)
		{
			var previousWordContainer = CurrentWordContainer;
			CurrentWord = wordViewContainer.WordView;
			CurrentWordContainer = wordViewContainer;
			ProgressFiller.SetWordIndex(LevelProgressData, CurrentWord.WordIndex);
			TryScrollToSelectedElementIfRequired(previousWordContainer, wordViewContainer);
		}

		protected virtual void SetIndex(WordLetterView wordLetterView)
		{
			CurrentLetter = wordLetterView;
			SetLetterForNotification(wordLetterView);
			GameWindow.UnHighlightAllLetterWithIndex(CurrentLetterIndex);
			CurrentLetterIndex = wordLetterView.Index;
			HighlightAfterChoice(wordLetterView);
			HandleHintButtonAfterSelectLetter(wordLetterView.IsResolved);

			ProgressFiller.SetCaretIndex(LevelProgressData, wordLetterView.IndexInWord);
		}

		private void HandleGameplayHighlightCellsChanged(bool isEnabled)
		{
			if (isEnabled)
				GameWindow.HighlightAllLetterWithIndex(CurrentLetterIndex);
			else
			{
				GameWindow.UnHighlightAllLetterWithIndex(CurrentLetterIndex);
				HighlightAfterChoice(CurrentWord.CurrentLetterView);
			}
		}

		private void HandleGameplayOneHandNavigationChanged(bool isEnabled) =>
			GameWindow?.OneHandPanel?.gameObject.SetActive(isEnabled);

		private void HighlightAfterChoice(WordLetterView wordLetterView)
		{
			if (HighlightCellsSelectionEnabled)
			{
				GameWindow.HighlightAllLetterWithIndex(wordLetterView.Index);

				return;
			}

			wordLetterView.Highlight();
		}

		protected virtual void SetLetterForNotification(WordLetterView wordLetterView) { }

		protected virtual void SetQuestionForNotification(GameplayScrollElement scrollElement) { }

		protected virtual void SetLetterSymbol(string letter)
		{
			var currentWord = CurrentWord;
			var currentWordContainer = CurrentWordContainer;
			var currentLetter = CurrentLetter;

			if (currentWord == null || currentWordContainer == null || currentLetter == null ||
				string.IsNullOrEmpty(letter))
				return;

			var inputChar = letter[0];
			var success = GameWindow.SetLetterSymbol(currentLetter, letter);

			if (!success)
				return;

			var isCorrectLetter =
				WordsValidator.IsLetterCorrect(currentWord.WordIndex, currentLetter.IndexInWord, inputChar);

			var inputLetter = letter[0];

			if (!isCorrectLetter)
			{
				SendGameLetterFailAnalytics(currentWord, currentWordContainer, currentLetter, inputLetter);

				currentLetter.Highlight();
				currentLetter.PlayIncorrectInputAnimationAsync(currentLetter.GetCancellationTokenOnDestroy()).Forget();
				ProgressFiller.CollectSetedLetterSymbol(LevelProgressData, letter, currentLetter);
				currentWordContainer.EnableRedHighlight();
				HandleWordFillingAnalytics(currentWordContainer);

				if (!currentWord.Filled)
				{
					_audioManager?.Sfx.Play(AudioKeys.incorrect, allowMultiple: false);
					_vibrationManager?.VibrateIfSupportAndEnabled(VibrationType.LIGHT_IMPACT);
				}

				GameWindow.CorrectCaretPosition(CurrentWord.CurrentLetterView.transform as RectTransform,
					CurrentWord.CurrentLetterView.IsEmpty);

				SaveProgress(false);
				LevelProgressData.TotalWrongLetters++;
				CurrentLevelMistakesService.IncreaseMistakes();

				return;
			}

			SendGameLetterWinAnalytics(currentWord, currentWordContainer, currentLetter, inputLetter);

			if (!currentLetter.IsResolved)
			{
				currentLetter.PlayCorrectInputAnimationAsync(currentLetter.GetCancellationTokenOnDestroy()).Forget();
				GameWindow.SetLetterViewCorrect(currentLetter);
				ProgressFiller.CollectCompletedLetter(LevelProgressData, currentLetter);
				var isLetterComplete = GameWindow.TryFinalizeLetterIndex(currentLetter.Index);

				KeyboardButtonsStateController.UpdateKeyboardButtonStateIfRequired(currentLetter.Symbol,
					isLetterComplete);

				if (isLetterComplete)
				{
					if (!_completed)
						_audioManager?.Sfx.Play(AudioKeys.cellCorrect);

					OnLetterGroupCompletedInLevel?.Invoke();
				}

				GameWindow.DisableRedHighlightIfRequired();
			}

			HandleWordFillingAnalytics(currentWordContainer);
			success = TryMoveTo(1, prioritizeEmptyUnresolved: true);

			if (!success)
			{
				GameWindow.CorrectCaretPosition(CurrentWord.CurrentLetterView.transform as RectTransform,
					CurrentWord.CurrentLetterView.IsEmpty);
			}

			SaveProgress(false);
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}

		private void MoveTo(int step) => TryMoveTo(step);

		private bool TryMoveTo(int step, bool prioritizeEmptyUnresolved = false)
		{
			var count = GameWindow.AllLetterViewsByProgressId.Count;

			if (count <= 0 || CurrentLetter == null) return false;
			var currentProgressId = CurrentLetter.ProgressId;

			if (prioritizeEmptyUnresolved && TryMoveTo(step, currentProgressId, count, requireEmpty: true))
				return true;

			return TryMoveTo(step, currentProgressId, count, requireEmpty: false);
		}

		private bool TryMoveTo(int step, int currentProgressId, int count, bool requireEmpty)
		{
			for (var i = 1; i <= count; i++)
			{
				var progressId = (currentProgressId + i * step + count) % count;

				if (!GameWindow.TryGetLetterViewByProgressId(progressId, out var letterView) || letterView == null)
					continue;

				if (letterView.IsResolved)
					continue;

				if (requireEmpty && !letterView.IsEmpty)
					continue;

				letterView.CallLetterSelectedByOneHandNavigation();

				return true;
			}

			return false;
		}

		private void TryScrollToSelectedElementIfRequired(IWordContainer previousWordContainer,
														  IWordContainer selectedWordContainer)
		{
			if (previousWordContainer == null || selectedWordContainer == null) return;
			if (ReferenceEquals(previousWordContainer, selectedWordContainer)) return;

			switch (selectedWordContainer)
			{
				case GameplayScrollElement selectedScrollElement:
					GameWindow.ScrollToSelectedGameplayElementIfRequired(selectedScrollElement);

					break;
				case PhraseWordViewContainer selectedPhraseWordViewContainer:
					GameWindow.ScrollToSelectedPhraseElementIfRequired(selectedPhraseWordViewContainer);

					break;
			}
		}

		// Only for analytics TimeSpent TODO: Refactor save process in next versions 
		protected override void SaveProgress(bool completed)
		{
			if (_completed) return;
			base.SaveProgress(completed);
		}

		private void RemoveLetterVoid() => RemoveLetterOrMoveCaret();

		private void RemoveLetterOrMoveCaret()
		{
			var currentLetter = CurrentLetter;
			var symbolWasDeleted = GameWindow.RemoveLetterSymbol(currentLetter);

			_audioManager?.Sfx.Play(AudioKeys.click);

			if (symbolWasDeleted == false)
			{
				var moveSuccess = TryMoveTo(-1);

				if (!moveSuccess) return;

				var letter = CurrentLetter;
				var success = GameWindow.RemoveLetterSymbol(letter);

				GameWindow.CorrectCaretPosition(CurrentWord.CurrentLetterView.transform as RectTransform,
					CurrentWord.CurrentLetterView.IsEmpty);

				CurrentWord.CurrentLetterView.DisableQuestionIcon();

				if (success)
				{
					IncorrectSoundValidator.DeletedLetterInWord(CurrentWord.WordIndex);
					ProgressFiller.RemoveLetterFromSave(LevelProgressData, letter);
				}

				SaveProgress(false);
				CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();

				return;
			}

			IncorrectSoundValidator.DeletedLetterInWord(CurrentWord.WordIndex);

			GameWindow.CorrectCaretPosition(CurrentWord.CurrentLetterView.transform as RectTransform,
				CurrentWord.CurrentLetterView.IsEmpty);

			CurrentWord.CurrentLetterView.DisableQuestionIcon();
			ProgressFiller.RemoveLetterFromSave(LevelProgressData, currentLetter);
			SaveProgress(false);
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}

		protected virtual void SpendHint()
		{
			var value = LettersMapping.GetKeyByValue(CurrentLetterIndex);

			if (value == LettersMapping.EMPTY_SYMBOL) return;

			var currentLetter = CurrentLetter;

			if (currentLetter == null || currentLetter.IsResolved) return;

			if (!_defaultHintCurrencyManager.CanUse())
			{
				AdsController.ShowRewardedOrInter(GameConstants.AdsPlacement.Hint, result =>
				{
					switch (result)
					{
						case RewardResult.NoInternet:
						{
							_alertPopupBehaviorService.ShowNoInternet(NoInternetPlace.Hint);

							return;
						}
						case RewardResult.NotReady:
						case RewardResult.NoRewardNoInter:
						{
							_alertPopupBehaviorService.ShowNoVideoAvailableWindow(NoInternetPlace.Hint);

							return;
						}
						case not RewardResult.Finished:
							return;
					}

					_defaultHintCurrencyManager.Add(1, "level", "game_screen_hint", false);
					SpendHint();
				});

				return;
			}

			var currentWord = CurrentWord;
			var currentWordContainer = CurrentWordContainer;
			var success = GameWindow.SetLetterSymbol(currentLetter, value.ToString());

			if (!success)
			{
				return;
			}

			HandleWordFillingAnalytics(currentWordContainer);

			AnimateHintAsync(currentWord).Forget();
			_audioManager?.Sfx.Play(AudioKeys.hint, allowMultiple: false);

			GameWindow.SetLetterViewCorrect(currentLetter);
			var isLetterComplete = GameWindow.TryFinalizeLetterIndex(currentLetter.Index);
			KeyboardButtonsStateController.UpdateKeyboardButtonStateIfRequired(currentLetter.Symbol, isLetterComplete);

			if (isLetterComplete)
				OnLetterGroupCompletedInLevel?.Invoke();

			TryMoveTo(1, prioritizeEmptyUnresolved: true);
			ProgressFiller.CollectCompletedLetter(LevelProgressData, currentLetter);
			GameWindow.DisableRedHighlightIfRequired();

			var rightAnswer = WordsValidator.GetRightWord(currentWord.WordIndex);

			_defaultHintCurrencyManager.Use("level", rightAnswer,
				_gameplayProgressionAnalytics.GetStartArgs(Scope.Context));

			SaveProgress(false);
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();

			GameWindow.HintButton.AnimateBackgroundScaleAndColorAsync(GameConstants.Colors.GAMEPLAY_HINT_INACTIVE,
				GameConstants.Colors.GAMEPLAY_HINT_INACTIVE).Forget();
		}

		private async UniTaskVoid AnimateHintAsync(WordView wordLetterView)
		{
			var currentLetter = wordLetterView.CurrentLetterView;
			var hintAnimation = GameWindow.HintAnimation;

			currentLetter.PrepareToHintAnimation();
			await hintAnimation.PlayAnimation(currentLetter.HintSpineContainer);
			currentLetter.CompleteAfterHintAnimation();
		}

		private void ActivateHintButton()
		{
			var isActivating = UserDataService.CompletedLevelsCount.GetValue() >= 2;
			GameWindow.HintButton?.gameObject.SetActive(isActivating);
		}

		private void SetHintForBadgeText(int countOfHints)
		{
			var badgeText = countOfHints == 0 ? "Ad" : countOfHints.ToString();

			GameWindow.HintButton?.SetBadgeText(badgeText);
		}

		public void UpdateQuestionsInGameplay(RepeatedField<ThemeLevelWord> newWords)
		{
			for (var i = 0; i < GameWindow.AllScrollElements.Count; i++)
			{
				GameWindow.AllScrollElements[i].UpdateQuestionText(newWords[i].Question);
			}
		}

		protected override void OnExit()
		{
			ExitGameplay(GameConstants.AdsPlacement.ExitGame);
		}

		private void ExitGameplay(string adPlacement)
		{
			Unsubscribe();
			RemoveListener();

			if (LevelProgressData.WasStarted)
			{
				SaveProgress(false);
			}

			SendQuitGameAnalytics();

			AdsController.ShowInterstitial(GameConstants.AdsPlacement.ExitGame, _ => CallExit());
			LevelProgressData = null;
		}

		public override void Reset()
		{
			base.Reset();
			WordsValidator?.RemoveListeners();
			RemoveListener();
		}

		private void RestartLevelButtonClicked()
		{
			if (_livesController.Count <= 1)
			{
				_notEnoughLivesWindowOpenService.OpenNotEnoughLivesWindow(GameConstants.Analytics.Placements.GameScreen,
					null, RestartWithUseLive, RestartWithUseLive, GameWindow.TopPanel.LivesWidgets);

				return;
			}

			var success = _livesController.TryUse();

			if (success) RestartWithInterstitial();

			return;

			void RestartWithInterstitial()
			{
				SendLifeSpendAnalytics();

				AdsController.ShowInterstitial(GameConstants.AdsPlacement.RestartSetting, _ =>
				{
					_windowsManager.CloseAllPopUpsFast();
					RestartLevel();
				});
			}

			void RestartWithoutInterstitial()
			{
				SendLifeSpendAnalytics();
				_windowsManager.CloseAllPopUpsFast();
				RestartLevel();
			}

			void RestartWithUseLive()
			{
				_livesController.TryUse();
				RestartWithoutInterstitial();
			}
		}

		private void RestartLevel()
		{
			ResetProgress();
			GameWindow.ScrollToTopInstantly();
			CurrentLevelMistakesService.SetMistakesForWidget(GameWindow.TopPanel.MistakeWidget);
			_levelAdBreakService?.ResetLevelSession(GameWindow.AllScrollElements, GameWindow.AllPhraseWordsContainers);
		}

		public virtual void ResetProgress(bool isProgressUpdated = false, bool sendRestartAnalytics = true)
		{
			KeyboardButtonsStateController.Reset();
			GameWindow.ResetProgress(_levelData);
			GameWindow.KeyboardView.ResetAllButtonStates();
			KeyboardButtonsStateController.InitFromBoardState();
			ProgressFiller.ResetProgress(LevelProgressData);
			LevelProgressData.TimeSpent = 0;
			LoadTimerData();
			CurrentLevelMistakesService.ResetMistakes();
			IncreaseRestartCountForThisLevel();
			_restartsCountSnapshot = CountOfRestartsForLevel;
			CurrentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			if (sendRestartAnalytics) SendRestartGameAnalytics(isProgressUpdated);
		}

		private void SetAdsButtonVisible(bool result) => GameWindow?.NoAdsButton?.gameObject.SetActive(!result);

		private void SendRestartGameAnalytics(bool isProgressUpdated)
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>()
			{
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "try", CountOfRestartsForLevel },
				{ "reason", isProgressUpdated ? "progress_restart" : "setting" }
			};

			ProgressionAnalytics.SendRestartGame(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

		protected abstract void IncreaseRestartCountForThisLevel();

		private void HandleHintButtonAfterSelectLetter(bool isCompleted)
		{
			var backgroundColor = isCompleted
									  ? GameConstants.Colors.GAMEPLAY_HINT_INACTIVE
									  : GameConstants.Colors.GAMEPLAY_HINT_ACTIVE;

			var badgeColor = isCompleted
								 ? GameConstants.Colors.GAMEPLAY_HINT_INACTIVE
								 : GameConstants.Colors.GAMEPLAY_ORANGE_BORDER;

			GameWindow
				.HintButton?
				.SetBackgroundColor(backgroundColor);

			GameWindow
				.HintButton?
				.SetBadgeFrameColor(badgeColor);

			GameWindow.HintButton?.SetFinishColor(badgeColor, backgroundColor);
		}

		protected virtual void HandleWordFillingAnalytics(IWordContainer wordContainer)
		{
			if (wordContainer == null || !wordContainer.WordView.Filled) return;
			var wordView = wordContainer.WordView;

			if (wordView.Completed)
			{
				SendGameWordEndAnalytics(wordView, wordContainer);
			}
		}

		private void SendGameLetterFailAnalytics(WordView wordView, IWordContainer wordContainer,
												 WordLetterView letterView, char inputLetter) =>
			SendGameLetterInputAnalytics(wordView, wordContainer, letterView, inputLetter, isCorrectLetter: false);

		private void SendGameLetterWinAnalytics(WordView wordView, IWordContainer wordContainer,
												WordLetterView letterView, char inputLetter) =>
			SendGameLetterInputAnalytics(wordView, wordContainer, letterView, inputLetter, isCorrectLetter: true);

		private void SendGameLetterInputAnalytics(WordView wordView, IWordContainer wordContainer,
												  WordLetterView letterView, char inputLetter, bool isCorrectLetter)
		{
			if (wordView == null || wordContainer == null || letterView == null) return;

			var rightAnswer = WordsValidator.GetRightWord(wordView.WordIndex);
			var type = GetWordTypeForAnalytics(wordContainer);

			if (isCorrectLetter)
			{
				_gameplayProgressionAnalytics.SendGameLetterWin(_levelData.LevelIndexInThemeAnalytics,
					_levelData.LevelKeyAnalytics,
					_restartsCountSnapshot,
					_levelData.ThemeNameAnalytics,
					_levelData.ThemeIdAnalytics,
					rightAnswer,
					letterView.IndexInWord,
					type);

				return;
			}

			_gameplayProgressionAnalytics.SendGameLetterFail(_levelData.LevelIndexInThemeAnalytics,
				_levelData.LevelKeyAnalytics,
				_restartsCountSnapshot,
				_levelData.ThemeNameAnalytics,
				_levelData.ThemeIdAnalytics,
				rightAnswer,
				inputLetter,
				letterView.IndexInWord,
				type);
		}

		private void SendGameWordEndAnalytics(WordView wordView, IWordContainer wordContainer)
		{
			if (wordView == null || wordContainer == null) return;

			var rightAnswer = WordsValidator.GetRightWord(wordView.WordIndex);
			var type = GetWordTypeForAnalytics(wordContainer);

			_gameplayProgressionAnalytics.SendGameWordEnd(_levelData.LevelIndexInThemeAnalytics,
				_levelData.LevelKeyAnalytics,
				_restartsCountSnapshot,
				_levelData.ThemeNameAnalytics,
				_levelData.ThemeIdAnalytics,
				rightAnswer,
				type);
		}

		private static string GetWordTypeForAnalytics(IWordContainer wordContainer) =>
			wordContainer is GameplayScrollElement ? "words" : "solution";

		private void SendLifeSpendAnalytics()
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);
			_lifeSpendAnalyticsService.SendLevelSpend(startArgs);
		}

#region Analytics

		protected override void SendQuitGameAnalytics()
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>()
			{
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "try", Scope.Context.LevelProgressData.TryCount },
				{ "time_spent", Scope.Context.LevelProgressData.TimeSpent }
			};

			ProgressionAnalytics.SendQuitGame(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

		protected override void SendWinGameAnalytics()
		{
			var startArgs = _gameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>()
			{
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "try", Scope.Context.LevelProgressData.TryCount },
				{ "time_spent", Scope.Context.LevelProgressData.TimeSpent },
				{ "count_letter_fail", LevelProgressData.TotalWrongLetters }
			};

			ProgressionAnalytics.SendWinGame(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

#endregion
	}
}
