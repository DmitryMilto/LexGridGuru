using System;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
    /// <summary>
    ///     Данные аналитики пользователя.
    /// </summary>
    [Serializable]
    public class PersistAnalytics : PersistData
    {
        /// <summary>Было ли отправлено событие CPA-условия (строка "true"/"false").</summary>
        [JsonProperty("cpaConditionSent")]
        public bool CpaConditionSent { get; set; }

        /// <summary>Количество непрерывных дней в игре (строка, число).</summary>
        [JsonProperty("numberOfContinuousDaysInTheGame")]
        public string NumberOfContinuousDaysInTheGame { get; set; }

        /// <summary>Количество игр сегодня (строка, число).</summary>
        [JsonProperty("countOfGameToday")]
        public string CountOfGameToday { get; set; }

        /// <summary>Таймстемп дня CPA (строка, число).</summary>
        [JsonProperty("cpaDayTimestamp")]
        public string CpaDayTimestamp { get; set; }
    }
}