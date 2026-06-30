using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Client.Scripts.React.Models.SpecialClass;
using Client.Scripts.React.Serialization;

namespace Client.Scripts.React.Data.Progress
{
    /// <summary>
    ///     Состояние завершённого уровня.
    /// </summary>
    [Serializable]
    public class LevelCompleteState : LevelState
    {
        [JsonConstructor]
        public LevelCompleteState(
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
            string hasFactImg
        ) : base(phrase,
            solutionWords,
            solutionLines,
            solutionStr,
            tableWords,
            tableWordsLength,
            symbols,
            symbolsByIndex,
            activeIndex,
            activeId,
            activeSolutionWordIndex,
            activeTableWordIndex,
            correctIndexList,
            startTime,
            elapsedTime,
            isPause,
            wordFailCount,
            hideCurrentSymbol,
            lastHintIndex,
            levelCompleted,
            lang,
            playReactionSuccess,
            playReactionFail,
            longAnswers,
            waitingWordAnimation,
            symbolsTypes)
        {
            if (int.TryParse(levelIndex, out var idx))
                LevelIndex = idx;

            LevelTitle = levelTitle;

            CompletedLevels = !string.IsNullOrEmpty(completedLevels)
                ? JsonConvert.DeserializeObject<List<int>>(completedLevels)
                : new List<int>();

            if (bool.TryParse(showLoader, out var loader))
                ShowLoader = loader;

            LevelImagePath = levelImagePath;

            if (long.TryParse(levelKey, out var lkey))
                LevelKey = lkey;
            else
                LevelKey = null;

            if (bool.TryParse(hasFactImg, out var hfi))
                HasFactImg = hfi;
            else
                HasFactImg = null;
        }

        public LevelCompleteState()
        {
        }

        /// <summary>Индекс уровня.</summary>
        [JsonProperty("levelIndex")]
        public int LevelIndex { get; set; }

        /// <summary>Заголовок уровня (опционально).</summary>
        [JsonProperty("levelTitle")]
        public string LevelTitle { get; set; }

        /// <summary>Список завершённых уровней.</summary>
        [JsonProperty("completedLevels"), JsonConverter(typeof(FlexibleListConverter<int>))]
        public List<int> CompletedLevels { get; set; }

        /// <summary>Показать загрузчик.</summary>
        [JsonProperty("showLoader")]
        public bool ShowLoader { get; set; }

        /// <summary>Путь к изображению уровня (опционально).</summary>
        [JsonProperty("levelImagePath")]
        public string LevelImagePath { get; set; }

        /// <summary>Ключ уровня (опционально).</summary>
        [JsonProperty("levelKey"), JsonConverter(typeof(FlexibleNullableLongConverter))]
        public long? LevelKey { get; set; }

        /// <summary>Есть ли факт-картинка (опционально).</summary>
        [JsonProperty("hasFactImg")]
        public bool? HasFactImg { get; set; }
    }
}