using System;
using System.Collections.Generic;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Models.SpecialClass;
using Client.Scripts.React.Serialization;
using Newtonsoft.Json;

namespace Client.Scripts.React.Data.Progress
{
    /// <summary>
    ///     Состояние уровня.
    /// </summary>
    [Serializable]
    public class LevelState : PersistData
    {
        [JsonConstructor]
        protected LevelState(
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
            string symbolsTypes
        )
        {
            Phrase = phrase;
            SolutionWords = JsonConvert.DeserializeObject<List<LevelSolutionWord>>(solutionWords) ??
                            new List<LevelSolutionWord>();
            SolutionLines = JsonConvert.DeserializeObject<List<List<int>>>(solutionLines) ?? new List<List<int>>();
            SolutionStr = solutionStr;
            TableWords = JsonConvert.DeserializeObject<List<LevelTableWord>>(tableWords) ?? new List<LevelTableWord>();

            if (int.TryParse(tableWordsLength, out var twl))
                TableWordsLength = twl;

            Symbols = JsonConvert.DeserializeObject<Dictionary<string, LevelSymbolData>>(symbols) ??
                      new Dictionary<string, LevelSymbolData>();
            SymbolsByIndex = JsonConvert.DeserializeObject<Dictionary<int, List<string>>>(symbolsByIndex) ??
                             new Dictionary<int, List<string>>();

            if (int.TryParse(activeIndex, out var ai))
                ActiveIndex = ai;
            else
                ActiveIndex = null;

            ActiveId = activeId;

            if (int.TryParse(activeSolutionWordIndex, out var aswi))
                ActiveSolutionWordIndex = aswi;
            else
                ActiveSolutionWordIndex = null;

            if (int.TryParse(activeTableWordIndex, out var atwi))
                ActiveTableWordIndex = atwi;
            else
                ActiveTableWordIndex = null;

            CorrectIndexList = JsonConvert.DeserializeObject<List<int>>(correctIndexList) ?? new List<int>();
            StartTime = startTime;

            if (int.TryParse(elapsedTime, out var et))
                ElapsedTime = et;

            if (bool.TryParse(isPause, out var ip))
                IsPause = ip;

            if (int.TryParse(wordFailCount, out var wfc))
                WordFailCount = wfc;

            if (bool.TryParse(hideCurrentSymbol, out var hcs))
                HideCurrentSymbol = hcs;

            if (int.TryParse(lastHintIndex, out var lhi))
                LastHintIndex = lhi;
            else
                LastHintIndex = null;

            if (bool.TryParse(levelCompleted, out var lc))
                LevelCompleted = lc;

            Lang = lang;

            if (bool.TryParse(playReactionSuccess, out var prs))
                PlayReactionSuccess = prs;

            if (bool.TryParse(playReactionFail, out var prf))
                PlayReactionFail = prf;

            if (bool.TryParse(longAnswers, out var la))
                LongAnswers = la;

            if (bool.TryParse(waitingWordAnimation, out var wwa))
                WaitingWordAnimation = wwa;

            SymbolsTypes = JsonConvert.DeserializeObject<List<LevelSymbolType>>(symbolsTypes) ??
                           new List<LevelSymbolType>();
        }

        public LevelState()
        {
        }

        /// <summary>Фраза уровня.</summary>
        [JsonProperty("phrase")]
        public string Phrase { get; set; }

        /// <summary>Список слов-решений.</summary>
        [JsonProperty("solutionWords"), JsonConverter(typeof(FlexibleListConverter<LevelSolutionWord>))]
        public List<LevelSolutionWord> SolutionWords { get; set; }

        /// <summary>Линии решения (массив индексов).</summary>
        [JsonProperty("solutionLines"), JsonConverter(typeof(FlexibleListConverter<List<int>>))]
        public List<List<int>> SolutionLines { get; set; }

        /// <summary>Строка решения.</summary>
        [JsonProperty("solutionStr")]
        public string SolutionStr { get; set; }

