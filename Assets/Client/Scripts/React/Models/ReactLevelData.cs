using System;
using System.Collections.Generic;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models
{
	[Serializable]
	public class ReactLevelData : PersistData
	{
		[JsonProperty("phrase")]
		public string Phrase { get; set; }

		[JsonProperty("solutionWords")]
		public List<WordData> SolutionWords { get; set; }

		[JsonProperty("solutionLines")]
		public List<List<int>> SolutionLines { get; set; }

		[JsonProperty("solutionStr")]
		public string SolutionStr { get; set; }

		[JsonProperty("tableWords")]
		public List<QuestionWordData> TableWords { get; set; }

		[JsonProperty("symbols")]
		public Dictionary<string, ReactSymbol> Symbols { get; set; }

		[JsonProperty("symbolsByIndex")]
		public Dictionary<string, List<string>> SymbolsByIndex { get; set; }

		[JsonProperty("tableWordsLength")]
		public int TableWordsLength { get; set; }

		[JsonProperty("activeIndex")]
		public int? ActiveIndex { get; set; }

		[JsonProperty("activeId")]
		public string ActiveId { get; set; }

		[JsonProperty("activeSolutionWordIndex")]
		public int? ActiveSolutionWordIndex { get; set; }

		[JsonProperty("activeTableWordIndex")]
		public int? ActiveTableWordIndex { get; set; }

		[JsonProperty("correctIndexList")]
		public List<int> CorrectIndexList { get; set; }

		[JsonProperty("startTime")]
		public long? StartTime { get; set; }

		[JsonProperty("elapsedTime")]
		public int ElapsedTime { get; set; }

		[JsonProperty("isPause")]
		public bool IsPause { get; set; }

		[JsonProperty("wordFailCount")]
		public int WordFailCount { get; set; }

		[JsonProperty("hideCurrentSymbol")]
		public bool HideCurrentSymbol { get; set; }

		[JsonProperty("lastHintIndex")]
		public int? LastHintIndex { get; set; }

		[JsonProperty("levelCompleted")]
		public bool LevelCompleted { get; set; }

		[JsonProperty("lang")]
		public string Lang { get; set; }

		[JsonProperty("playReactionSuccess")]
		public bool PlayReactionSuccess { get; set; }

		[JsonProperty("playReactionCellSuccess")]
		public bool PlayReactionCellSuccess { get; set; }

		[JsonProperty("playReactionFail")]
		public bool PlayReactionFail { get; set; }

		[JsonProperty("longAnswers")]
		public bool LongAnswers { get; set; }

		[JsonProperty("waitingWordAnimation")]
		public bool WaitingWordAnimation { get; set; }

		[JsonProperty("symbolsTypes")]
		public List<object> SymbolsTypes { get; set; }

		[JsonProperty("mistakes")]
		public int? Mistakes { get; set; }

		[JsonProperty("checks")]
		public object Checks { get; set; }

		[JsonProperty("checksAvailable")]
		public bool ChecksAvailable { get; set; }

		[JsonProperty("lastSymbolWrong")]
		public bool LastSymbolWrong { get; set; }

		[JsonProperty("activeSymbols")]
		public List<string> ActiveSymbols { get; set; }

		[JsonProperty("inactiveSymbols")]
		public List<string> InactiveSymbols { get; set; }

		[JsonProperty("filledCells")]
		public bool FilledCells { get; set; }

		[JsonProperty("checkAnimationInProcess")]
		public bool CheckAnimationInProcess { get; set; }

		[JsonProperty("checkAnimationState")]
		public List<object> CheckAnimationState { get; set; }

		[JsonProperty("mistakeSymbolAnimationId")]
		public string MistakeSymbolAnimationId { get; set; }

		[JsonProperty("keyboardTutorialStep2")]
		public int KeyboardTutorialStep2 { get; set; }

		[JsonProperty("levelIndex")]
		public int LevelIndex { get; set; }

		[JsonProperty("levelTitle")]
		public string LevelTitle { get; set; }

		[JsonProperty("completedLevels")]
		public List<int> CompletedLevels { get; set; }

		[JsonProperty("showLoader")]
		public bool ShowLoader { get; set; }

		[JsonProperty("levelImagePath")]
		public string LevelImagePath { get; set; }

		[JsonProperty("allLevelsDoneEventSent")]
		public bool? AllLevelsDoneEventSent { get; set; }
	}
	
	public class WordData
	{
		[JsonProperty("symbolsList")]
		public List<string> SymbolsList { get; set; }

		[JsonProperty("correct")]
		public bool Correct { get; set; }

		[JsonProperty("isFullWord")]
		public bool IsFullWord { get; set; }

		[JsonProperty("word")]
		public string Word { get; set; }

		[JsonProperty("correctWordAnimation")]
		public bool CorrectWordAnimation { get; set; }

		[JsonProperty("checkedWord")]
		public bool CheckedWord { get; set; }
	}
	
	public class QuestionWordData
	{
		[JsonProperty("question")]
		public string Question { get; set; }

		[JsonProperty("symbolsList")]
		public List<string> SymbolsList { get; set; }

		[JsonProperty("correct")]
		public bool Correct { get; set; }

		[JsonProperty("word")]
		public string Word { get; set; }

		[JsonProperty("isFullWord")]
		public bool IsFullWord { get; set; }

		[JsonProperty("correctWordAnimation")]
		public bool CorrectWordAnimation { get; set; }

		[JsonProperty("checkedWord")]
		public bool CheckedWord { get; set; }
	}
}
