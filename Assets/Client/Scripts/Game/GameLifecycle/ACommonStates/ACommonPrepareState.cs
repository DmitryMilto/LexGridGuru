using System;
using System.Collections.Generic;
using System.Linq;
using Client.GameLifecycle.Data;
using Client.Localizations;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Scripts.Tools;
using Client.Windows;
using ClientMigration.Scripts;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Ads;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.GameLifecycle.Gameplay.States;
using Severex.Core.Lives;
using UnityEngine;
using VContainer;
using Screen = Severex.Core.Screen.Screen;

namespace Client.GameLifecycle.AStates
{
	public abstract class ACommonPrepareState : APrepareState<StartArgs>
	{
		private const string OPEN_SYMBOL_MARKER = "*";

		[Inject] protected IAdsController AdsController;
		[Inject] protected ProgressDataService ProgressDataService;
		[Inject] protected CurrentLevelProgressDataService CurrentLevelProgressDataService;
		[Inject] protected UserDataService UserDataService;
		[Inject] protected DefaultHintCurrencyManager DefaultHintCurrencyManager;
		[Inject] protected ShopService ShopService;
		[Inject] protected LivesController LivesController;

		protected ThemeLevel ThemeLevel;
		protected LettersMapping LettersMapping;
		protected List<string> ScrollWords;
		protected List<string> PhraseWords;
		protected int CountOfLetters;
		protected DefaultLevelData LevelData;
		protected virtual float SolutionSpaceWidth => 0.5f;
		protected virtual int CountOfSymbolsInRow => Screen.IsTablet() ? 21 : 16;

		protected virtual FontSize ThemeFontSize => UserDataService.UserData.FontSize;

		public ACommonPrepareState(Scope scope) : base(scope) { }

		protected abstract string ThemeTitle { get; }
		protected abstract string ThemeId { get; }
		protected abstract ThemeLevel GetLevel();

		protected abstract void SetContextData();
		protected abstract void SetDataAfterPrepareLevelData(StartArgs payload);
		protected abstract GameWindow GetGameWindow();
		protected abstract void SetLevelStartedAndSave();

		private int CountOfKeyboardRows =>
			KeyboardData.GetKeyboardSymbols(AppLocalization.GetCurrentLanguageString()).Count;

		protected override void DoEnter(StartArgs payload)
		{
			WindowsManager.CloseAllPopUpsFast();

			PrepareInternalAsync(payload).Forget(); // LoadDataAsyncInside
			SetLevelStartedAndSave();
		}

		protected override void DoExit() { }

		protected override UniTask LoadDataAsync(StartArgs payload)
		{
			SetContextData();
			ThemeLevel = GetLevel();

			LevelData = Prepare(ThemeLevel);
			LevelData.CountOfKeyboardRows = CountOfKeyboardRows;
			SetDataAfterPrepareLevelData(payload);

			return UniTask.CompletedTask;
		}

		protected override void OpenGameWindow(StartArgs payload)
		{
			var gameWindow = GetGameWindow();

			gameWindow.Initialize(ThemeLevel, LevelData, CountOfLetters, ThemeFontSize, LivesController.IsActivated);

			var isKeyboardInitialized = TryToInitKeyboard(gameWindow.KeyboardView);

			// todo: move into button or gamewindow
			var hintsCount = DefaultHintCurrencyManager.Get();
			var badgeText = hintsCount == 0 ? "Ad" : hintsCount.ToString();
			gameWindow.HintButton.SetBadgeText(badgeText);
			badgeText = ShopService.GetNoAdsPrice();
			gameWindow.NoAdsButton.SetBadgeText(badgeText);
			gameWindow.NoAdsButton.gameObject.SetActive(!ShopService.IsNoAds);

			ShopService.InitShopButton(gameWindow.ShopButton);

			var adPlacement = Scope.Context.LevelProgressData.IsInProgress
								  ? GameConstants.AdsPlacement.ContinueGame
								  : GameConstants.AdsPlacement.LevelStart;

			if (payload.OpenFrom == GameConstants.Analytics.PlacementNames.DeepLink)
				OpenWindow();
			else
				AdsController.ShowInterstitial(adPlacement, _ => OpenWindow());

			if (!isKeyboardInitialized) gameWindow.KeyboardView.gameObject.SetActive(false);

			void OpenWindow()
			{
				var gameLoopArgs = new GameLoopArgs()
				{
					Level = ThemeLevel,
					LettersMapping = LettersMapping,
					ScrollWords = ScrollWords,
					PhraseWords = PhraseWords,
					LevelData = LevelData,
					IsKeyboardInitialized = isKeyboardInitialized,
					GameWindow = gameWindow
				};

				if (payload.IsForceNewGame)
				{
					WindowsManager.OpenFast(gameWindow);
					Scope.StateMachine.Enter(typeof(AGameLoopState<>), gameLoopArgs);
				}
				else
				{
					WindowsManager.ReplaceCurrent(gameWindow).OnComplete(() =>
						Scope.StateMachine.Enter(typeof(AGameLoopState<>), gameLoopArgs));
				}
			}
		}

