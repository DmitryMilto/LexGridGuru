using System;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
	[Serializable]
	public class PersistLevel : PersistData
	{
		[JsonProperty("phrase")]
		public string Phrase { get; set; }

		[JsonProperty("solutionWords")]
		public string SolutionWords { get; set; }

		[JsonProperty("solutionLines")]
		public string SolutionLines { get; set; }

		[JsonProperty("solutionStr")]
		public string SolutionStr { get; set; }

		[JsonProperty("tableWords")]
		public string TableWords { get; set; }

		[JsonProperty("symbols")]
		public string Symbols { get; set; }

		[JsonProperty("symbolsByIndex")]
		public string SymbolsByIndex { get; set; }

		[JsonProperty("tableWordsLength")]
		public string TableWordsLength { get; set; }

		[JsonProperty("activeIndex")]
		public string ActiveIndex { get; set; }

		[JsonProperty("activeId")]
		public string ActiveId { get; set; }

		[JsonProperty("activeSolutionWordIndex")]
		public string ActiveSolutionWordIndex { get; set; }

		[JsonProperty("activeTableWordIndex")]
		public string ActiveTableWordIndex { get; set; }

		[JsonProperty("correctIndexList")]
		public string CorrectIndexList { get; set; }

		[JsonProperty("startTime")]
		public string StartTime { get; set; }

		[JsonProperty("elapsedTime")]
		public string ElapsedTime { get; set; }

		[JsonProperty("isPause")]
		public string IsPause { get; set; }

		[JsonProperty("wordFailCount")]
		public string WordFailCount { get; set; }

		[JsonProperty("hideCurrentSymbol")]
		public string HideCurrentSymbol { get; set; }

		[JsonProperty("lastHintIndex")]
		public string LastHintIndex { get; set; }

		[JsonProperty("levelCompleted")]
		public string LevelCompleted { get; set; }

		[JsonProperty("lang")]
		public string Lang { get; set; }

		[JsonProperty("playReactionSuccess")]
		public string PlayReactionSuccess { get; set; }

		[JsonProperty("playReactionFail")]
		public string PlayReactionFail { get; set; }

		[JsonProperty("longAnswers")]
		public string LongAnswers { get; set; }

		[JsonProperty("waitingWordAnimation")]
		public string WaitingWordAnimation { get; set; }

		[JsonProperty("symbolsTypes")]
		public string SymbolsTypes { get; set; }

		[JsonProperty("levelIndex")]
		public int LevelIndex { get; set; }

		[JsonProperty("levelTitle")]
		public string LevelTitle { get; set; }

		[JsonProperty("completedLevels")]
		public string CompletedLevels { get; set; }

		[JsonProperty("showLoader")]
		public string ShowLoader { get; set; }

		[JsonProperty("levelImagePath")]
		public string LevelImagePath { get; set; }

		[JsonProperty("allLevelsDoneEventSent")]
		public string AllLevelsDoneEventSent { get; set; }

		[JsonProperty("hasFact_img")]
		public string HasFactImg { get; set; }

		[JsonProperty("mistakes")]
		public string Mistakes { get; set; }

		[JsonProperty("checks")]
		public string Checks { get; set; }

		[JsonProperty("checksAvailable")]
		public string ChecksAvailable { get; set; }

		[JsonProperty("lastSymbolWrong")]
		public string LastSymbolWrong { get; set; }

		[JsonProperty("activeSymbols")]
		public string ActiveSymbols { get; set; }

		[JsonProperty("inactiveSymbols")]
		public string InactiveSymbols { get; set; }

		[JsonProperty("filledCells")]
		public string FilledCells { get; set; }

		[JsonProperty("checkAnimationInProcess")]
		public string CheckAnimationInProcess { get; set; }

		[JsonProperty("checkAnimationState")]
		public string CheckAnimationState { get; set; }

		[JsonProperty("mistakeSymbolAnimationId")]
		public string MistakeSymbolAnimationId { get; set; }

		[JsonProperty("keyboardTutorialStep2")]
		public string KeyboardTutorialStep2 { get; set; }

		[JsonProperty("playReactionCellSuccess")]
		public string PlayReactionCellSuccess { get; set; }
	}
}