        /// <summary>Список слов таблицы.</summary>
        [JsonProperty("tableWords"), JsonConverter(typeof(FlexibleListConverter<LevelTableWord>))]
        public List<LevelTableWord> TableWords { get; set; }

        /// <summary>Длина списка слов таблицы.</summary>
        [JsonProperty("tableWordsLength"), JsonConverter(typeof(FlexibleIntConverter))]
        public int TableWordsLength { get; set; }

        /// <summary>Символы по id.</summary>
        [JsonProperty("symbols"), JsonConverter(typeof(FlexibleDictionaryConverter<string, LevelSymbolData>))]
        public Dictionary<string, LevelSymbolData> Symbols { get; set; }

        /// <summary>Символы по индексу.</summary>
        [JsonProperty("symbolsByIndex"), JsonConverter(typeof(FlexibleDictionaryConverter<int, List<string>>))]
        public Dictionary<int, List<string>> SymbolsByIndex { get; set; }

        /// <summary>Активный индекс (опционально).</summary>
        [JsonProperty("activeIndex"), JsonConverter(typeof(FlexibleNullableIntConverter))]
        public int? ActiveIndex { get; set; }

        /// <summary>Активный id (опционально).</summary>
        [JsonProperty("activeId")]
        public string ActiveId { get; set; }

        /// <summary>Индекс активного слова-решения (опционально).</summary>
        [JsonProperty("activeSolutionWordIndex"), JsonConverter(typeof(FlexibleNullableIntConverter))]
        public int? ActiveSolutionWordIndex { get; set; }

        /// <summary>Индекс активного слова таблицы (опционально).</summary>
        [JsonProperty("activeTableWordIndex"), JsonConverter(typeof(FlexibleNullableIntConverter))]
        public int? ActiveTableWordIndex { get; set; }

        /// <summary>Список правильных индексов.</summary>
        [JsonProperty("correctIndexList"), JsonConverter(typeof(FlexibleListConverter<int>))]
        public List<int> CorrectIndexList { get; set; }

        /// <summary>Время начала (Timestamp, опционально).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }

        /// <summary>Прошедшее время.</summary>
        [JsonProperty("elapsedTime"), JsonConverter(typeof(FlexibleIntConverter))]
        public int ElapsedTime { get; set; }

        /// <summary>Пауза.</summary>
        [JsonProperty("isPause"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool IsPause { get; set; }

        /// <summary>Количество ошибок по словам.</summary>
        [JsonProperty("wordFailCount"), JsonConverter(typeof(FlexibleIntConverter))]
        public int WordFailCount { get; set; }

        /// <summary>Скрыть текущий символ.</summary>
        [JsonProperty("hideCurrentSymbol"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool HideCurrentSymbol { get; set; }

        /// <summary>Индекс последней подсказки (опционально).</summary>
        [JsonProperty("lastHintIndex"), JsonConverter(typeof(FlexibleNullableIntConverter))]
        public int? LastHintIndex { get; set; }

        /// <summary>Уровень завершён.</summary>
        [JsonProperty("levelCompleted"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool LevelCompleted { get; set; }

        /// <summary>Язык (опционально).</summary>
        [JsonProperty("lang")]
        public string Lang { get; set; }

        /// <summary>Воспроизвести успешную реакцию.</summary>
        [JsonProperty("playReactionSuccess"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool PlayReactionSuccess { get; set; }

        /// <summary>Воспроизвести неудачную реакцию.</summary>
        [JsonProperty("playReactionFail"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool PlayReactionFail { get; set; }

        /// <summary>Длинные ответы.</summary>
        [JsonProperty("longAnswers"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool LongAnswers { get; set; }

        /// <summary>Ожидание анимации слова.</summary>
        [JsonProperty("waitingWordAnimation"), JsonConverter(typeof(FlexibleBoolConverter))]
        public bool WaitingWordAnimation { get; set; }

        /// <summary>Типы символов.</summary>
        [JsonProperty("symbolsTypes"), JsonConverter(typeof(FlexibleListConverter<LevelSymbolType>))]
        public List<LevelSymbolType> SymbolsTypes { get; set; }
    }
}