		private DefaultLevelData Prepare(ThemeLevel level)
		{
			LettersMapping = new LettersMapping(level.Solution.Length);

			var solutionPhrase = KeyboardData.ToUpperCase(ThemeLevel.Solution);
			CountOfLetters = 1;

			for (int i = 0; i < solutionPhrase.Length; i++)
			{
				if (TextTools.IsPunctSymbol(solutionPhrase[i])) continue;

				if (LettersMapping.TryAdd(solutionPhrase[i], CountOfLetters))
				{
					CountOfLetters++;
				}
			}

			PhraseWords = TextTools.SplitTextIntoWords(level.Solution);
			ScrollWords = new List<string>(level.Words.Count);

			for (int i = 0; i < level.Words.Count; i++)
			{
				ScrollWords.Add(KeyboardData.ToUpperCase(level.Words[i].Word));
			}

			return CreateLevelData(ThemeLevel);
		}

		private DefaultLevelData CreateLevelData(ThemeLevel level)
		{
			var progressId = 0;
			var solutionWordIndex = ScrollWords.Count;
			var solution = CreateSolution(level, ref solutionWordIndex, ref progressId);

			var questionWordIndex = 0;
			var questionDataList = CreateScrollWords(level, ref questionWordIndex, ref progressId);

			var levelData = new DefaultLevelData
			{
				Solution = solution,
				QuestionDataList = questionDataList
			};

			if (level.Words.Any(x => x.Word.Length >= 9)) levelData.IsNineOrMoreSymbolsInAnswer = true;

			return levelData;
		}

		private List<QuestionData> CreateScrollWords(ThemeLevel level, ref int wordIndex, ref int progressId)
		{
			var questionDataList = new List<QuestionData>(level.Words.Count);

			for (var i = 0; i < level.Words.Count; i++)
			{
				wordIndex = i;
				var question = level.Words[i];
				var questionData = new QuestionData(question.Question, question.Word.Length, wordIndex);
				questionDataList.Add(questionData);

				var word = KeyboardData.ToUpperCase(question.Word);
				var hasValidOpenSymbols = HasValidOpenSymbols(question, word.Length);

				for (var j = 0; j < word.Length; j++)
				{
					var symbol = word[j];

					var letterData = new LetterData
					{
						Index = LettersMapping.GetValueByKey(symbol),
						ProgressId = progressId++,
						Symbol = symbol,
						IsOpened = hasValidOpenSymbols && question.OpenSymbols[j] == OPEN_SYMBOL_MARKER
					};

					questionData.WordData.LettersData.Add(letterData);
				}
			}

			wordIndex++;

			return questionDataList;
		}

		private bool HasValidOpenSymbols(ThemeLevelWord question, int wordLength)
		{
			var openSymbolsCount = question.OpenSymbols.Count;

			if (openSymbolsCount == 0) return false;
			if (openSymbolsCount == wordLength) return true;

			Debug.LogException(new Exception("[ACommonPrepareState] Invalid openSymbols length. " +
											 $"ThemeId=\"{ThemeId}\", " +
											 $"Question=\"{question.Question}\", Word=\"{question.Word}\", " +
											 $"WordLength={wordLength}, OpenSymbolsCount={openSymbolsCount}"));

			return false;
		}

