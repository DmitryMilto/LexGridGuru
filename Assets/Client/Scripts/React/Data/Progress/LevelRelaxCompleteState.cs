using System;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Progress
{
    /// <summary>
    ///     Состояние завершённого Relax-уровня.
    /// </summary>
    [Serializable]
    public class LevelRelaxCompleteState : LevelCompleteState
    {
        [JsonConstructor]
        public LevelRelaxCompleteState(
            string phrase,
            string solutionWords,
            string solutionLines,
            string solutionStr,
            string tableWords,
            string tableWordsLength,
            string symbols,
            string symbolsByIndex,
            string activeIndex,
            string activeId,
            string activeSolutionWordIndex,
            string activeTableWordIndex,
            string correctIndexList,
            string startTime,
            string elapsedTime,
            string isPause,
            string wordFailCount,
            string hideCurrentSymbol,
            string lastHintIndex,
            string levelCompleted,
            string lang,
            string playReactionSuccess,
            string playReactionFail,
            string longAnswers,
            string waitingWordAnimation,
            string symbolsTypes,
            string levelIndex,
            string levelTitle,
            string completedLevels,
            string showLoader,
            string levelImagePath,
            string levelKey,
            string hasFactImg,
            string allLevelsDoneEventSent
        ) : base(phrase, solutionWords, solutionLines, solutionStr, tableWords, tableWordsLength, symbols,
            symbolsByIndex, activeIndex, activeId, activeSolutionWordIndex, activeTableWordIndex, correctIndexList,
            startTime, elapsedTime, isPause, wordFailCount, hideCurrentSymbol, lastHintIndex, levelCompleted, lang,
            playReactionSuccess, playReactionFail, longAnswers, waitingWordAnimation, symbolsTypes, levelIndex,
            levelTitle, completedLevels, showLoader, levelImagePath, levelKey, hasFactImg
        )
        {
            if (bool.TryParse(allLevelsDoneEventSent, out var prs))
                AllLevelsDoneEventSent = prs;
        }

        public LevelRelaxCompleteState()
        {
        }

        /// <summary>
        ///     Отправлено ли событие завершения всех уровней.
        /// </summary>
        [JsonProperty("levelRelaxCompleteState")]
        public bool AllLevelsDoneEventSent { get; set; }
    }
}