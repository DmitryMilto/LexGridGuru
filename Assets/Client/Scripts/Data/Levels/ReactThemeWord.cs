using System;
using System.Collections.Generic;
using Client.Scripts.React.Serialization;
using Newtonsoft.Json;

namespace Client.Scripts.Data.Levels
{
    /// <summary>
    ///     Слово уровня с вопросом, ответом и маской (опционально).
    /// </summary>
    [Serializable]
    public class ReactThemeWord
    {
        /// <summary>Вопрос к слову.</summary>
        [JsonProperty("question")]
        public string Question { get; set; }

        /// <summary>Слово-ответ.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }

        /// <summary>Открытые символы с нулевой.</summary>
        [JsonProperty("openSymbols")]
        [JsonConverter(typeof(FlexibleListConverter<string>))]
        public List<string> OpenSymbols { get; set; }
    }
}