		private List<List<WordData>> CreateSolution(ThemeLevel level, ref int wordIndex, ref int progressId)
		{
			var solutionOpenMask = TryBuildSolutionOpenMask(level);
			var solutionOpenSymbolsIndex = 0;

			var rows = TextTools.WrapText(level.Solution, CountOfSymbolsInRow, SolutionSpaceWidth);
			var solution = new List<List<WordData>>();

			for (var i = 0; i < rows.Count; i++)
			{
				var row = rows[i];
				var words = TextTools.SplitTextIntoWords(row);
				List<WordData> wordsDataList = new(words.Count);

				foreach (var word in words)
				{
					List<LetterData> lettersData = new(word.Length);

					foreach (var letter in word)
					{
						var isSpecialSymbol = KeyboardData.SPECIAL_SYMBOLS_DICT.ContainsKey(letter);
						var isOpened = false;

						if (solutionOpenMask != null && solutionOpenSymbolsIndex < solutionOpenMask.Count)
						{
							isOpened = solutionOpenMask[solutionOpenSymbolsIndex] && !isSpecialSymbol;
							solutionOpenSymbolsIndex++;
						}

						var letterData = new LetterData
						{
							Index = isSpecialSymbol
										? -1
										: LettersMapping.GetValueByKey(letter),
							ProgressId = isSpecialSymbol
											 ? -1
											 : progressId++,
							Symbol = letter,
							IsOpened = isOpened
						};

						lettersData.Add(letterData);
					}

					var wordData = new WordData
					{
						WordIndex = wordIndex,
						LettersData = lettersData
					};

					wordsDataList.Add(wordData);
					wordIndex++;
				}

				solution.Add(wordsDataList);
			}

			if (solutionOpenMask != null && solutionOpenSymbolsIndex != solutionOpenMask.Count)
			{
				Debug.LogException(new Exception("[ACommonPrepareState] Not all solutionOpenSymbols were consumed. " +
												 $"ThemeId=\"{ThemeId}\", " +
												 $"Consumed={solutionOpenSymbolsIndex}, Total={solutionOpenMask.Count}"));
			}

			return solution;
		}

		private List<bool> TryBuildSolutionOpenMask(ThemeLevel level)
		{
			var solutionOpenSymbolsCount = level.SolutionOpenSymbols.Count;

			if (solutionOpenSymbolsCount == 0) return null;

			if (solutionOpenSymbolsCount != level.Solution.Length)
			{
				Debug.LogException(new Exception("[ACommonPrepareState] Invalid solutionOpenSymbols length. " +
												 $"ThemeId=\"{ThemeId}\", " +
												 $"Solution=\"{level.Solution}\", " +
												 $"SolutionLength={level.Solution.Length}, " +
												 $"SolutionOpenSymbolsCount={solutionOpenSymbolsCount}"));

				return null;
			}

			var result = new List<bool>(solutionOpenSymbolsCount);

			for (var i = 0; i < level.Solution.Length; i++)
			{
				if (char.IsWhiteSpace(level.Solution[i])) continue;
				result.Add(level.SolutionOpenSymbols[i] == OPEN_SYMBOL_MARKER);
			}

			return result;
		}

		protected bool TryToInitKeyboard(KeyboardView keyboardView)
		{
			if (!KeyboardData.LANGUAGES_KEYBOARD_TYPE_MAPPING.ContainsKey(AppLocalization.CurrentLanguage))
			{
				keyboardView.Init(KeyboardData.GetKeyboardSymbols(AppLocalization.GetCurrentLanguageString()));

				return true;
			}

			if (!UserDataService.UserData.KeyboardTypes.TryGetValue((int)AppLocalization.CurrentLanguage,
					out var keyboardType)) return false;

			keyboardView.Init(KeyboardData.GetKeyboardSymbols(AppLocalization.GetCurrentLanguageString(),
				keyboardType));

			return true;
		}
	}
}
