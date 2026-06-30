using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Client.Scripts.Data.Levels
{
    /// <summary>
    ///     Данные об уровне.
    /// </summary>
    [Serializable]
    public class ReactThemeLevel
    {
        /// <summary>Уникальный ключ уровня.</summary>
        [JsonProperty("key")]
        public long Key { get; set; }

        /// <summary>Приоритет уровня.</summary>
        [JsonProperty("prior")]
        public int Prior { get; set; }

        /// <summary>Фраза уровня.</summary>
        [JsonProperty("phrase")]
        public string Phrase { get; set; }

        /// <summary>Решение уровня.</summary>
        [JsonProperty("solution")]
        public string Solution { get; set; }

        /// <summary>Список слов уровня.</summary>
        [JsonProperty("words")]
        public List<ReactThemeWord> Words { get; set; }

        /// <summary>Открытые символы в solution.</summary>
        [JsonProperty("solutionOpenSymbols")]
        public List<string> SolutionOpenSymbols { get; set; }

        /// <summary>Время последнего обновления (Unix timestamp).</summary>
        [JsonProperty("lastupdate")]
        public long LastUpdate { get; set; }

        /// <summary>Есть ли факт-картинка.</summary>
        [JsonProperty("hasFact_img")]
        public bool HasFactImg { get; set; }

        /// <summary>Есть ли факт-картинка для планшета.</summary>
        [JsonProperty("hasFact_tab_img")]
        public bool HasFactTabImg { get; set; }
    }
}
